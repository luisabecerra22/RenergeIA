using System.Globalization;
using Microsoft.EntityFrameworkCore;
using RenergeIA.Core.Entities;
using RenergeIA.Core.Enums;
using RenergeIA.Core.Helpers;
using RenergeIA.Infrastructure.Data;

namespace RenergeIA.Web.Services;

/// <summary>
/// Proyecto general (p. ej. Villanueva) que suma a sus plantas (VL 1…VL 4), definido por la usuaria
/// el 2026-12-01: avance y Curva S = promedio de las plantas con PESOS IGUALES; costos sumados en COP;
/// restricciones, informes y documentos de todas juntos. El cronograma propio del general es solo de
/// referencia (fechas macro e hitos contractuales) y NO entra en el avance.
/// </summary>
public class ProyectoGeneralService(RenergeIADbContext db, PortafolioService portafolio, InformeDiarioService informes)
{
    public sealed class PlantaResumen
    {
        public Proyecto Proyecto { get; init; } = null!;
        public IndicadoresProyecto Indicadores { get; init; } = null!;
        public decimal Peso { get; init; }
        public DateTime? UltimoInforme { get; init; }
        public EstadoInforme? EstadoUltimoInforme { get; init; }
    }

    public sealed class FilaConPlanta<T>
    {
        public string Planta { get; init; } = "";
        public int ProyectoId { get; init; }
        public T Item { get; init; } = default!;
    }

    public sealed class Hito
    {
        public string Nombre { get; init; } = "";
        public DateTime Fecha { get; init; }
        /// <summary>Plantas cuyo cronograma termina después de la fecha del hito.</summary>
        public List<string> PlantasDespues { get; init; } = [];
    }

    public sealed class ResumenGeneral
    {
        public Proyecto General { get; init; } = null!;
        public IndicadoresProyecto Indicadores { get; init; } = null!;
        public List<PlantaResumen> Plantas { get; init; } = [];
        public CurvaSData Curva { get; init; } = new();
        public Dictionary<int, CurvaSData> CurvasPlantas { get; init; } = [];
        public List<FilaConPlanta<Restriccion>> Restricciones { get; init; } = [];
        public List<FilaConPlanta<InformeDiario>> Informes { get; init; } = [];
        public List<FilaConPlanta<Documento>> DocumentosPendientes { get; init; } = [];
        public List<Hito> Hitos { get; init; } = [];
    }

    public Task<List<Proyecto>> PlantasAsync(int generalId) =>
        db.Proyectos.AsNoTracking().Where(p => p.ProyectoGeneralId == generalId)
            .OrderBy(p => p.Nombre).ToListAsync();

    public async Task<ResumenGeneral?> ResumenAsync(int generalId)
    {
        var general = await db.Proyectos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == generalId);
        if (general is null || !general.EsGeneral) return null;
        var plantas = await PlantasAsync(generalId);
        var hoy = SeguimientoDocumento.HoyColombia();

        var resumenes = new List<PlantaResumen>();
        var curvas = new Dictionary<int, CurvaSData>();
        var peso = plantas.Count == 0 ? 0 : Math.Round(100m / plantas.Count, 2);
        foreach (var p in plantas)
        {
            var ind = await portafolio.ObtenerProyectoAsync(p.Id);
            if (ind is null) continue;
            curvas[p.Id] = await informes.DatosCurvaSAsync(p.Id);
            var ultimo = await db.InformesDiarios.AsNoTracking().Where(i => i.ProyectoId == p.Id)
                .OrderByDescending(i => i.Fecha).Select(i => new { i.Fecha, i.Estado }).FirstOrDefaultAsync();
            resumenes.Add(new PlantaResumen
            {
                Proyecto = p, Indicadores = ind, Peso = peso,
                UltimoInforme = ultimo?.Fecha, EstadoUltimoInforme = ultimo?.Estado
            });
        }

        var ids = plantas.Select(p => p.Id).ToList();
        var nombre = plantas.ToDictionary(p => p.Id, p => p.Nombre);

