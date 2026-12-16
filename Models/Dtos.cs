using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibraryApi.Models;

public class AuthorInputDto
{
    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("first_name")]
    public string? FirstName { get; set; }

    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("last_name")]
    public string? LastName { get; set; }
}

public class AuthorDto
{
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("first_name")] public string FirstName { get; set; } = "";
    [JsonPropertyName("last_name")] public string LastName { get; set; } = "";
}

public class BookInputDto
{
    [Required(AllowEmptyStrings = false)]
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [Range(0, int.MaxValue)]
    [JsonPropertyName("year")]
    public int Year { get; set; }

    [Required]
    [JsonPropertyName("authorId")]
    public int? AuthorId { get; set; }
}

public class BookDto
{
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("title")] public string Title { get; set; } = "";
    [JsonPropertyName("year")] public int Year { get; set; }
    [JsonPropertyName("author")] public AuthorDto Author { get; set; } = null!;
}