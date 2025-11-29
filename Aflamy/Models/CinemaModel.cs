using System.ComponentModel.DataAnnotations;

namespace Aflamy.Models
{
    public class CinemaModel
    {
        public CinemaModel()
        {
            RTbMoviesC= new HashSet<MoviesModel>();
        }

        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string Img { get; set; } = string.Empty;

        public ICollection<MoviesModel>? RTbMoviesC { get; set; }
    }
}