        var restricciones = (await db.Restricciones.AsNoTracking()
                .Where(r => ids.Contains(r.ProyectoId) && (r.Estado == EstadoRestriccion.Abierta || r.Estado == EstadoRestriccion.EnGestion))
                .ToListAsync())
            .OrderBy(r => r.FechaCompromiso is { } f && f.Date < hoy ? 0 : 1)
            .ThenBy(r => r.FechaCompromiso ?? DateTime.MaxValue)
            .Select(r => new FilaConPlanta<Restriccion> { Planta = nombre[r.ProyectoId], ProyectoId = r.ProyectoId, Item = r })
            .ToList();

        var informesRecientes = (await db.InformesDiarios.AsNoTracking()
                .Where(i => ids.Contains(i.ProyectoId))
                .OrderByDescending(i => i.Fecha).Take(40).ToListAsync())
            .Select(i => new FilaConPlanta<InformeDiario> { Planta = nombre[i.ProyectoId], ProyectoId = i.ProyectoId, Item = i })
            .ToList();

        var documentos = (await db.Documentos.AsNoTracking().Where(d => ids.Contains(d.ProyectoId)).ToListAsync())
            .Where(SeguimientoDocumento.RequiereAtencion)
            .OrderByDescending(d => SeguimientoDocumento.DiasSinAtender(d) ?? 0)
            .Select(d => new FilaConPlanta<Documento> { Planta = nombre[d.ProyectoId], ProyectoId = d.ProyectoId, Item = d })
            .ToList();

        // Hitos del cronograma general (solo referencia): actividades sin duración.
        var hitos = new List<Hito>();
        var hojasGeneral = await informes.ActividadesHojaVigentesAsync(generalId);
        foreach (var h in hojasGeneral.Where(a => a.FechaFinPlaneada.Date <= a.FechaInicioPlaneada.Date)
                                      .OrderBy(a => a.FechaFinPlaneada))
        {
            hitos.Add(new Hito
            {
                Nombre = h.Nombre,
                Fecha = h.FechaFinPlaneada.Date,
                PlantasDespues = resumenes.Where(r => r.Indicadores.FechaProyectada is { } fp && fp > h.FechaFinPlaneada.Date)
                    .Select(r => r.Proyecto.Nombre).ToList()
            });
        }

