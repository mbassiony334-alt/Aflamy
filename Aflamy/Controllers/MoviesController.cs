using Aflamy.Data;
using Aflamy.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aflamy.Controllers
{
    public class MoviesController : Controller
    {
        private readonly IRepo<MoviesModel> _mv;
        private readonly CinemaContext _db;

        public MoviesController(IRepo<MoviesModel> mv, CinemaContext db)
        {
            _mv = mv;
            _db = db;
        }

        public IActionResult Index()
        {
            var data = _mv.GetAll(tracked: false);
            return View(data);
        }

        [HttpGet]
        public IActionResult Details(Guid id)
        {
            var data = _mv.GetOne(e => e.Id == id, tracked: false);
            if (data == null) return NotFound();
            return View(data);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(MoviesModel c, IFormFile mainImg, IFormFile? subImg)
        {
            if (!ModelState.IsValid) return View(c);

            if (mainImg != null)
            {
                string mainFilename = Guid.NewGuid() + Path.GetExtension(mainImg.FileName);
                string mainPath = Path.Combine("wwwroot\\Images\\Movies", mainFilename);
                using var stream = new FileStream(mainPath, FileMode.Create);
                mainImg.CopyTo(stream);
                c.Main_IMg = mainFilename;
            }

            if (subImg != null)
            {
                string subFilename = Guid.NewGuid() + Path.GetExtension(subImg.FileName);
                string subPath = Path.Combine("wwwroot\\Images\\Movies", subFilename);
                using var stream = new FileStream(subPath, FileMode.Create);
                subImg.CopyTo(stream);
                c.Sub_IMg = subFilename;
            }

            _mv.Create(c);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            var data = _mv.GetOne(e => e.Id == id);
            if (data == null) return NotFound();
            return View(data);
        }

        [HttpPost]
        public IActionResult Edit(MoviesModel c, IFormFile? mainImg, IFormFile? subImg)
        {
            if (!ModelState.IsValid) return View(c);

            if (mainImg != null)
            {
                string mainFilename = Guid.NewGuid() + Path.GetExtension(mainImg.FileName);
                string mainPath = Path.Combine("wwwroot\\Images\\Movies", mainFilename);
                using var stream = new FileStream(mainPath, FileMode.Create);
                mainImg.CopyTo(stream);
                c.Main_IMg = mainFilename;
            }

            if (subImg != null)
            {
                string subFilename = Guid.NewGuid() + Path.GetExtension(subImg.FileName);
                string subPath = Path.Combine("wwwroot\\Images\\Movies", subFilename);
                using var stream = new FileStream(subPath, FileMode.Create);
                subImg.CopyTo(stream);
                c.Sub_IMg = subFilename;
            }

            _mv.Update(c);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(Guid id)
        {
            var data = _mv.GetOne(e => e.Id == id);
            if (data == null) return NotFound();
            return PartialView("_DeletePartial", data);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(Guid id)
        {
            var data = _mv.GetOne(e => e.Id == id);
            if (data == null) return NotFound();

            string mainPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Images\\Movies", data.Main_IMg);
            if (System.IO.File.Exists(mainPath)) System.IO.File.Delete(mainPath);

            if (!string.IsNullOrEmpty(data.Sub_IMg))
            {
                string subPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Images\\Movies", data.Sub_IMg);
                if (System.IO.File.Exists(subPath)) System.IO.File.Delete(subPath);
            }

            _mv.Delete(data);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
