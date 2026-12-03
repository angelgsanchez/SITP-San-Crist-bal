using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Domain.Entities;

public sealed class RutaTransporte : BaseEntity
{
    public string CodigoRuta { get; set; } = string.Empty;
    public string NombreComercial { get; set; } = string.Empty;
    public string TipoServicio { get; set; } = "Troncal"; // Troncal, Alimentadora, Complementaria, Suburbana
    public decimal TarifaBase { get; set; }
    public int FrecuenciaMinutos { get; set; }
    public bool Activa { get; set; } = true;

    // Estado de incidente / accidente y ruta alternativa integrada
    public bool TieneIncidente { get; set; }
    public string TipoIncidente { get; set; } = "Ninguno"; // Ninguno, Accidente, Obstruccion, Trafico
    public int MinutosRetraso { get; set; }
    public Guid? RutaAlternativaId { get; set; }
    public Guid? ReportadoPorUsuarioId { get; set; }
}
