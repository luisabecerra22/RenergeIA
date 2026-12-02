using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using RenergeIA.Core.Entities;
using RenergeIA.Infrastructure.Data;

namespace RenergeIA.Web.Services;

/// <summary>
/// Guarda y entrega los archivos que suben los usuarios desde la base de datos (tabla
/// ArchivosAlmacenados). El disco del contenedor de Cloud Run se reinicia en cada despliegue,
/// así que NADA que suba un usuario debe quedar en wwwroot.
/// Usa su propio DbContext (scope aparte) para no guardar por accidente cambios pendientes
/// del DbContext compartido del circuito de Blazor.
/// </summary>
public partial class ArchivoService(IServiceScopeFactory scopes)
{
    public const string PrefijoUrl = "/archivos/";

    /// <summary>Guarda el archivo y devuelve su URL ("/archivos/{clave}/{nombre}").</summary>
    public async Task<string> GuardarAsync(Stream contenido, string nombreOriginal, string categoria,
        int? proyectoId = null, string? subidoPor = null, CancellationToken ct = default)
    {
        using var ms = new MemoryStream();
        await contenido.CopyToAsync(ms, ct);
        var nombre = NombreSeguro(nombreOriginal);
        var archivo = new ArchivoAlmacenado
        {
            NombreArchivo = nombre,
            MimeType = MimeDe(nombre),
            Tamano = ms.Length,
            Categoria = categoria,
            ProyectoId = proyectoId,
            Contenido = ms.ToArray(),
            SubidoPor = subidoPor
        };
        using var scope = scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<RenergeIADbContext>();
        db.ArchivosAlmacenados.Add(archivo);
        await db.SaveChangesAsync(ct);
        return $"{PrefijoUrl}{archivo.Clave:N}/{Uri.EscapeDataString(nombre)}";
    }

    /// <summary>Lee un archivo por su URL o ruta. Null si no existe (p. ej. uno viejo de /uploads que se perdió).</summary>
    public async Task<(byte[] Contenido, string MimeType, string Nombre)?> LeerAsync(string? url, CancellationToken ct = default)
    {
        if (ClaveDe(url) is not Guid clave) return null;
        using var scope = scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<RenergeIADbContext>();
        var a = await db.ArchivosAlmacenados.AsNoTracking().Where(x => x.Clave == clave)
            .Select(x => new { x.Contenido, x.MimeType, x.NombreArchivo }).FirstOrDefaultAsync(ct);
        return a is null ? null : (a.Contenido, a.MimeType, a.NombreArchivo);
    }

    public async Task EliminarAsync(string? url)
    {
        if (ClaveDe(url) is not Guid clave) return;
        try
        {
            using var scope = scopes.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<RenergeIADbContext>();
            await db.ArchivosAlmacenados.Where(x => x.Clave == clave).ExecuteDeleteAsync();
        }
        catch { /* un archivo que no se pudo borrar no debe interrumpir la pantalla */ }
    }

    /// <summary>Acepta "/archivos/{clave}/…" o "archivos/{clave}/…" (como lo guarda Documentos).</summary>
    public static Guid? ClaveDe(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return null;
        var m = UrlArchivo().Match(url);
        return m.Success && Guid.TryParseExact(m.Groups[1].Value, "N", out var g) ? g : null;
    }

    /// <summary>Archivo de antes del cambio (wwwroot/uploads): ya no existe tras los despliegues.</summary>
    public static bool EsRutaAntigua(string? url) =>
        !string.IsNullOrWhiteSpace(url) && url.TrimStart('/').StartsWith("uploads/", StringComparison.OrdinalIgnoreCase);

    public static string NombreSeguro(string nombre)
    {
        var n = Path.GetFileName(nombre ?? "archivo");
        n = Regex.Replace(n, @"[\\/:*?""<>|\x00-\x1F]", "_").Trim();
        if (n.Length == 0) n = "archivo";
        return n.Length <= 200 ? n : n[^200..];
    }

    public static string MimeDe(string nombre) => Path.GetExtension(nombre).ToLowerInvariant() switch
    {
        ".pdf" => "application/pdf",
        ".png" => "image/png",
        ".jpg" or ".jpeg" => "image/jpeg",
        ".gif" => "image/gif",
        ".webp" => "image/webp",
        ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        ".xls" => "application/vnd.ms-excel",
        ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        ".doc" => "application/msword",
        ".zip" => "application/zip",
        ".rar" => "application/vnd.rar",
        ".dwg" => "image/vnd.dwg",
        ".dxf" => "image/vnd.dxf",
        ".txt" => "text/plain",
        ".csv" => "text/csv",
        _ => "application/octet-stream"
    };

    /// <summary>Tipos que el navegador puede mostrar en su pestaña; el resto se descarga.</summary>
    public static bool SeMuestraEnNavegador(string mime) =>
        mime is "application/pdf" or "image/png" or "image/jpeg" or "image/gif" or "image/webp";

    [GeneratedRegex(@"(?:^|/)archivos/([0-9a-fA-F]{32})(?:/|$)")]
    private static partial Regex UrlArchivo();
}
