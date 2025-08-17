using Caixa.Web.Data;
using CAIXAVERSO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Caixa.Web.Controllers
{
    public class AlunosController : Controller
    {
        private readonly CaixaDbContext dbContext;   
        public AlunosController(CaixaDbContext context)
        {
            dbContext = context;
        }
        // GET: AlunosController
        public ActionResult Index()
        {
            return View(dbContext.Alunos);
        }


        // GET: AlunosController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AlunosController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Aluno aluno)
        {
            if (!ModelState.IsValid)
            {
                return View(aluno);
            }
                ViewBag.Turmas = GetTurmas();
                return View();
            
        }

        // GET: AlunosController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AlunosController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AlunosController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AlunosController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        private IEnumerable<SelectListItem> GetTurmas()
        {
            var turmas =  dbContext.Turmas
                .Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text = t.Nome
                })
                .ToList();
             turmas.Insert(0, new SelectListItem { Value = "", Text = "Selecione uma turma" } );
            return turmas;
        }
    }
}
