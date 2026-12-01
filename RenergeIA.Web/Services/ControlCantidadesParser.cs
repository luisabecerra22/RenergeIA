using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using ClosedXML.Excel;

namespace RenergeIA.Web.Services;

/// <summary>
/// Lector del "Control de cantidades" (ej. Control cantidades COS6VL 13.11.26.xlsx, hoja
/// Suministros): Tipo suministro, Planta, Concepto, Descripción, Propuestas, Ingeniería,
/// Construcción, Unidad, …, Revisión Ing, Revisión Cons. Las columnas se buscan por el
/// NOMBRE del encabezado, en la primera fila que trae Concepto + Descripción + Unidad.
/// </summary>
public static partial class ControlCantidadesParser
{
    public enum TipoPlanta { Planta, General, Total, SinPlanta }

    public sealed class FilaCantidad
    {
        public string Hoja { get; set; } = "";
        public int Fila { get; set; }
        public string? TipoSuministro { get; set; }
        public string? PlantaOriginal { get; set; }
        /// <summary>"VL 1", "VL General", "VL" (total) o "" (sin planta).</summary>
        public string Planta { get; set; } = "";
        public TipoPlanta TipoPlanta { get; set; }
        public string Concepto { get; set; } = "";
        public string Descripcion { get; set; } = "";
        public decimal? Propuesta { get; set; }
        public decimal? Ingenieria { get; set; }
        public decimal? Construccion { get; set; }
        public string? Unidad { get; set; }
        public string? Comentario { get; set; }
        public string? RevisionIngenieria { get; set; }
        public string? RevisionConstruccion { get; set; }

        public bool TieneCantidad => Propuesta is not null || Ingenieria is not null || Construccion is not null;

        /// <summary>Identidad de la fila para recordar a qué actividad se asignó.</summary>
        public string Clave => string.Join("|", new[] { TipoSuministro, Planta, Concepto, Descripcion, Unidad }
            .Select(s => Normalizar(s ?? "")));

        public string Etiqueta => $"{(Planta == "" ? "(sin planta)" : Planta)} · {Concepto} · {Descripcion}";
    }

    public sealed class Resultado
    {
        public string Hoja { get; set; } = "";
        public List<FilaCantidad> Filas { get; } = [];
        public List<string> Advertencias { get; } = [];
    }

    public static Resultado Leer(Stream archivo)
    {
        var res = new Resultado();
        using var wb = new XLWorkbook(archivo);

        foreach (var ws in wb.Worksheets)
        {
            var (filaEnc, cols) = BuscarEncabezados(ws);
            if (filaEnc == 0) continue;
            res.Hoja = ws.Name;

            var ultima = ws.LastRowUsed()?.RowNumber() ?? filaEnc;
            for (var r = filaEnc + 1; r <= ultima; r++)
            {
                string? Texto(string col) => cols.TryGetValue(col, out var c) ? TextoCelda(ws.Cell(r, c)) : null;
                decimal? Numero(string col) => cols.TryGetValue(col, out var c) ? NumeroCelda(ws.Cell(r, c)) : null;

                var concepto = Texto("concepto");
                var descripcion = Texto("descripcion");
                if (string.IsNullOrWhiteSpace(concepto) && string.IsNullOrWhiteSpace(descripcion)) continue;

                var plantaOriginal = Texto("planta");
                var (planta, tipo) = NormalizarPlanta(plantaOriginal);
                res.Filas.Add(new FilaCantidad
                {
                    Hoja = ws.Name,
                    Fila = r,
                    TipoSuministro = Texto("tipo"),
                    PlantaOriginal = plantaOriginal,
                    Planta = planta,
                    TipoPlanta = tipo,
                    Concepto = concepto ?? "",
                    Descripcion = descripcion ?? "",
                    Propuesta = Numero("propuesta"),
                    Ingenieria = Numero("ingenieria"),
                    Construccion = Numero("construccion"),
                    Unidad = NormalizarUnidad(Texto("unidad")),
                    Comentario = Texto("comentario"),
                    RevisionIngenieria = Texto("revisioning"),
                    RevisionConstruccion = Texto("revisioncons"),
                });
            }
            break; // una sola hoja de cantidades por archivo
        }

        if (res.Filas.Count == 0)
            res.Advertencias.Add("No se encontró una hoja con los encabezados Concepto, Descripción y Unidad.");
        return res;
    }

