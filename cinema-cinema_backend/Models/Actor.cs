using System.Collections.Generic;

namespace cinema_cinema_backend.Models
{
    public partial class Actor
    {
        public int ActorId { get; set; }

        public string? Name { get; set; }

        public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}

