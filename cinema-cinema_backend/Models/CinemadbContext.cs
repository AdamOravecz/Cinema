using Microsoft.EntityFrameworkCore;

namespace cinema_cinema_backend.Models
{
    public partial class cinemadbContext : DbContext
    {

        public cinemadbContext(DbContextOptions<cinemadbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Actor> Actors { get; set; } = null!;
        public virtual DbSet<Movie> Movies { get; set; } = null!;
        public virtual DbSet<FilmType> FilmTypes { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Actor>(entity =>
            {
                entity.ToTable("actors");

                entity.HasKey(e => e.ActorId);

                entity.Property(e => e.ActorId)
                    .HasColumnName("actor_id");

                entity.Property(e => e.Name)
                    .HasMaxLength(100)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<FilmType>(entity =>
            {
                entity.ToTable("film_type");

                entity.HasKey(e => e.FilmTypeId);

                entity.Property(e => e.FilmTypeId)
                    .HasColumnName("film_type_id");

                entity.Property(e => e.TypeName)
                    .HasMaxLength(100)
                    .HasColumnName("type_name");
            });

            modelBuilder.Entity<Movie>(entity =>
            {
                entity.ToTable("movies");

                entity.HasKey(e => e.MovieId);

                entity.Property(e => e.MovieId)
                    .HasColumnName("movie_id");

                entity.Property(e => e.Title)
                    .HasMaxLength(200)
                    .HasColumnName("title");

                entity.Property(e => e.ReleaseDate)
                    .HasColumnName("release_date");

                entity.Property(e => e.ActorId)
                    .HasColumnName("actor_id");

                entity.Property(e => e.FilmTypeId)
                    .HasColumnName("film_type_id");

                entity.HasOne(d => d.Actor)
                    .WithMany(p => p.Movies)
                    .HasForeignKey(d => d.ActorId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.FilmType)
                    .WithMany(p => p.Movies)
                    .HasForeignKey(d => d.FilmTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });
        }
    }
}
