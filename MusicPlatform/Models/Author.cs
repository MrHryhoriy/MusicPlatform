using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MusicPlatform.Models;

[Table("authors")]
public class Author
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    public string? Name { get; set; }

    [Column("genre")]
    public string? Genre { get; set; }

    public List<Album> Albums { get; set; } = new();
    public List<Song> Songs { get; set; } = new();
}