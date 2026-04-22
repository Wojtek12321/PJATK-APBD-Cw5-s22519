using System.ComponentModel.DataAnnotations;

namespace Cw5.DTOs;

public class CreateRoomDto
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(10)]
    public string BuildingCode { get; set; } = string.Empty;
    
    [Range(0, int.MaxValue)]
    public int Floor { get; set; }
    
    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }
    
    public bool HasProjector { get; set; }
    
    public bool IsActive { get; set; } = true;
}