using Microsoft.EntityFrameworkCore;
using RevisionFinDeSession.Data;
using RevisionFinDeSession.Models;

namespace RevisionFinDeSession.Services
{
    // SERVICES :
    // Si on demande de déplacer la logique du contrôleur
    // dans un service :
    // 1. Créer une classe dans le dossier Services.
    // 2. Injecter le DbContext dans son constructeur.
    // 3. Déplacer les requêtes Entity Framework ici.
    // 4. Enregistrer le service dans Program.cs.
    // 5. Injecter le service dans le contrôleur.
    public class MyTaskService
    {
        private readonly RevisionFinDeSessionContext _context;

        public MyTaskService(RevisionFinDeSessionContext context)
        {
            _context = context;
        }

        // ===== RAPPEL ENTITY FRAMEWORK / LINQ =====
        //
        // Tout récupérer :
        // _context.MyTasks.ToListAsync()
        //
        // Récupérer une relation :
        // .Include(t => t.Project)
        //
        // Filtrer les tâches complétées :
        // .Where(t => t.CompletionDate != null)
        //
        // Filtrer par nom :
        // .Where(t => t.Name.Contains(nom))
        //
        // Trier par nom :
        // .OrderBy(t => t.Name)
        //
        // Trier en ordre décroissant :
        // .OrderByDescending(t => t.Name)
        //
        // Compter les tâches complétées :
        // .Count(t => t.CompletionDate != null)
        //
        // Trouver un élément par ID :
        // _context.MyTasks.Find(id)

        //Select() : sélectionner ou transformer les données.
        // Exemple : _context.MyTasks.Select(t => t.Name)

        // EXEMPLE DE REQUÊTE COMPLÈTE :
        // return await _context.MyTasks
        //     .Include(t => t.Project)
        //     .Where(t => t.CompletionDate != null)
        //     .OrderBy(t => t.Name)
        //     .ToListAsync();
        public async Task<List<MyTask>> GetAllAsync()
        {
            return await _context.MyTasks
                .Include(t => t.Project).ToListAsync();
        }
    }
}
