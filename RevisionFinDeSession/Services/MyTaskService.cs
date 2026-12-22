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

        // Récupérer toutes les tâches avec leur projet.
        // Include = charger les données associées.
        // ToListAsync = retourner une liste.
        // Cette méthode sera appelée par le contrôleur.
        public async Task<List<MyTask>> GetAllAsync()
        {
            return await _context.MyTasks
                .Include(t => t.Project).ToListAsync();
        }
    }
}
