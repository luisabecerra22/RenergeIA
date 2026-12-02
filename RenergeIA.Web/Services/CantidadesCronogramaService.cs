using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using RenergeIA.Core.Entities;
using RenergeIA.Infrastructure.Data;
using static RenergeIA.Web.Services.ControlCantidadesParser;

namespace RenergeIA.Web.Services;

/// <summary>
/// Cantidades totales de las actividades del cronograma vigente: carga desde el Excel de
/// control de cantidades (con vista previa, memoria de equivalencias por código WBS y regla
/// de qué cantidad manda), edición manual, historial y detalle con los reportes de avance.
/// La cantidad total es la que usa Helvis para pasar "hoy hincamos 20 pilotes" a %.
/// </summary>
public partial class CantidadesCronogramaService(RenergeIADbContext db, InformeDiarioService informes)
{
    // ==================== Modelos ====================

    public static class Reglas
    {
        public const string Cascada = "cascada";        // Construcción → Ingeniería → Propuesta
        public const string Ingenieria = "ingenieria";
        public const string Construccion = "construccion";

        public static string Nombre(string? r) => r switch
        {
            Ingenieria => "Solo Ingeniería",
            Construccion => "Solo Construcción",
            _ => "Construcción → Ingeniería → Propuesta"
        };
    }

    public enum Decision { Asignada, NoMide, Pendiente }

    public sealed class ActividadOpcion
    {
        public int Id { get; init; }
        /// <summary>Proyecto de la actividad (en un proyecto general, la planta).</summary>
        public int ProyectoId { get; init; }
        /// <summary>Nombre de la planta cuando la carga se hace desde un proyecto general; si no, vacío.</summary>
        public string? ProyectoNombre { get; init; }
        public string Codigo { get; init; } = "";
        /// <summary>Llave única de la opción: el código WBS, o "planta:código" desde un proyecto general
        /// (las plantas comparten códigos de la misma plantilla).</summary>
        public string Clave => string.IsNullOrEmpty(ProyectoNombre) ? Codigo : $"{ProyectoId}:{Codigo}";
        /// <summary>Cómo se nombra en mensajes: "2.8.1" o "VL 1 · 2.8.1".</summary>
        public string Referencia => string.IsNullOrEmpty(ProyectoNombre) ? Codigo : $"{ProyectoNombre} · {Codigo}";
        public string Nombre { get; init; } = "";
        /// <summary>Nombres de los padres + el propio (para buscar y para leer la planta).</summary>
        public string Ruta { get; init; } = "";
        public string Planta { get; init; } = "";
        public decimal CantidadTotal { get; init; }
        public string? Unidad { get; init; }
        public decimal Ejecutado { get; init; }
        public decimal AvanceReal { get; init; }
        public string Etiqueta => $"{Referencia} — {Nombre}";
    }

    public sealed class FilaPrevia
    {
        public FilaCantidad Fila { get; init; } = null!;
        public string? CodigoWBS { get; set; }
        public Decision Decision { get; set; }
        public string Motivo { get; set; } = "";
        /// <summary>Lo que la app propuso (para saber si la persona lo cambió).</summary>
        public string? CodigoSugerido { get; set; }
        public bool DesdeMemoria { get; init; }
    }

    public enum EstadoResultado { Nueva, Cambia, SinCambio, SinCantidad, Conflicto }

    public sealed class ResultadoActividad
    {
        public ActividadOpcion Actividad { get; init; } = null!;
        public List<FilaPrevia> Filas { get; init; } = [];
        public decimal? TotalNuevo { get; set; }
        public string? UnidadNueva { get; set; }
        public string Fuente { get; set; } = "";
        public decimal? AvanceNuevo { get; set; }
        public EstadoResultado Estado { get; set; }
        public string? Mensaje { get; set; }
        public bool SeAplica => Estado is EstadoResultado.Nueva or EstadoResultado.Cambia;
    }

    public sealed class VistaPrevia
    {
        public string Archivo { get; init; } = "";
        public string Hoja { get; init; } = "";
        public List<FilaPrevia> Filas { get; init; } = [];
        public List<ActividadOpcion> Actividades { get; init; } = [];
        public string ReglaSugerida { get; init; } = Reglas.Cascada;
        public List<string> Advertencias { get; init; } = [];
        public bool HayCronograma => Actividades.Count > 0;
    }

    // ==================== Vista previa ====================

