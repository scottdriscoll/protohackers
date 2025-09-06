using System.ComponentModel.DataAnnotations;

namespace Dto;

public class Problem2RequestDto
{
    [Required]
    public char Letter { get; set; }
    [Required]
    public Int32 Number1 { get; set; }
    [Required]
    public Int32 Number2 { get; set; }
}