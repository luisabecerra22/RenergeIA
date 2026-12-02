using Microsoft.AspNetCore.Components.Forms;
using RenergeIA.Core.Entities.HSEQ;
using System.Text;

namespace RenergeIA.Web.Services;

public class ChecklistISO9001Service
{
    private readonly ArchivoService _archivos;

    public ChecklistISO9001Service(ArchivoService archivos) => _archivos = archivos;

    // La evidencia queda en la base de datos (ArchivosAlmacenados), no en el disco del contenedor.
    public async Task<string> GuardarEvidenciaAsync(IBrowserFile file, int proyectoId, long maxBytes = 10_000_000)
    {
        await using var s = file.OpenReadStream(maxAllowedSize: maxBytes);
        return await _archivos.GuardarAsync(s, file.Name, "evidencia-checklist", proyectoId);
    }

    public void EliminarEvidencia(string? url) => _ = _archivos.EliminarAsync(url);

    public byte[] GenerarCsvExcel(ChecklistAuditoria auditoria)
    {
        var sb = new StringBuilder();
        sb.AppendLine("sep=,");
        sb.AppendLine("Cláusula,Título Cláusula,Requisito,Descripción,Cumplimiento,Puntaje,Evidencia URL,Hallazgo,Oportunidad de Mejora,Responsable,Plazo,Seguimiento,Observaciones");

        foreach (var item in auditoria.Items.OrderBy(i => i.NumeroRequisito))
        {
            static string Esc(string? s) => $"\"{(s ?? "").Replace("\"", "\"\"")}\"";

            sb.AppendLine(string.Join(",",
                Esc(item.Clausula),
                Esc(item.TituloClausula),
                Esc(item.NumeroRequisito),
                Esc(item.DescripcionRequisito),
                Esc(LabelCumplimiento(item.Estado)),
                item.Puntaje.ToString("F1"),
                Esc(item.EvidenciaUrl),
                Esc(item.Hallazgo),
                Esc(item.OportunidadMejora),
                Esc(item.Responsable),
                item.Plazo.HasValue ? item.Plazo.Value.ToString("dd/MM/yyyy") : "",
                Esc(LabelSeguimiento(item.Seguimiento)),
                Esc(item.Observaciones)
            ));
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    private static string LabelCumplimiento(RenergeIA.Core.Enums.EstadoCumplimiento e) => e switch
    {
        RenergeIA.Core.Enums.EstadoCumplimiento.Cumple     => "Cumple",
        RenergeIA.Core.Enums.EstadoCumplimiento.NoCumple   => "No Cumple",
        RenergeIA.Core.Enums.EstadoCumplimiento.EnProceso  => "En Proceso",
        RenergeIA.Core.Enums.EstadoCumplimiento.Parcial    => "Parcial",
        RenergeIA.Core.Enums.EstadoCumplimiento.NoAplica   => "No Aplica",
        _                                                   => "Sin Evaluar"
    };

    private static string LabelSeguimiento(RenergeIA.Core.Enums.EstadoSeguimiento s) => s switch
    {
        RenergeIA.Core.Enums.EstadoSeguimiento.Ejecutado  => "Ejecutado",
        RenergeIA.Core.Enums.EstadoSeguimiento.EnProceso  => "En Proceso",
        _                                                   => "Pendiente"
    };
}