    public async Task<VistaPrevia> PrepararAsync(int proyectoId, ControlCantidadesParser.Resultado lectura, string archivo)
    {
        var actividades = await OpcionesAsync(proyectoId);
        var porCodigo = actividades.ToDictionary(a => a.Clave);
        var memoria = await db.EquivalenciasCantidad.AsNoTracking()
            .Where(e => e.ProyectoId == proyectoId)
            .ToDictionaryAsync(e => e.ClaveFila);
        var reglaAnterior = await db.CambiosCantidadActividad.AsNoTracking()
            .Where(c => c.ProyectoId == proyectoId && c.Origen == "Excel" && c.Regla != null)
            .OrderByDescending(c => c.FechaCreacion).Select(c => c.Regla).FirstOrDefaultAsync();

        var filas = new List<FilaPrevia>();
        foreach (var f in lectura.Filas)
        {
            if (memoria.TryGetValue(f.Clave, out var eq))
            {
                if (string.IsNullOrEmpty(eq.CodigoWBS))
                {
                    filas.Add(new FilaPrevia { Fila = f, Decision = Decision.NoMide, DesdeMemoria = true,
                        Motivo = "Marcada en una carga anterior: no mide avance" });
                    continue;
                }
                if (porCodigo.ContainsKey(eq.CodigoWBS))
                {
                    filas.Add(new FilaPrevia { Fila = f, CodigoWBS = eq.CodigoWBS, CodigoSugerido = eq.CodigoWBS,
                        Decision = Decision.Asignada, DesdeMemoria = true, Motivo = "Elegida en una carga anterior" });
                    continue;
                }
                // El código ya no existe en el cronograma vigente: se vuelve a sugerir.
            }

            if (f.TipoPlanta == TipoPlanta.Total)
            {
                filas.Add(new FilaPrevia { Fila = f, Decision = Decision.NoMide,
                    Motivo = "Total de las plantas: no se suma otra vez" });
                continue;
            }

            var (sugerida, motivo) = Sugerir(f, actividades);
            filas.Add(new FilaPrevia
            {
                Fila = f,
                CodigoWBS = sugerida?.Clave,
                CodigoSugerido = sugerida?.Clave,
                Decision = sugerida is null ? Decision.Pendiente : Decision.Asignada,
                Motivo = motivo
            });
        }
        DepurarSugerencias(filas);

        return new VistaPrevia
        {
            Archivo = archivo,
            Hoja = lectura.Hoja,
            Filas = filas,
            Actividades = actividades,
            ReglaSugerida = reglaAnterior ?? Reglas.Cascada,
            Advertencias = lectura.Advertencias
        };
    }

    /// <summary>
    /// Coincidencia por raíces de palabras (5 letras) entre concepto + descripción y la ruta de
    /// la actividad (padres + nombre), respetando la planta. Solo sugiere si hay UNA mejor.
    /// </summary>
    public static (ActividadOpcion? Actividad, string Motivo) Sugerir(FilaCantidad f, List<ActividadOpcion> actividades)
    {
        var raices = Raices($"{f.Concepto} {f.Descripcion}");
        if (raices.Count == 0) return (null, "Sin palabras para buscar la actividad");
        var numPlanta = f.TipoPlanta == TipoPlanta.Planta ? NumeroPlanta(f.Planta) : null;

        // Completo = todas las palabras del nombre propio de la actividad están en la fila
        // ("Hincado" ↔ fila Hincado/Hincado): con nombres de una palabra, una coincidencia basta.
        var candidatos = new List<(ActividadOpcion A, int Puntos, bool Planta, bool Completo, int Palabras)>();
        foreach (var a in actividades)
        {
            if (EsCompraODespacho(a.Nombre)) continue; // se eligen a mano si de verdad se miden en cantidad
            var numAct = NumeroPlanta(a.Ruta);
            if (numPlanta is not null && numAct is not null && numAct != numPlanta) continue; // otra planta
            if (f.TipoPlanta == TipoPlanta.General && numAct is not null) continue;          // obra común
            var puntos = Raices(a.Ruta).Count(raices.Contains);
            if (puntos == 0) continue;
            var propias = Raices(a.Nombre);
            var completo = propias.Count > 0 && propias.All(raices.Contains);
            var coincidePlanta = numPlanta is not null && numAct == numPlanta;
            candidatos.Add((a, puntos + (coincidePlanta ? 1 : 0), coincidePlanta, completo, propias.Count));
        }
        if (candidatos.Count == 0) return (null, "Ninguna actividad del cronograma coincide");

        var mejor = candidatos.Max(c => c.Puntos);
        var top = candidatos.Where(c => c.Puntos == mejor).ToList();
        // Desempate: la que coincide con TODO su nombre ("Hincado" gana a "Envío de material a obra Hincas").
        if (top.Count > 1 && top.Count(c => c.Completo) == 1) top = top.Where(c => c.Completo).ToList();
        if (top.Count > 1)
            return (null, $"Varias posibles: {string.Join(", ", top.Take(3).Select(t => t.A.Referencia))}" +
                          (top.Count > 3 ? "…" : "") + " — elige una");
        var elegido = top[0];
        if (elegido.Puntos < 2 && !elegido.Completo) return (null, $"Coincidencia débil con {elegido.A.Referencia} — revisa");
        return (elegido.A, elegido.Planta ? $"Coincide con el nombre y la planta {f.Planta}" : "Coincide con el nombre");
    }