    private static (int Fila, Dictionary<string, int> Cols) BuscarEncabezados(IXLWorksheet ws)
    {
        var ultima = Math.Min(ws.LastRowUsed()?.RowNumber() ?? 0, 30);
        var ultimaCol = Math.Min(ws.LastColumnUsed()?.ColumnNumber() ?? 0, 60);
        for (var r = 1; r <= ultima; r++)
        {
            var cols = new Dictionary<string, int>();
            for (var c = 1; c <= ultimaCol; c++)
            {
                var t = Normalizar(TextoCelda(ws.Cell(r, c)) ?? "");
                if (t == "") continue;
                string? clave = t switch
                {
                    "tipo suministro" or "tipo de suministro" or "tipo" => "tipo",
                    "planta" => "planta",
                    "concepto" => "concepto",
                    "descripcion" or "descripcon" => "descripcion",
                    "propuesta" or "propuestas" => "propuesta",
                    "ingenieria" => "ingenieria",
                    "construccion" => "construccion",
                    "unidad" => "unidad",
                    "comentario" or "comentarios" => "comentario",
                    "revision ing" or "revision ingenieria" => "revisioning",
                    "revision cons" or "revision construccion" => "revisioncons",
                    _ => null
                };
                if (clave is not null) cols.TryAdd(clave, c);
            }
            if (cols.ContainsKey("concepto") && cols.ContainsKey("descripcion") && cols.ContainsKey("unidad")
                && (cols.ContainsKey("ingenieria") || cols.ContainsKey("construccion") || cols.ContainsKey("propuesta")))
                return (r, cols);
        }
        return (0, new());
    }

    /// <summary>"VL1" → "VL 1"; "VL" o "VL " = total de las plantas; "VL General" = obras comunes.</summary>
    public static (string Planta, TipoPlanta Tipo) NormalizarPlanta(string? texto)
    {
        var t = Regex.Replace((texto ?? "").Trim(), @"\s+", " ");
        if (t == "") return ("", TipoPlanta.SinPlanta);
        var m = PlantaNumerada().Match(t);
        if (m.Success) return ($"{m.Groups[1].Value.ToUpperInvariant()} {int.Parse(m.Groups[2].Value)}", TipoPlanta.Planta);
        if (Normalizar(t).Contains("general")) return (t, TipoPlanta.General);
        if (PlantaSola().IsMatch(t)) return (t.ToUpperInvariant(), TipoPlanta.Total);
        return (t, TipoPlanta.Planta);
    }

    private static string? NormalizarUnidad(string? u)
    {
        if (string.IsNullOrWhiteSpace(u)) return null;
        var t = u.Trim();
        return Normalizar(t) switch
        {
            "m3" or "m³" => "m3",
            "m2" or "m²" => "m2",
            "und" or "un" or "unidad" or "unidades" => "und",
            _ => t
        };
    }

    private static string? TextoCelda(IXLCell c)
    {
        try
        {
            var v = c.Value;
            if (v.IsBlank) return null;
            var s = v.IsNumber ? v.GetNumber().ToString(CultureInfo.InvariantCulture) : v.ToString();
            s = s.Trim();
            return s == "" ? null : s;
        }
        catch { return null; }
    }

    private static decimal? NumeroCelda(IXLCell c)
    {
        try
        {
            var v = c.Value;
            if (v.IsBlank || v.IsError) return null;
            // 0 = cantidad aún no definida (no sirve como total): se trata como vacía.
            if (v.IsNumber) { var d = (decimal)v.GetNumber(); return d == 0 ? null : d; }
            var s = v.ToString().Trim().Replace(" ", "");
            if (s == "" || s == "-") return null;
            // "1.234,5" (es) o "1,234.5" (en)
            if (s.Contains(',') && s.Contains('.'))
                s = s.LastIndexOf(',') > s.LastIndexOf('.') ? s.Replace(".", "").Replace(',', '.') : s.Replace(",", "");
            else s = s.Replace(',', '.');
            return decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out var n) && n != 0 ? n : null;
        }
        catch { return null; }
    }

    public static string Normalizar(string texto)
    {
        var sinTildes = new string((texto ?? "").Trim().ToLowerInvariant()
            .Normalize(NormalizationForm.FormD)
            .Where(ch => CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
            .ToArray());
        return Regex.Replace(sinTildes.Normalize(NormalizationForm.FormC), @"\s+", " ");
    }

    [GeneratedRegex(@"^([A-Za-z]{1,4})\s*0*(\d{1,2})$")]
    private static partial Regex PlantaNumerada();

    [GeneratedRegex(@"^[A-Za-z]{1,4}$")]
    private static partial Regex PlantaSola();
}
