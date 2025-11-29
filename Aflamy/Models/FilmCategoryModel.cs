using System.ComponentModel.DataAnnotations;

namespace Aflamy.Models
{
    public class FilmCategoryModel
    {
        public FilmCategoryModel()
        {
            RTbMoviesF = new HashSet<MoviesModel>();
        }

        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<MoviesModel>? RTbMoviesF { get; set; }
    }
}
