using System.ComponentModel.DataAnnotations;

namespace AutomovilesApi.Models;

public class Automovil
{
    public int Id { get; set; }

    [Required]
    public string Marca { get; set; } = string.Empty;

    [Required]
    public string Modelo { get; set; } = string.Empty;

    [Required]
    public string Color { get; set; } = string.Empty;

    // Año en formato YYYY
    public int Fabricacion { get; set; }

    [Required]
    public string NumeroMotor { get; set; } = string.Empty;

    [Required]
    public string NumeroChasis { get; set; } = string.Empty;
}
