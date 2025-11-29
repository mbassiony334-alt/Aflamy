using System.ComponentModel.DataAnnotations;

namespace Aflamy.Models
{
    public class MoviesModel
    {
        public MoviesModel()
        {
            TbFilmCategory = new FilmCategoryModel();
            RTbBridgeM = new HashSet<ActorsMoviesModel>();
        }
        [Key]
        public Guid Id { get; set; } = new Guid();

        [Required(ErrorMessage = "You must add the name")]
        public string Name { get; set; } = string.Empty;
        public string Descriotion { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool Status { get; set; }    
        public DateTime TDate { get; set; }
        public string Main_IMg { get; set; } = string.Empty;
        public string Sub_IMg { get; set; } = string.Empty;
        
        public int FilmCategoryId { get; set; }

        public FilmCategoryModel? TbFilmCategory { get; set; }
        public int CinemaId { get; set; }

        public CinemaModel?Tbcinema  { get; set; }

        public ICollection<ActorsMoviesModel> RTbBridgeM { set; get; }

        


    }
}
