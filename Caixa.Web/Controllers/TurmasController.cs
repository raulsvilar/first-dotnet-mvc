using Caixa.Web.Data;
using CAIXAVERSO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Caixa.Web.Controllers
{
    public class TurmasController : Controller
    {

        private readonly CaixaDbContext dbContext;

        public TurmasController(CaixaDbContext dbContext) {
            this.dbContext = dbContext;
        }
        public IActionResult Index()
        {
            return View(dbContext.Turmas);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Turma turma)
        {
            if (!ModelState.IsValid)
            {
                return View(turma);
            }
            var isNameExists = dbContext.Turmas.Any(t => t.Nome == turma.Nome);
            if (isNameExists)
            {
                ModelState.AddModelError(nameof(Turma.Nome), "Já existe uma turma com esse nome.");
                return View(turma);
            }
            dbContext.Turmas.Add(turma);
            dbContext.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var turma = dbContext.Turmas.Find(id);
            if (turma == null)
            {
                return NotFound();
            }
            return View(turma);
        }

        [HttpPost]
        public IActionResult Edit(Turma turma)
        {
            dbContext.Turmas.Update(turma);
            dbContext.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var turma = dbContext.Turmas.Find(id);
            if (turma == null)
            {
                return NotFound();
            }
            return View(turma);
        }
        [HttpPost]
        public IActionResult DeleteConfirm(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var turma = dbContext.Turmas.Find(id);
            if (turma == null)
            {
                return NotFound();
            }
            dbContext.Turmas.Remove(turma);
            dbContext.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
