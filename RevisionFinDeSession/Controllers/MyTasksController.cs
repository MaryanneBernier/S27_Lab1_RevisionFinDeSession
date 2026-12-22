using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RevisionFinDeSession.Data;
using RevisionFinDeSession.Models;
using RevisionFinDeSession.Services;

namespace RevisionFinDeSession.Controllers
{
    // DI : recevoir le service dans le constructeur.
    // 1. Déclarer une variable private readonly.
    // 2. Ajouter le service en paramètre du constructeur.
    // 3. Assigner le paramètre à la variable.
    // 4. Utiliser _service dans les actions.
    public class MyTasksController : Controller
    {
        private readonly RevisionFinDeSessionContext _context;

        private readonly MyTaskService _service;

        // UPLOAD : permet de trouver le dossier wwwroot.
        private readonly IWebHostEnvironment _environment;

        public MyTasksController(RevisionFinDeSessionContext context, MyTaskService service, IWebHostEnvironment environment)
        {
            _context = context;
            _service = service;

            // UPLOAD : injection de l'environnement.
            _environment = environment;
        }

        // GET: Taches


        // Utilise le service pour récupérer les tâches.
        // La requête EF se trouve dans MyTaskService.cs.
        // Le service est injecté grâce à la DI.

        public async Task<IActionResult> Index()
        {
            var myTasks = await _service.GetAllAsync();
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


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MyTask tache)
        {
            if (ModelState.IsValid)
            {
                // ===== UPLOAD D'IMAGES =====

                // 1. Récupérer les fichiers envoyés par le formulaire.
                var files = HttpContext.Request.Form.Files;

                // 2. Vérifier si une image a été sélectionnée.
                if (files.Count > 0)
                {
                    var file = files[0];

                    // 3. Générer un nom unique avec son extension.
                    string extension = Path.GetExtension(file.FileName);
                    string fileName = Guid.NewGuid().ToString() + extension;

                    // 4. Trouver le dossier wwwroot/images.
                    string folder = Path.Combine(
                        _environment.WebRootPath, "images");

                    Directory.CreateDirectory(folder);

                    // 5. Construire le chemin complet.
                    string path = Path.Combine(folder, fileName);

                    // 6. Enregistrer le fichier sur le serveur.
                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    // 7. Conserver le nom de l'image dans le modèle.
                    tache.ImageName = fileName;
                }

                // ===== FIN UPLOAD =====

                // Ajouter la tâche à la BD.
                _context.Add(tache);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            // Recréer la liste déroulante si le formulaire est invalide.
            ViewBag.SelectListProjets =
                new SelectList(_context.Projects, "Id", "Name");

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


        // AJAX + PARTIALVIEW
        // 1. Recevoir le id envoyé par JavaScript.
        // 2. Trouver la tâche dans la BD.
        // 3. Retourner une vue partielle avec la tâche.
        //
        // PartialView : retourne seulement un morceau de HTML,
        // contrairement à View() qui retourne une page complète.

        [HttpGet]
        public IActionResult Details(int id)
        {
            var task = _context.MyTasks.Find(id);

            if (task == null)
            {
                return NotFound();
            }

            return PartialView("_Details", task);
        }

    }
}