    /// <summary>
    /// Una sugerencia automática solo queda si la actividad recibe filas de UN mismo concepto y
    /// descripción (p. ej. "Hincado" de VL 1…VL 4 en una actividad sin plantas, que se suman).
    /// Si recibe filas distintas (concreto, acero y solado de la cimentación; trinchera SO, BT y MT),
    /// la descripción no alcanzó para decidir: vuelven a pendientes para que la persona elija.
    /// </summary>
    public static void DepurarSugerencias(List<FilaPrevia> filas)
    {
        foreach (var g in filas.Where(f => f.Decision == Decision.Asignada && !f.DesdeMemoria && f.CodigoWBS is not null)
                               .GroupBy(f => f.CodigoWBS!).ToList())
        {
            var distintas = g.Select(f => Normalizar($"{f.Fila.Concepto}|{f.Fila.Descripcion}")).Distinct().Count();
            if (distintas <= 1) continue;
            foreach (var f in g)
            {
                f.Decision = Decision.Pendiente;
                f.Motivo = $"{distintas} filas distintas coinciden con {g.Key}: elige cuál mide su avance";
                f.CodigoWBS = null;
                f.CodigoSugerido = null;
            }
        }
    }

    /// <summary>Recalcula, con la regla elegida, qué total queda en cada actividad (puro: la UI lo llama al cambiar algo).</summary>
    public static List<ResultadoActividad> Calcular(VistaPrevia vista, string regla)
    {
        var porCodigo = vista.Actividades.ToDictionary(a => a.Clave);
        var resultados = new List<ResultadoActividad>();

        foreach (var grupo in vista.Filas.Where(f => f.Decision == Decision.Asignada && f.CodigoWBS is not null
                                                     && porCodigo.ContainsKey(f.CodigoWBS))
                                         .GroupBy(f => f.CodigoWBS!))
        {
            var act = porCodigo[grupo.Key];
            var r = new ResultadoActividad { Actividad = act, Filas = grupo.ToList() };
            resultados.Add(r);

            var conValor = grupo.Select(f => (f, v: Elegir(f.Fila, regla))).Where(x => x.v.Valor is not null).ToList();
            if (conValor.Count == 0)
            {
                r.Estado = EstadoResultado.SinCantidad;
                r.Mensaje = regla == Reglas.Cascada ? "La fila no trae ninguna cantidad" : $"Sin cantidad para «{Reglas.Nombre(regla)}»";
                continue;
            }
            var unidades = conValor.Select(x => x.f.Fila.Unidad ?? "").Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            if (unidades.Count > 1)
            {
                r.Estado = EstadoResultado.Conflicto;
                r.Mensaje = $"Las filas tienen unidades distintas ({string.Join(", ", unidades)}): una actividad se mide en una sola unidad";
                continue;
            }

            r.TotalNuevo = conValor.Sum(x => x.v.Valor!.Value);
            r.UnidadNueva = string.IsNullOrEmpty(unidades[0]) ? act.Unidad : unidades[0];
            r.Fuente = string.Join(" + ", conValor.Select(x => x.v.Fuente).Distinct());
            var sinValor = grupo.Count() - conValor.Count;
            var notas = new List<string>();
            if (grupo.Count() > 1) notas.Add($"suma de {conValor.Count} filas");
            if (sinValor > 0) notas.Add($"{sinValor} fila(s) sin cantidad");

            if (act.Ejecutado > 0 && !string.IsNullOrEmpty(act.Unidad) && !string.IsNullOrEmpty(r.UnidadNueva)
                && !string.Equals(act.Unidad, r.UnidadNueva, StringComparison.OrdinalIgnoreCase))
            {
                r.Estado = EstadoResultado.Conflicto;
                r.Mensaje = $"Cambia la unidad de {act.Unidad} a {r.UnidadNueva} y ya hay {act.Ejecutado:0.##} {act.Unidad} ejecutadas: corrígela a mano";
                continue;
            }

            if (act.CantidadTotal > 0 && act.CantidadTotal == r.TotalNuevo
                && string.Equals(act.Unidad ?? "", r.UnidadNueva ?? "", StringComparison.OrdinalIgnoreCase))
                r.Estado = EstadoResultado.SinCambio;
            else
                r.Estado = act.CantidadTotal > 0 ? EstadoResultado.Cambia : EstadoResultado.Nueva;

            if (act.Ejecutado > 0 && r.TotalNuevo > 0)
            {
                r.AvanceNuevo = Math.Min(100m, Math.Round(act.Ejecutado / r.TotalNuevo.Value * 100m, 1));
                if (act.Ejecutado > r.TotalNuevo) notas.Add($"lo ejecutado ({act.Ejecutado:0.##}) supera el nuevo total");
            }
            r.Mensaje = notas.Count > 0 ? string.Join(" · ", notas) : null;
        }

        return resultados.OrderBy(r => r.Actividad.ProyectoNombre).ThenBy(r => OrdenWbs(r.Actividad.Codigo)).ToList();
    }

