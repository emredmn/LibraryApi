using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibraryApi.Models;

public class Book
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "Year cannot be negative.")]
    public int Year { get; set; }

    [JsonIgnore]
    public int AuthorId { get; set; }

    public Author? Author { get; set; }

    [JsonIgnore]
    public List<Copy> Copies { get; set; } = new();
}
