using System.ComponentModel.DataAnnotations;
 namespace Gesfincas.Models.Dto;
 
    
 
public class IncidenciaDtoIn {
    [Required]
    public string Titulo { get; set; } = string.Empty;
    [Required]
    public string Descripcion { get; set; } = string.Empty;
}