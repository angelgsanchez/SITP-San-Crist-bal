using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Domain.Entities;

public sealed class Usuario : BaseEntity
{
    public string CodigoUsuario { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string Rol { get; set; } = "Passenger"; // Admin, Dispatcher, Conductor, Passenger
    public string? CodigoLicencia { get; set; }
    public Guid? RutaAsignadaId { get; set; }
    public bool Activo { get; set; } = true;
}
