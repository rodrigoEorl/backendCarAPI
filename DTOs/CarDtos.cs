using System.ComponentModel.DataAnnotations;

namespace CarsApi.DTOs;

public class CarCreateDto
{
    [Required(ErrorMessage = "La marca es obligatoria.")]
    [MaxLength(100)]
    public string Marca { get; set; } = string.Empty;

    [Required(ErrorMessage = "El modelo es obligatorio.")]
    [MaxLength(100)]
    public string Modelo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El año es obligatorio.")]
    [Range(1886, 2100, ErrorMessage = "El año debe estar entre 1886 y 2100.")]
    public int Año { get; set; }

    [Required(ErrorMessage = "El tipo de auto es obligatorio.")]
    [MaxLength(50)]
    public string TipoAuto { get; set; } = string.Empty;

    [Required(ErrorMessage = "La cantidad de asientos es obligatoria.")]
    [Range(1, 20, ErrorMessage = "La cantidad de asientos debe estar entre 1 y 20.")]
    public int CantidadAsientos { get; set; }

    [Required(ErrorMessage = "El color es obligatorio.")]
    [MaxLength(50)]
    public string Color { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? Transmision { get; set; }

    [MaxLength(50)]
    public string? Combustible { get; set; }

    [Range(0, 9999999.99)]
    public decimal? Precio { get; set; }

    [MaxLength(50)]
    public string? Placa { get; set; }
}

public class CarUpdateDto : CarCreateDto { }

public class CarResponseDto
{
    public int Id { get; set; }
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public int Año { get; set; }
    public string TipoAuto { get; set; } = string.Empty;
    public int CantidadAsientos { get; set; }
    public string Color { get; set; } = string.Empty;
    public string? Transmision { get; set; }
    public string? Combustible { get; set; }
    public decimal? Precio { get; set; }
    public string? Placa { get; set; }
    public DateTime FechaRegistro { get; set; }
    public bool Activo { get; set; }
}

public class CarFilterDto
{
    public string? Marca { get; set; }
    public string? TipoAuto { get; set; }
    public int? AñoDesde { get; set; }
    public int? AñoHasta { get; set; }
    public string? Combustible { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class PagedResult<T>
{
    public IEnumerable<T> Data { get; set; } = [];
    public int TotalRecords { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalRecords / PageSize);
}
