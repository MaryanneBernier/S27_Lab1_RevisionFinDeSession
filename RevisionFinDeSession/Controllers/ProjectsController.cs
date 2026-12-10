using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RevisionFinDeSession.Data;
using RevisionFinDeSession.Models;
using RevisionFinDeSession.ViewModels;

namespace RevisionFinDeSession.Controllers
{
    public class ProjectsController : Controller
    {
        private readonly RevisionFinDeSessionContext _context;

        public ProjectsController(RevisionFinDeSessionContext context)
        {
            _context = context;
        }

        // VIEWMODEL ET LINQ
        // Un ViewModel permet de regrouper un modèle
        // et des informations supplémentaires.
        //
        // Select : transformer chaque élément.
        // Where : filtrer les éléments.
        // Count : compter les éléments.
        // Any : vérifier si au moins un élément existe.
        // FirstOrDefault : premier résultat ou valeur par défaut.
        // OrderBy : trier en ordre croissant.
        // OrderByDescending : trier en ordre décroissant.
        // Sum : calculer une somme.
        // ToListAsync : obtenir la liste des résultats.
        //
        // p représente un projet.
        // t représente une tâche du projet.
        //
        // == null : tâche non complétée.
        // != null : tâche complétée.
        //
        // new ProjectVM : créer un ViewModel pour chaque projet.

        // GET: Projets
        public async Task<IActionResult> Index()
        {
            // TODO: Utiliser le ViewModel ProjectVM pour afficher le nombre de tâches complétées et non complétées
            var projets = await _context.Projects
         .Select(p => new ProjectVM
         {
             Project = p,

             NbCompletedTasks = p.Tasks.Count(t => t.CompletionDate != null),

             NbUncompletedTasks = p.Tasks.Count(t => t.CompletionDate == null)
         })
         .ToListAsync();

            return View(projets);
        }

        // GET: Projets/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Projets/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name")] Project projet)
        {
            if (ModelState.IsValid)
            {
                _context.Add(projet);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(projet);
        }

        // GET: Projets/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projet = await _context.Projects.FindAsync(id);
            if (projet == null)
            {
                return NotFound();
            }
            return View(projet);
        }

        // POST: Projets/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] Project projet)
        {
            if (id != projet.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(projet);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProjetExists(projet.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(projet);
        }

        // GET: Projets/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projet = await _context.Projects
                .FirstOrDefaultAsync(m => m.Id == id);
            if (projet == null)
            {
                return NotFound();
            }

            return View(projet);
        }

        // POST: Projets/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var projet = await _context.Projects.FindAsync(id);
            if (projet != null)
            {
                _context.Projects.Remove(projet);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProjetExists(int id)
        {
            return _context.Projects.Any(e => e.Id == id);
        }
    }
}
