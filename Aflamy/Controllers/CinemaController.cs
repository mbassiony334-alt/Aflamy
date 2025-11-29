using Aflamy.Data;
using Aflamy.Models;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace Aflamy.Controllers
{
    public class CinemaController : Controller
    {
        private readonly IRepo<CinemaModel> _cema;
        private readonly CinemaContext _db;
        public CinemaController(IRepo<CinemaModel> cema, CinemaContext db)
        {
            _cema = cema;

            _db = db;
        }

        public IActionResult Index()
        {
            var data = _cema.GetAll(tracked: false);

            return View(data);
        }

        public IActionResult Details(int id)
        {
            var data= _cema.GetOne(e => e.Id == id, tracked: false);
            if (data == null) { return NotFound(); }
            return View(data);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(CinemaModel c,IFormFile img)
        {
            if (!ModelState.IsValid) { return NotFound(); }

            if (c is null) { return View(c); }
            string  filename= Guid.NewGuid().ToString() + Path.GetExtension(img.FileName);
            string filePath=Path.Combine( "wwwroot\\Images\\Cinemas", filename);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                img.CopyTo(stream);
            }
            c.Img = filename;
            _cema.Create(c);
            _db.SaveChanges();
            return RedirectToAction("Index");

        }

        [HttpGet]

        public IActionResult Edit(int id)
        {
            var data = _cema.GetOne(e => e.Id == id);
            if (data == null) { return NotFound(); }
            return View(data);
        }

        [HttpPost]

        public IActionResult Edit(CinemaModel c,IFormFile ? file )
        {
            if (!ModelState.IsValid) { return NotFound(); }

            if(c is null) { return View(c); }
            if(file is not null)
            {
                string filename = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                string filePath = Path.Combine("wwwroot\\Images\\Cinemas", filename);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }
                c.Img = filename;
            }
            _cema.Update(c);
            _db.SaveChanges();
            return RedirectToAction("Index");

        }

        [HttpGet]

        public IActionResult Delete(int id)
        {
            var data = _cema.GetOne(e => e.Id == id);
            if (data == null) { return NotFound(); }

            return PartialView("_DeletePartial", data);
        }

        [HttpPost]

        public IActionResult DeleteConfirmed(int id )
        {
            var data = _cema.GetOne(e => e.Id == id);
            if (data == null) { return NotFound(); }

            string filePath = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot\\Images\\Cinemas", data.Result.Img);
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
            _cema.Delete(data);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }


    }
}
