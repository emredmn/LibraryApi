using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Models;

public class Copy
{
    public int Id { get; set; }

    public int BookId { get; set; }

    [System.Text.Json.Serialization.JsonIgnore]
    public Book? Book { get; set; }

    public bool IsAvailable { get; set; } = true;
}
