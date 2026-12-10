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


        // Include : récupère aussi les données du modèle associé.
        // Sans Include, la propriété de navigation peut être null.
        // ToListAsync : transforme le résultat en liste.
        // View(myTasks) : envoie la liste à la vue.
        public async Task<IActionResult> Index()
        {
            var myTasks = await _context.MyTasks.Include(t => t.Project).ToListAsync();
            return View(myTasks);
        }

        // GET: Taches/Create

        // SELECTLIST : créer une liste déroulante.
        // 1er paramètre : table de la BD.
        // 2e paramètre : propriété utilisée comme valeur (Id).
        // 3e paramètre : propriété affichée (Name).
        // ViewBag permet de transmettre la liste à la vue.
        // Recréer aussi la SelectList dans le POST
        // si le formulaire est invalide.


        public IActionResult Create()
        {
            ViewBag.SelectListProjets = new SelectList(_context.Projects, "Id", "Name");

            return View();
        }

        // POST: Taches/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.


        // ModelState.IsValid : vérifie les validations du modèle.
        // Add : ajoute un élément à la BD.
        // SaveChangesAsync : enregistre les changements.
        // RedirectToAction : redirige vers une autre action.
        // View(tache) : retourne au formulaire avec les données.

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



        // AJAX : reçoit le id envoyé par JavaScript.
        // Find(id) : cherche par clé primaire.
        // NotFound() : retourne une erreur 404.
        // Modifier la propriété de l'objet trouvé.
        // SaveChanges() : enregistrer la modification.
        // Json(...) : retourner une donnée au JavaScript.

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


        // Find(id) : trouver l'objet à supprimer.
        // Remove(objet) : supprimer l'objet.
        // SaveChanges() : enregistrer la suppression.
        // Ok() : retourner un succès sans données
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
