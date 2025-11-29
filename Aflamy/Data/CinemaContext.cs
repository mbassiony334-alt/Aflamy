using Aflamy.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.General;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Aflamy.Areas.admin.Models;

namespace Aflamy.Data
{
   

    public class CinemaContext : IdentityDbContext<AppUseModel>
    {
        public CinemaContext(DbContextOptions<CinemaContext> options) : base(options)
        {
        }
        public DbSet<MoviesModel> TbMovies { get; set; }
         public DbSet<CinemaModel> TbCinema { get; set; }

        public DbSet<FilmCategoryModel> TbFilmCategory { get; set; }

        public DbSet<ActorsModel> TbActors{ get; set; }

        public DbSet<ActorsMoviesModel> TbActorsMovies { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MoviesModel>(
                entity => {
                    //frogien key CinemaId
                    entity.HasOne(k => k.Tbcinema).
                    WithMany(e => e.RTbMoviesC)
                    .HasForeignKey(k => k.CinemaId);

                    //frogien key FilmCategory
                    entity.HasOne(k => k.TbFilmCategory).
                    WithMany(e => e.RTbMoviesF)
                    .HasForeignKey(k => k.FilmCategoryId);


                });

            modelBuilder.Entity<ActorsMoviesModel>(entity => { 


            entity.HasOne(k => k.TbMovies)
            .WithMany(k => k.RTbBridgeM)
            .HasForeignKey(k => k.MoviesId);


           entity.HasOne(k => k.TbActors)
            .WithMany(k => k.RTbBridgeA)
            .HasForeignKey(k => k.ActorsId);
            }); 









        }

    }
}
