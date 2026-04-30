using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarsApi.Models;

[Table("Autos")]
public class Car
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Marca { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Modelo { get; set; } = string.Empty;

    [Required]
    [Range(1886, 2100)]
    public int Año { get; set; }

    [Required]
    [MaxLength(50)]
    public string TipoAuto { get; set; } = string.Empty;

    [Required]
    [Range(1, 20)]
    public int CantidadAsientos { get; set; }

    [Required]
    [MaxLength(50)]
    public string Color { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? Transmision { get; set; }

    [MaxLength(50)]
    public string? Combustible { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal? Precio { get; set; }

    [MaxLength(50)]
    public string? Placa { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

    public bool Activo { get; set; } = true;
}
