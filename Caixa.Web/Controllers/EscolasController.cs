using Caixa.Web.Data;
using CAIXAVERSO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Caixa.Web.Controllers
{
    public class EscolasController : Controller
    {
        private readonly CaixaDbContext dbContext;
        public EscolasController(CaixaDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public IActionResult Index()
        {
            var escolas = dbContext.Escolas.Include(e => e.Turmas).ToList();
            return View(escolas);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Escola escola)
        {
            if (!ModelState.IsValid)
                return View(escola);
            dbContext.Escolas.Add(escola);
            dbContext.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var escola = dbContext.Escolas.Include(e => e.Turmas).FirstOrDefault(e => e.Id == id);
            if (escola == null) return NotFound();
            return View(escola);
        }

        [HttpPost]
        public IActionResult Edit(Escola escola)
        {
            if (!ModelState.IsValid)
                return View(escola);
            dbContext.Escolas.Update(escola);
            dbContext.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var escola = dbContext.Escolas.Include(e => e.Turmas).FirstOrDefault(e => e.Id == id);
            if (escola == null) return NotFound();
            return View(escola);
        }

        [HttpPost]
        public IActionResult DeleteConfirm(Guid? id)
        {
            if (id == null) return NotFound();
            var escola = dbContext.Escolas.Find(id);
            if (escola == null) return NotFound();
            dbContext.Escolas.Remove(escola);
            dbContext.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
