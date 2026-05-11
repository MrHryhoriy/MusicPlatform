using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MusicPlatform.Models;

[Table("songs")]
public class Song
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("title")]
    public string? Title { get; set; }

    [Column("duration")]
    public int? Duration { get; set; }

    [Column("author_id")]
    public int AuthorId { get; set; }

    [Column("album_id")]
    public int AlbumId { get; set; }

    public Author? Author { get; set; }
    public Album? Album { get; set; }

    public List<PlaylistSong> PlaylistSongs { get; set; } = new();
}