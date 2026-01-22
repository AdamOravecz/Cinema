using System.Collections.Generic;

namespace cinema_cinema_backend.Models
{
    public partial class FilmType
    {
        public int FilmTypeId { get; set; }

        public string? TypeName { get; set; }

        public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}
