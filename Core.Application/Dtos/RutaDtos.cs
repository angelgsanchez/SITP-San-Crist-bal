using Core.Domain.Enums;

namespace Core.Application.Dtos;

/// <summary>Vista pública de una línea de transporte.</summary>
public sealed record RutaDto(
    Guid Id,
    string CodigoRuta,
    string NombreComercial,
    string TipoServicio,
    decimal TarifaBase,
    int FrecuenciaMinutos,
    bool Activa,
    bool TieneIncidente,
    string? TipoAlertaActiva,
    int MinutosRetraso,
    Guid? RutaAlternativaId);

/// <summary>Alta de línea. Validado por CrearRutaValidator (FluentValidation).</summary>
/// <param name="CodigoRuta">Código único de la línea, solo mayúsculas/números/guiones (ej. T01-PARAMILLO).</param>
/// <param name="NombreComercial">Nombre público de la línea (máx. 150 caracteres).</param>
/// <param name="TipoServicio">Troncal, Alimentadora, Complementaria o Suburbana.</param>
/// <param name="TarifaBase">Tarifa en bolívares; debe ser mayor que 0.</param>
/// <param name="FrecuenciaMinutos">Minutos entre despachos (1 a 180).</param>
public sealed record CrearRutaRequest(
    string CodigoRuta,
    string NombreComercial,
    TipoServicio TipoServicio,
    decimal TarifaBase,
    int FrecuenciaMinutos);

/// <summary>Modificación de línea existente. Solo Admin / Dispatcher.</summary>
public sealed record ActualizarRutaRequest(
    string NombreComercial,
    decimal TarifaBase,
    int FrecuenciaMinutos,
    bool Activa);
