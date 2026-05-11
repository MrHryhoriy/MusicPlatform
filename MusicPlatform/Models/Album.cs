using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MusicPlatform.Models;

[Table("albums")]
public class Album
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("title")]
    public string? Title { get; set; }

    [Column("release_year")]
    public int? ReleaseYear { get; set; }

    [Column("author_id")]
    public int AuthorId { get; set; }

    public Author? Author { get; set; }
    public List<Song> Songs { get; set; } = new();
}