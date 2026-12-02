namespace RenergeIA.Core.Entities;

/// <summary>
/// Archivo subido por los usuarios (evidencias de checklists y auditorías, versiones de documentos,
/// documentos de control de ingreso) guardado en la base de datos. Antes se guardaban en
/// wwwroot/uploads del contenedor y Cloud Run los borraba en cada despliegue.
/// Se sirve en /archivos/{Clave}/{NombreArchivo}, solo con sesión iniciada.
/// </summary>
public class ArchivoAlmacenado : EntidadBase
{
    public Guid Clave { get; set; } = Guid.NewGuid();
    public string NombreArchivo { get; set; } = string.Empty;
    public string MimeType { get; set; } = "application/octet-stream";
    public long Tamano { get; set; }
    /// <summary>evidencia-checklist, evidencia-auditoria, documento, control-ingreso…</summary>
    public string Categoria { get; set; } = string.Empty;
    public int? ProyectoId { get; set; }
    public byte[] Contenido { get; set; } = [];
    public string? SubidoPor { get; set; }
}