    public static (decimal? Valor, string Fuente) Elegir(FilaCantidad f, string regla) => regla switch
    {
        Reglas.Ingenieria => (f.Ingenieria, "Ingeniería"),
        Reglas.Construccion => (f.Construccion, "Construcción"),
        _ => f.Construccion is not null ? (f.Construccion, "Construcción")
           : f.Ingenieria is not null ? (f.Ingenieria, "Ingeniería")
           : (f.Propuesta, "Propuesta")
    };

    // ==================== Aplicar ====================

    public async Task<(int Aplicadas, int Recordadas)> AplicarAsync(int proyectoId, VistaPrevia vista, string regla, string usuario)
    {
        var resultados = Calcular(vista, regla);
        var ahora = DateTime.UtcNow;

        // 1. Memoria de equivalencias (asignadas y "no mide"; las pendientes no se recuerdan).
        var memoria = await db.EquivalenciasCantidad.Where(e => e.ProyectoId == proyectoId).ToDictionaryAsync(e => e.ClaveFila);
        var recordadas = 0;
        foreach (var f in vista.Filas.Where(f => f.Decision != Decision.Pendiente))
        {
            var codigo = f.Decision == Decision.Asignada ? f.CodigoWBS : null;
            var clave = f.Fila.Clave;
            if (clave.Length > 600) clave = clave[..600];
            var existe = memoria.TryGetValue(clave, out var eq);
            // Las filas de total ya se omiten solas: solo se recuerdan si alguien las asignó.
            if (!existe && codigo is null && f.Fila.TipoPlanta == TipoPlanta.Total) continue;
            if (existe && eq is not null)
            {
                if (eq.CodigoWBS == codigo) continue;
                eq.CodigoWBS = codigo; eq.AsignadoPor = usuario; eq.FechaModificacion = ahora;
            }
            else
            {
                eq = new EquivalenciaCantidad { ProyectoId = proyectoId, ClaveFila = clave, CodigoWBS = codigo, AsignadoPor = usuario };
                db.EquivalenciasCantidad.Add(eq);
                memoria[clave] = eq;
            }
            recordadas++;
        }

        // 2. Totales de las actividades.
        var ids = resultados.Where(r => r.SeAplica).Select(r => r.Actividad.Id).ToList();
        var acts = await db.ActividadesWBS.Where(a => ids.Contains(a.Id)).ToDictionaryAsync(a => a.Id);
        var aplicadas = 0;
        foreach (var r in resultados.Where(r => r.SeAplica))
        {
            if (!acts.TryGetValue(r.Actividad.Id, out var act)) continue;
            var cambio = new CambioCantidadActividad
            {
                ProyectoId = act.ProyectoId,
                CodigoWBS = act.CodigoWBS,
                ActividadWBSId = act.Id,
                CantidadAnterior = act.CantidadTotal > 0 ? act.CantidadTotal : null,
                CantidadNueva = r.TotalNuevo,
                UnidadAnterior = act.Unidad,
                UnidadNueva = r.UnidadNueva,
                Fuente = Recortar(r.Fuente, 30),
                Origen = "Excel",
                Regla = regla,
                Archivo = Recortar(vista.Archivo, 260),
                FilasExcel = Recortar(string.Join("; ", r.Filas.Select(f => f.Fila.Etiqueta)), 2000),
                RevisionIngenieria = Recortar(Revision(r.Filas.Select(f => f.Fila.RevisionIngenieria)), 60),
                RevisionConstruccion = Recortar(Revision(r.Filas.Select(f => f.Fila.RevisionConstruccion)), 60),
                Usuario = usuario,
                AvanceAnterior = act.AvanceReal,
            };
            act.CantidadTotal = r.TotalNuevo!.Value;
            act.Unidad = r.UnidadNueva;
            RecalcularAvance(act);
            cambio.AvanceNuevo = act.AvanceReal;
            act.FechaModificacion = ahora;
            db.CambiosCantidadActividad.Add(cambio);
            aplicadas++;
        }

        // Las que no cambian el total igual guardan el estado de revisión de la carga.
        foreach (var r in resultados.Where(r => r.Estado == EstadoResultado.SinCambio))
        {
            db.CambiosCantidadActividad.Add(new CambioCantidadActividad
            {
                ProyectoId = r.Actividad.ProyectoId, CodigoWBS = r.Actividad.Codigo, ActividadWBSId = r.Actividad.Id,
                CantidadAnterior = r.Actividad.CantidadTotal, CantidadNueva = r.Actividad.CantidadTotal,
                UnidadAnterior = r.Actividad.Unidad, UnidadNueva = r.Actividad.Unidad,
                Fuente = Recortar(r.Fuente, 30), Origen = "Excel", Regla = regla, Archivo = Recortar(vista.Archivo, 260),
                FilasExcel = Recortar(string.Join("; ", r.Filas.Select(f => f.Fila.Etiqueta)), 2000),
                RevisionIngenieria = Recortar(Revision(r.Filas.Select(f => f.Fila.RevisionIngenieria)), 60),
                RevisionConstruccion = Recortar(Revision(r.Filas.Select(f => f.Fila.RevisionConstruccion)), 60),
                Usuario = usuario, AvanceAnterior = r.Actividad.AvanceReal, AvanceNuevo = r.Actividad.AvanceReal
            });
        }

        await db.SaveChangesAsync();
        foreach (var pid in acts.Values.Select(a => a.ProyectoId).Distinct())
            await informes.RecalcularPadresWBSAsync(pid);
        return (aplicadas, recordadas);
    }

