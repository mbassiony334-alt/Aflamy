using System.ComponentModel.DataAnnotations;

namespace Aflamy.Models
{
    public class ActorsMoviesModel
    {
        [Key]
        public int BridgeId { get; set; }
        public int ActorsId { get; set; }
        public ActorsModel? TbActors { get; set; }
        public Guid MoviesId { get; set; }
        public MoviesModel? TbMovies { get; set; }  
    }
}
