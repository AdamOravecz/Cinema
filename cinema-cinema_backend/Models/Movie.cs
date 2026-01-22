using cinema_cinema_backend.Models;
using System;
using System.Text.Json.Serialization;

namespace cinema_cinema_backend.Models
{
    public partial class Movie
    {
        public int MovieId { get; set; }

        public string? Title { get; set; }

        public DateTime? ReleaseDate { get; set; }

        public int ActorId { get; set; }

        public int FilmTypeId { get; set; }

        [JsonIgnore]
        public virtual Actor? Actor { get; set; }

        [JsonIgnore]
        public virtual FilmType? FilmType { get; set; }
    }
}

