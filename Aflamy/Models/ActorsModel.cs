using System.ComponentModel.DataAnnotations;

namespace Aflamy.Models
{
    public class ActorsModel

    {
        public ActorsModel()
        {
            RTbBridgeA = new HashSet<ActorsMoviesModel>();
        }
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Img { get; set; }= string.Empty;

        public ICollection<ActorsMoviesModel> RTbBridgeA { set; get; }


    }
}