    /// <summary>Cambio manual de la cantidad total (o la unidad) de una actividad, con motivo si ya tenía total.</summary>
    public async Task<string?> GuardarManualAsync(int proyectoId, int actividadId, decimal? cantidad, string? unidad, string? motivo, string usuario)
    {
        var act = await db.ActividadesWBS.FirstOrDefaultAsync(a => a.Id == actividadId);
        if (act is null || !(await ProyectosDeAsync(proyectoId)).Contains(act.ProyectoId)) return "La actividad ya no existe.";
        proyectoId = act.ProyectoId;
        if (cantidad is < 0) return "La cantidad no puede ser negativa.";
        unidad = string.IsNullOrWhiteSpace(unidad) ? null : unidad.Trim();
        var nueva = cantidad ?? 0;
        if (nueva == act.CantidadTotal && string.Equals(unidad ?? "", act.Unidad ?? "", StringComparison.OrdinalIgnoreCase))
            return "No hay cambios.";
        if (act.CantidadTotal > 0 && string.IsNullOrWhiteSpace(motivo))
            return "Escribe el motivo del cambio: queda en el historial.";
        if (act.CantidadEjecutadaAcumulada > 0 && !string.IsNullOrEmpty(act.Unidad) && unidad is not null
            && !string.Equals(act.Unidad, unidad, StringComparison.OrdinalIgnoreCase))
            return $"Ya hay {act.CantidadEjecutadaAcumulada:0.##} {act.Unidad} ejecutadas; no se puede cambiar la unidad.";

        var cambio = new CambioCantidadActividad
        {
            ProyectoId = proyectoId, CodigoWBS = act.CodigoWBS, ActividadWBSId = act.Id,
            CantidadAnterior = act.CantidadTotal > 0 ? act.CantidadTotal : null,
            CantidadNueva = nueva > 0 ? nueva : null,
            UnidadAnterior = act.Unidad, UnidadNueva = unidad,
            Fuente = "Manual", Origen = "Manual", Motivo = Recortar(motivo?.Trim(), 1000), Usuario = usuario,
            AvanceAnterior = act.AvanceReal
        };
        act.CantidadTotal = nueva;
        act.Unidad = unidad;
        RecalcularAvance(act);
        cambio.AvanceNuevo = act.AvanceReal;
        act.FechaModificacion = DateTime.UtcNow;
        db.CambiosCantidadActividad.Add(cambio);
        await db.SaveChangesAsync();
        await informes.RecalcularPadresWBSAsync(proyectoId);
        return null;
    }

