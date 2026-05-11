using Microsoft.EntityFrameworkCore;
using MusicPlatform.Models;

namespace MusicPlatform.Data;

public class MusicPlatformDbContext : DbContext
{
    public MusicPlatformDbContext(DbContextOptions<MusicPlatformDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Album> Albums => Set<Album>();
    public DbSet<Song> Songs => Set<Song>();
    public DbSet<Playlist> Playlists => Set<Playlist>();
    public DbSet<PlaylistSong> PlaylistSongs => Set<PlaylistSong>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().ToTable("users");
        modelBuilder.Entity<Author>().ToTable("authors");
        modelBuilder.Entity<Album>().ToTable("albums");
        modelBuilder.Entity<Song>().ToTable("songs");
        modelBuilder.Entity<Playlist>().ToTable("playlists");
        modelBuilder.Entity<PlaylistSong>().ToTable("playlist_songs");

        modelBuilder.Entity<Album>()
            .HasOne(a => a.Author)
            .WithMany(x => x.Albums)
            .HasForeignKey(a => a.AuthorId);

        modelBuilder.Entity<Song>()
            .HasOne(s => s.Author)
            .WithMany(a => a.Songs)
            .HasForeignKey(s => s.AuthorId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Song>()
            .HasOne(s => s.Album)
            .WithMany(a => a.Songs)
            .HasForeignKey(s => s.AlbumId);

        modelBuilder.Entity<Playlist>()
            .HasOne(p => p.User)
            .WithMany(u => u.Playlists)
            .HasForeignKey(p => p.UserId);

        modelBuilder.Entity<PlaylistSong>()
            .HasOne(ps => ps.Playlist)
            .WithMany(p => p.PlaylistSongs)
            .HasForeignKey(ps => ps.PlaylistId);

        modelBuilder.Entity<PlaylistSong>()
            .HasOne(ps => ps.Song)
            .WithMany(s => s.PlaylistSongs)
            .HasForeignKey(ps => ps.SongId);
    }
}