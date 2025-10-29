using Microsoft.AspNetCore.Mvc;
using ControleDeLivros.Data;
using ControleDeLivros.Models;

namespace ControleDeLivros.Controllers
{
    public class LivrosController : Controller
    {
        private readonly BibliotecaDbContext _context;

        public LivrosController(BibliotecaDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var livros = _context.Livros.ToList();
            return View(livros);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Livros livro)
        {
            if (ModelState.IsValid)
            {
                _context.Livros.Add(livro);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(livro);
        }

        public IActionResult Edit(int id)
        {
            var livro = _context.Livros.Find(id);
            if (livro == null) return NotFound();
            return View(livro);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Livros livro)
        {
            if (ModelState.IsValid)
            {
                _context.Livros.Update(livro);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(livro);
        }

        public IActionResult Delete(int id)
        {
            var livro = _context.Livros.Find(id);
            if (livro == null) return NotFound();
            return View(livro);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var livro = _context.Livros.Find(id);
            if (livro != null)
            {
                _context.Livros.Remove(livro);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