    /// <summary>
    /// Reprogramación desde un .mpp: el archivo no trae cantidades, así que la nueva versión
    /// recibe por código WBS el total, la unidad y lo ejecutado de la versión anterior.
    /// </summary>
    public async Task CopiarCantidadesAsync(int proyectoId, int versionOrigenId, int versionDestinoId)
    {
        var origen = await db.ActividadesWBS.AsNoTracking()
            .Where(a => a.ProyectoId == proyectoId && a.CronogramaVersionId == versionOrigenId
                        && (a.CantidadTotal > 0 || a.CantidadEjecutadaAcumulada > 0 || a.Unidad != null))
            .ToListAsync();
        if (origen.Count == 0) return;
        var porCodigo = origen.GroupBy(a => a.CodigoWBS).ToDictionary(g => g.Key, g => g.First());
        var destino = await db.ActividadesWBS
            .Where(a => a.ProyectoId == proyectoId && a.CronogramaVersionId == versionDestinoId)
            .ToListAsync();
        foreach (var a in destino)
        {
            if (!porCodigo.TryGetValue(a.CodigoWBS, out var o)) continue;
            if (a.CantidadTotal <= 0) a.CantidadTotal = o.CantidadTotal;
            a.Unidad ??= o.Unidad;
            if (a.CantidadEjecutadaAcumulada <= 0) a.CantidadEjecutadaAcumulada = o.CantidadEjecutadaAcumulada;
        }
        await db.SaveChangesAsync();
    }

    /// <summary>Con un total nuevo, lo ya ejecutado (reportado en cantidades) se vuelve a pasar a %.</summary>
    private static void RecalcularAvance(ActividadWBS act)
    {
        if (act.CantidadTotal <= 0 || act.CantidadEjecutadaAcumulada <= 0) return;
        act.AvanceReal = Math.Min(100m, Math.Round(act.CantidadEjecutadaAcumulada / act.CantidadTotal * 100m, 1));
        if (act.AvanceReal >= 100) act.Estado = Core.Enums.EstadoActividad.Completada;
        else if (act.AvanceReal > 0 && act.Estado == Core.Enums.EstadoActividad.Pendiente) act.Estado = Core.Enums.EstadoActividad.EnProgreso;
    }

    // ==================== Consulta ====================

    public sealed class FilaResumen
    {
        public ActividadOpcion Actividad { get; init; } = null!;
        public string? Fuente { get; init; }
        public string? RevisionIngenieria { get; init; }
        public string? RevisionConstruccion { get; init; }
        public bool EnRevision { get; init; }
        public decimal? AvanceCantidad => Actividad.CantidadTotal > 0
            ? Math.Min(100m, Math.Round(Actividad.Ejecutado / Actividad.CantidadTotal * 100m, 1)) : null;
    }

    public sealed class Resumen
    {
        public List<FilaResumen> Filas { get; init; } = [];
        public DateTime? UltimaCarga { get; init; }
        public string? ArchivoUltimaCarga { get; init; }
        public string? UsuarioUltimaCarga { get; init; }
    }

    public async Task<Resumen> ResumenAsync(int proyectoId)
    {
        var acts = await OpcionesAsync(proyectoId);
        var proyectos = await ProyectosDeAsync(proyectoId);
        var cambios = await db.CambiosCantidadActividad.AsNoTracking()
            .Where(c => proyectos.Contains(c.ProyectoId))
            .OrderByDescending(c => c.FechaCreacion)
            .ToListAsync();
        var ultimo = cambios.GroupBy(c => (c.ProyectoId, c.CodigoWBS)).ToDictionary(g => g.Key, g => g.First());
        var ultimoExcel = cambios.Where(c => c.Origen == "Excel").GroupBy(c => (c.ProyectoId, c.CodigoWBS)).ToDictionary(g => g.Key, g => g.First());
        var carga = cambios.FirstOrDefault(c => c.Origen == "Excel");

        var filas = acts.Select(a =>
        {
            ultimo.TryGetValue((a.ProyectoId, a.Codigo), out var u);
            ultimoExcel.TryGetValue((a.ProyectoId, a.Codigo), out var x);
            return new FilaResumen
            {
                Actividad = a,
                Fuente = a.CantidadTotal > 0 ? u?.Fuente : null,
                RevisionIngenieria = x?.RevisionIngenieria,
                RevisionConstruccion = x?.RevisionConstruccion,
                EnRevision = a.CantidadTotal > 0 && (Pendiente(x?.RevisionIngenieria) || Pendiente(x?.RevisionConstruccion))
            };
        }).ToList();

        return new Resumen
        {
            Filas = filas,
            UltimaCarga = carga?.FechaCreacion,
            ArchivoUltimaCarga = carga?.Archivo,
            UsuarioUltimaCarga = carga?.Usuario
        };
    }

    public sealed class ReporteCantidad
    {
        public DateTime Fecha { get; init; }
        public string Origen { get; init; } = "";
        public string Quien { get; init; } = "";
        public decimal Dia { get; init; }
        public decimal Acumulado { get; init; }
        public decimal? Porcentaje { get; init; }
        public string EstadoInforme { get; init; } = "";
        public int InformeId { get; init; }
    }

