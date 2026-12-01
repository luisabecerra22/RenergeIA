namespace RenergeIA.Core.Entities;

/// <summary>
/// Memoria de la carga del control de cantidades: qué actividad del cronograma recibe cada
/// fila del Excel. Va por CÓDIGO WBS para sobrevivir las reprogramaciones. CodigoWBS vacío
/// = la fila no mide avance de ninguna actividad (decidido por la persona que cargó).
/// </summary>
public class EquivalenciaCantidad : EntidadBase
{
    public int ProyectoId { get; set; }
    public Proyecto Proyecto { get; set; } = null!;

    /// <summary>Tipo|planta|concepto|descripción|unidad normalizados (sin tildes ni mayúsculas).</summary>
    public string ClaveFila { get; set; } = string.Empty;
    public string? CodigoWBS { get; set; }
    public string? AsignadoPor { get; set; }
}

/// <summary>
/// Historial de la cantidad total de una actividad: cada carga del Excel o edición manual
/// que la cambia deja una fila (antes → después, fuente, persona y avance recalculado).
/// También guarda el estado de revisión de la fila del Excel que la originó.
/// </summary>
public class CambioCantidadActividad : EntidadBase
{
    public int ProyectoId { get; set; }
    public Proyecto Proyecto { get; set; } = null!;

    public string CodigoWBS { get; set; } = string.Empty;
    public int? ActividadWBSId { get; set; }

    public decimal? CantidadAnterior { get; set; }
    public decimal? CantidadNueva { get; set; }
    public string? UnidadAnterior { get; set; }
    public string? UnidadNueva { get; set; }

    /// <summary>Construcción, Ingeniería, Propuesta o Manual.</summary>
    public string Fuente { get; set; } = string.Empty;
    /// <summary>Excel o Manual.</summary>
    public string Origen { get; set; } = string.Empty;
    /// <summary>Regla usada en la carga: cascada, ingenieria o construccion.</summary>
    public string? Regla { get; set; }
    public string? Archivo { get; set; }
    /// <summary>Filas del Excel que suman esta cantidad (planta · descripción).</summary>
    public string? FilasExcel { get; set; }
    public string? RevisionIngenieria { get; set; }
    public string? RevisionConstruccion { get; set; }
    public string? Motivo { get; set; }
    public string? Usuario { get; set; }

    public decimal? AvanceAnterior { get; set; }
    public decimal? AvanceNuevo { get; set; }
}
