using Aflamy.Data;
using Aflamy.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aflamy.Controllers
{
    public class ActorsController : Controller
    {
        private readonly IRepo<ActorsModel> _act;
        private readonly CinemaContext _db;

        public ActorsController(IRepo<ActorsModel> act, CinemaContext db)
        {
            _act = act;
            _db = db;
        }
        public IActionResult Index()
        {
            var data = _act.GetAll(tracked: false);

            return View(data);
        }

        public IActionResult Details(int id)
        {
            var data = _act.GetOne(e => e.Id == id, tracked: false);
            if (data == null) { return NotFound(); }
            return View(data);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(ActorsModel c, IFormFile img)
        {
            if (!ModelState.IsValid) { return NotFound(); }

            if (c is null) { return View(c); }
            string filename = Guid.NewGuid().ToString() + Path.GetExtension(img.FileName);
            string filePath = Path.Combine("wwwroot\\Images\\Actors", filename);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                img.CopyTo(stream);
            }
            c.Img = filename;
            _act.Create(c);
            _db.SaveChanges();
            return RedirectToAction("Index");

        }

        [HttpGet]

        public IActionResult Edit(int id)
        {
            var data = _act.GetOne(e => e.Id == id);
            if (data == null) { return NotFound(); }
            return View(data);
        }

        [HttpPost]

        public IActionResult Edit(ActorsModel c, IFormFile? file)
        {
            if (!ModelState.IsValid) { return NotFound(); }

            if (c is null) { return View(c); }
            if (file is not null)
            {
                string filename = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                string filePath = Path.Combine("wwwroot\\Images\\Actors", filename);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }
                c.Img = filename;
            }
            _act.Update(c);
            _db.SaveChanges();
            return RedirectToAction("Index");

        }

        [HttpGet]

        public IActionResult Delete(int id)
        {
            var data = _act.GetOne(e => e.Id == id);
            if (data == null) { return NotFound(); }

            return PartialView("_DeletePartial", data);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var data = _act.GetOne(e => e.Id == id);
            if (data == null) { return NotFound(); }

            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Images\\Cinemas", data.Result.Img);
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
            _act.Delete(data);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }



    }
}