    public sealed class Detalle
    {
        public ActividadOpcion Actividad { get; init; } = null!;
        public FilaResumen Resumen { get; init; } = null!;
        public List<ReporteCantidad> Reportes { get; init; } = [];
        public List<CambioCantidadActividad> Historial { get; init; } = [];
    }

    public async Task<Detalle?> DetalleAsync(int proyectoId, int actividadId)
    {
        var resumen = await ResumenAsync(proyectoId);
        var fila = resumen.Filas.FirstOrDefault(f => f.Actividad.Id == actividadId);
        if (fila is null) return null;
        var act = fila.Actividad;

        // Reportes en cantidad de la misma actividad (por código: incluye versiones anteriores del cronograma).
        var registros = await db.RegistrosAvanceDiario.AsNoTracking()
            .Include(r => r.InformeDiario)
            .Where(r => r.ProyectoId == act.ProyectoId && r.ActividadWBS.CodigoWBS == act.Codigo && r.CantidadEjecutadaDia != 0)
            .OrderBy(r => r.Fecha).ThenBy(r => r.Id)
            .ToListAsync();
        decimal acum = 0;
        var reportes = registros.Select(r =>
        {
            acum += r.CantidadEjecutadaDia;
            var whatsapp = r.ReportadoPor.Contains("WhatsApp", StringComparison.OrdinalIgnoreCase);
            return new ReporteCantidad
            {
                Fecha = r.Fecha,
                Origen = whatsapp ? "WhatsApp" : "Informe diario",
                Quien = r.ReportadoPor.Replace(" (WhatsApp)", ""),
                Dia = r.CantidadEjecutadaDia,
                Acumulado = acum,
                Porcentaje = act.CantidadTotal > 0 ? Math.Min(100m, Math.Round(acum / act.CantidadTotal * 100m, 1)) : null,
                EstadoInforme = r.InformeDiario?.Estado.ToString() ?? "",
                InformeId = r.InformeDiarioId
            };
        }).ToList();

        var historial = await db.CambiosCantidadActividad.AsNoTracking()
            .Where(c => c.ProyectoId == act.ProyectoId && c.CodigoWBS == act.Codigo
                        && (c.CantidadAnterior != c.CantidadNueva || c.UnidadAnterior != c.UnidadNueva))
            .OrderByDescending(c => c.FechaCreacion)
            .ToListAsync();

        return new Detalle { Actividad = act, Resumen = fila, Reportes = reportes, Historial = historial };
    }

    /// <summary>
    /// Proyectos cuyas actividades se manejan desde este: el mismo, o sus plantas si es un proyecto
    /// general (su cronograma propio es solo de referencia y no recibe cantidades).
    /// </summary>
    public async Task<List<int>> ProyectosDeAsync(int proyectoId)
    {
        var esGeneral = await db.Proyectos.AsNoTracking().Where(p => p.Id == proyectoId).Select(p => p.EsGeneral).FirstOrDefaultAsync();
        if (!esGeneral) return [proyectoId];
        return await db.Proyectos.AsNoTracking().Where(p => p.ProyectoGeneralId == proyectoId).Select(p => p.Id).ToListAsync();
    }

