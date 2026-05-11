using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MusicPlatform.Models;

[Table("playlists")]
public class Playlist
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("title")]
    public string? Title { get; set; }

    [Column("user_id")]
    public int UserId { get; set; }

    public User? User { get; set; }
    public List<PlaylistSong> PlaylistSongs { get; set; } = new();
}