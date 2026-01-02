using System.ComponentModel.DataAnnotations;

namespace LibraryApi.DTOs;

public class CopyDto
{
    // Id removed

    [Required]
    public int BookId { get; set; }

    public bool IsAvailable { get; set; }
}
