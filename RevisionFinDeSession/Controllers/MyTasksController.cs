using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RevisionFinDeSession.Data;
using RevisionFinDeSession.Models;

namespace RevisionFinDeSession.Controllers
{
    public class MyTasksController : Controller
    {
        private readonly RevisionFinDeSessionContext _context;

        public MyTasksController(RevisionFinDeSessionContext context)
        {
            _context = context;
        }

        // GET: Taches
        public async Task<IActionResult> Index()
        {
            var myTasks = await _context.MyTasks.Include(t => t.Project).ToListAsync();
            return View(myTasks);
        }

        // GET: Taches/Create
        public IActionResult Create()
        {
            ViewBag.SelectListProjets = new SelectList(_context.Projects, "Id", "Name");

            return View();
        }

        // POST: Taches/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MyTask tache)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tache);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tache);
        }

        private bool TacheExists(int id)
        {
            return _context.MyTasks.Any(e => e.Id == id);
        }

        // TODO: Ajouter une méthode Complete pour marquer une tâche comme complétée et retourner un JsonResult

        public IActionResult Complete(int id)
        {
            var task = _context.MyTasks.Find(id);

            if (task == null)
            {
                return NotFound();
            }

            task.CompletionDate = DateTime.Now;

            _context.SaveChanges();

            return Json(task.CompletionDate);
        }

        // TODO: Ajouter une méthode Delete pour supprimer une tâche

        public IActionResult Delete(int id)
        {
            var task = _context.MyTasks.Find(id);

            if (task == null)
            {
                return NotFound();
            }

            _context.MyTasks.Remove(task);

            _context.SaveChanges();

            return Ok();


        }
    }

}
