using System.ComponentModel.DataAnnotations;

namespace Dto;

public class Problem1RequestDto
{
    [Required]
    public string Method { get; set; } = string.Empty;
    [Required]
    public double ?Number { get; set; }
}