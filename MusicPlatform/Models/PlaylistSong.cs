using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MusicPlatform.Models;

[Table("playlist_songs")]
public class PlaylistSong
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("playlist_id")]
    public int PlaylistId { get; set; }

    [Column("song_id")]
    public int SongId { get; set; }

    public Playlist? Playlist { get; set; }
    public Song? Song { get; set; }
}