        return new ResumenGeneral
        {
            General = general,
            Indicadores = Sumar(general, resumenes.Select(r => r.Indicadores).ToList(), restricciones.Select(r => r.Item).ToList(), hoy),
            Plantas = resumenes,
            Curva = CombinarCurvas(curvas.Values.ToList(), hoy),
            CurvasPlantas = curvas,
            Restricciones = restricciones,
            Informes = informesRecientes,
            DocumentosPendientes = documentos,
            Hitos = hitos
        };
    }

    /// <summary>Indicadores del general: avance = promedio simple de las plantas; costos y restricciones sumados.</summary>
    public static IndicadoresProyecto Sumar(Proyecto general, List<IndicadoresProyecto> plantas,
        List<Restriccion> abiertas, DateTime hoy)
    {
        var ind = new IndicadoresProyecto
        {
            ProyectoId = general.Id, Codigo = general.Codigo, Nombre = general.Nombre, Cliente = general.Cliente,
            CapacidadKWp = plantas.Sum(p => p.CapacidadKWp) is var cap && cap > 0 ? cap : general.CapacidadKWp,
            EstadoProyecto = general.Estado, EsGeneral = true,
            FechaContractual = general.FechaFinPlaneada.Year > 2000 ? general.FechaFinPlaneada.Date : null
        };
        var conCronograma = plantas.Where(p => p.TieneCronograma).ToList();
        ind.TieneCronograma = conCronograma.Count > 0;
        if (ind.TieneCronograma)
        {
            // Pesos iguales sobre TODAS las plantas: una sin cronograma cuenta en 0 % y se avisa.
            ind.AvanceProgramado = Math.Round(conCronograma.Sum(p => p.AvanceProgramado) / plantas.Count, 1);
            ind.AvanceReal = Math.Round(conCronograma.Sum(p => p.AvanceReal) / plantas.Count, 1);
            ind.Brecha = Math.Round(ind.AvanceReal - ind.AvanceProgramado, 1);
            ind.Indice = ind.AvanceProgramado > 0 ? Math.Round(ind.AvanceReal / ind.AvanceProgramado, 2) : null;
            ind.FechaInicio = conCronograma.Where(p => p.FechaInicio is not null).Select(p => p.FechaInicio).Min();
            ind.FechaProyectada = conCronograma.Where(p => p.FechaProyectada is not null).Select(p => p.FechaProyectada).Max();
            ind.VersionCronograma = conCronograma.Count < plantas.Count
                ? $"{conCronograma.Count} de {plantas.Count} plantas con cronograma" : $"{plantas.Count} plantas";
        }
        if (ind.FechaContractual is null)
            ind.FechaContractual = plantas.Where(p => p.FechaContractual is not null).Select(p => p.FechaContractual).Max();
        if (ind.FechaContractual is { } fc && ind.FechaProyectada is { } fpr)
            ind.RetrasoDias = (int)(fpr - fc).TotalDays;

        ind.UltimoInforme = plantas.Where(p => p.UltimoInforme is not null).Select(p => p.UltimoInforme).Max();
        ind.UltimoDatoAvance = plantas.Where(p => p.UltimoDatoAvance is not null).Select(p => p.UltimoDatoAvance).Max();

        ind.Presupuesto = plantas.Sum(p => p.Presupuesto);
        ind.Ejecutado = plantas.Sum(p => p.Ejecutado);
        ind.Comprometido = plantas.Sum(p => p.Comprometido);
        ind.Sobrecosto = plantas.Sum(p => p.Sobrecosto);
        ind.TieneCostos = ind.Presupuesto > 0;
        ind.FechaCorteCostos = plantas.Where(p => p.FechaCorteCostos is not null).Select(p => p.FechaCorteCostos).Max();
        ind.CostosPorCategoria = plantas.SelectMany(p => p.CostosPorCategoria)
            .GroupBy(c => c.Categoria)
            .Select(g => new CostoCategoria
            {
                Categoria = g.Key, Presupuesto = g.Sum(c => c.Presupuesto), Ejecutado = g.Sum(c => c.Ejecutado),
                Comprometido = g.Sum(c => c.Comprometido), Sobrecosto = g.Sum(c => c.Sobrecosto)
            })
            .OrderByDescending(c => c.Presupuesto).ToList();

        ind.RestriccionesAbiertas = abiertas.Count;
        ind.RestriccionesVencidas = abiertas.Count(r => r.FechaCompromiso is { } f && f.Date < hoy);
        var principal = abiertas.FirstOrDefault();
        if (principal is not null)
        {
            ind.PrincipalBloqueo = principal.Descripcion;
            ind.BloqueoNumero = principal.Numero;
            ind.ResponsableBloqueo = principal.Responsable;
            ind.PlanBloqueo = principal.Plan;
            ind.ImpactoBloqueo = principal.Impacto;
            ind.BloqueoDiasVencido = principal.FechaCompromiso is { } fcomp && fcomp.Date < hoy ? (int)(hoy - fcomp.Date).TotalDays : null;
        }
        PortafolioService.Clasificar(ind, hoy);
        if (plantas.Count == 0)
        {
            ind.Estado = "Sin información";
            ind.Motivo = "aún no tiene plantas asignadas";
        }
        return ind;
    }

    /// <summary>
    /// Curva S del general: en cada fecha (unión de las fechas de las plantas) el promedio de las
    /// plantas con pesos iguales. Antes de que empiece la curva de una planta cuenta 0 %; después de
    /// su último punto conserva su último valor. El real solo llega hasta la fecha de corte.
    /// </summary>
    public static CurvaSData CombinarCurvas(List<CurvaSData> curvas, DateTime hoy)
    {
        var res = new CurvaSData { FechaCorte = hoy };
        var conDatos = curvas.Where(c => c.FechasIso.Count > 0).ToList();
        if (curvas.Count == 0 || conDatos.Count == 0) return res;

        var series = conDatos.Select(c =>
        {
            var puntos = new List<(DateTime F, double P, double? R)>();
            for (var i = 0; i < c.FechasIso.Count; i++)
                if (DateTime.TryParse(c.FechasIso[i], CultureInfo.InvariantCulture, DateTimeStyles.None, out var f))
                    puntos.Add((f.Date, c.AvancePlanificado.ElementAtOrDefault(i), i < c.AvanceReal.Count ? c.AvanceReal[i] : null));
            return puntos.OrderBy(p => p.F).ToList();
        }).ToList();

        var fechas = series.SelectMany(s => s.Select(p => p.F)).Distinct().OrderBy(f => f).ToList();
        var n = (double)curvas.Count; // pesos iguales sobre todas las plantas
        foreach (var f in fechas)
        {
            double plan = 0, real = 0;
            var hayReal = f <= hoy;
            foreach (var s in series)
            {
                var previo = s.LastOrDefault(p => p.F <= f);
                if (previo.F == default) continue; // aún no empieza: 0 %
                plan += previo.P;
                if (hayReal)
                {
                    var r = s.LastOrDefault(p => p.F <= f && p.R is not null);
                    real += r.F == default ? 0 : r.R ?? 0;
                }
            }
            res.FechasIso.Add(f.ToString("yyyy-MM-dd"));
            res.Fechas.Add(f.ToString("dd/MM/yy"));
            res.AvancePlanificado.Add(Math.Round(plan / n, 1));
            res.AvanceReal.Add(hayReal ? Math.Round(real / n, 1) : null);
            res.RealEstimado.Add(false);
        }
        res.PlanificadoHoy = Math.Round(curvas.Sum(c => c.PlanificadoHoy) / n, 1);
        res.EjecutadoHoy = Math.Round(curvas.Sum(c => c.EjecutadoHoy) / n, 1);
        res.TotalActividades = curvas.Sum(c => c.TotalActividades);
        return res;
    }

    /// <summary>Guarda qué plantas suma un proyecto general (las demás quedan independientes).</summary>
    public async Task<string?> GuardarPlantasAsync(int generalId, bool esGeneral, IReadOnlyCollection<int> plantasIds)
    {
        var general = await db.Proyectos.FirstOrDefaultAsync(p => p.Id == generalId);
        if (general is null) return "El proyecto ya no existe.";
        if (esGeneral && general.ProyectoGeneralId is not null)
            return "Este proyecto es planta de otro proyecto general; quítalo de allí antes de volverlo general.";
        if (plantasIds.Contains(generalId)) return "Un proyecto no puede sumarse a sí mismo.";

        var elegidas = esGeneral
            ? await db.Proyectos.Where(p => plantasIds.Contains(p.Id)).ToListAsync()
            : [];
        if (elegidas.Any(p => p.EsGeneral))
            return $"{elegidas.First(p => p.EsGeneral).Nombre} es un proyecto general: no puede ser planta de otro.";
        var ocupada = elegidas.FirstOrDefault(p => p.ProyectoGeneralId is int g && g != generalId);
        if (ocupada is not null) return $"{ocupada.Nombre} ya pertenece a otro proyecto general.";

        general.EsGeneral = esGeneral;
        var actuales = await db.Proyectos.Where(p => p.ProyectoGeneralId == generalId).ToListAsync();
        foreach (var p in actuales.Where(p => !elegidas.Any(e => e.Id == p.Id))) p.ProyectoGeneralId = null;
        foreach (var p in elegidas) p.ProyectoGeneralId = generalId;
        await db.SaveChangesAsync();
        return null;
    }
}