    /// <summary>
    /// Actividades hoja del cronograma vigente con su ruta (padres) y la planta leída de ella.
    /// Desde un proyecto general: las de todas sus plantas, con el nombre de la planta delante de la ruta
    /// (así una fila "VL 1" del Excel encuentra las actividades del proyecto VL 1).
    /// </summary>
    public async Task<List<ActividadOpcion>> OpcionesAsync(int proyectoId)
    {
        var general = await db.Proyectos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == proyectoId);
        if (general is { EsGeneral: true })
        {
            var plantas = await db.Proyectos.AsNoTracking().Where(p => p.ProyectoGeneralId == proyectoId)
                .OrderBy(p => p.Nombre).ToListAsync();
            var todasPlantas = new List<ActividadOpcion>();
            foreach (var pl in plantas)
                todasPlantas.AddRange(await OpcionesProyectoAsync(pl.Id, pl.Nombre));
            return todasPlantas;
        }
        return await OpcionesProyectoAsync(proyectoId, null);
    }

    private async Task<List<ActividadOpcion>> OpcionesProyectoAsync(int proyectoId, string? nombrePlanta)
    {
        var vigente = await db.CronogramasVersion.AsNoTracking()
            .FirstOrDefaultAsync(v => v.ProyectoId == proyectoId && v.EsVigente);
        var todas = await db.ActividadesWBS.AsNoTracking()
            .Where(a => a.ProyectoId == proyectoId && a.Activo && (vigente == null || a.CronogramaVersionId == vigente.Id))
            .ToListAsync();
        var hojas = (await informes.ActividadesHojaVigentesAsync(proyectoId)).Select(h => h.Id).ToHashSet();
        var porId = todas.ToDictionary(a => a.Id);

        return todas.Where(a => hojas.Contains(a.Id))
            .Select(a =>
            {
                var nombres = new List<string> { a.Nombre };
                var p = a.ActividadPadreId;
                for (var i = 0; p is int pid && porId.TryGetValue(pid, out var padre) && i < 10; i++)
                {
                    nombres.Insert(0, padre.Nombre);
                    p = padre.ActividadPadreId;
                }
                if (nombrePlanta is not null) nombres.Insert(0, nombrePlanta);
                var ruta = string.Join(" › ", nombres);
                var num = NumeroPlanta(ruta);
                return new ActividadOpcion
                {
                    Id = a.Id, ProyectoId = a.ProyectoId, ProyectoNombre = nombrePlanta,
                    Codigo = a.CodigoWBS, Nombre = a.Nombre, Ruta = ruta,
                    Planta = nombrePlanta ?? (num is null ? "General" : EtiquetaPlanta(ruta, num.Value)),
                    CantidadTotal = a.CantidadTotal, Unidad = a.Unidad,
                    Ejecutado = a.CantidadEjecutadaAcumulada, AvanceReal = a.AvanceReal
                };
            })
            .OrderBy(a => OrdenWbs(a.Codigo))
            .ToList();
    }

    // ==================== Utilidades ====================

    private static bool Pendiente(string? revision)
    {
        if (string.IsNullOrWhiteSpace(revision)) return false;
        var n = Normalizar(revision);
        return n.Contains("pendiente") || n.Contains("revision");
    }

    /// <summary>Estado de revisión de varias filas: si alguna está pendiente o en revisión, ese manda.</summary>
    private static string? Revision(IEnumerable<string?> estados)
    {
        var lista = estados.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s!.Trim()).Distinct().ToList();
        return lista.FirstOrDefault(Pendiente) ?? lista.FirstOrDefault();
    }

    public static string OrdenWbs(string codigo) =>
        string.Join(".", codigo.Split('.').Select(p => p.PadLeft(4, '0')));

    private static readonly HashSet<string> Vacias =
        ["de", "del", "la", "el", "los", "las", "para", "con", "por", "y", "en", "suministro", "sistema",
         "total", "tipo", "general", "planta", "plantas", "otros", "varios",
         // palabras de compras y logística que no distinguen actividades ("Envío de material a obra …")
         "envio", "material", "materiales", "obra", "obras"];

    internal static HashSet<string> Raices(string texto) =>
        Normalizar(texto)
            .Split([' ', ',', '.', ';', ':', '-', '/', '(', ')', '›', '"', '\'', '+'], StringSplitOptions.RemoveEmptyEntries)
            .Where(p => p.Length >= 4 && !Vacias.Contains(p) && !p.Any(char.IsDigit))
            .Select(p => p.Length > 5 ? p[..5] : p)
            .ToHashSet();

    /// <summary>
    /// Actividades de compra o despacho ("OC Cable MT", "Envío de material a obra Hincas"): no miden
    /// avance de obra, así que la sugerencia automática no las propone (en Villanueva compiten
    /// con "Hincado", "Instalación de Inversores", etc.).
    /// </summary>
    public static bool EsCompraODespacho(string nombre)
    {
        var n = Normalizar(nombre);
        return n.StartsWith("oc ") || n.StartsWith("orden de compra") || n.StartsWith("envio ");
    }

    /// <summary>Número de planta en un texto: "VL 1", "VL1", "Planta 2", "P3".</summary>
    public static int? NumeroPlanta(string texto)
    {
        var m = PlantaEnTexto().Match(Normalizar(texto));
        return m.Success ? int.Parse(m.Groups[1].Value) : null;
    }

    private static string EtiquetaPlanta(string ruta, int num)
    {
        var m = PrefijoPlanta().Match(Normalizar(ruta));
        var pref = m.Success ? m.Groups[1].Value : "planta";
        return pref == "planta" ? $"Planta {num}" : $"{pref.ToUpperInvariant()} {num}";
    }

    private static string? Recortar(string? s, int max) => s is null ? null : s.Length <= max ? s : s[..max];

    [GeneratedRegex(@"\b(?:vl|planta|pl)\s*0*(\d{1,2})\b")]
    private static partial Regex PlantaEnTexto();

    [GeneratedRegex(@"\b(vl|planta|pl)\s*0*\d{1,2}\b")]
    private static partial Regex PrefijoPlanta();
}
