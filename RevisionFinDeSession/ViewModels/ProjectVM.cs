using RevisionFinDeSession.Models;
using System.ComponentModel;

namespace RevisionFinDeSession.ViewModels
{
    // ===== VIEWMODEL =====
    //
    // Utilisé pour afficher des informations supplémentaires
    // qui ne sont pas directement dans le modèle.
    //
    // ÉTAPES :
    // 1. ViewModels : créer une classe avec les propriétés.
    // 2. Controller : construire les objets avec Select().
    // 3. Controller : return View(liste).
    // 4. View : modifier @model pour recevoir le ViewModel.
    // 5. View : afficher les nouvelles propriétés.
    //
    // EXEMPLE DANS ProjectsController :
    //
    // _context.Projects.Select(p => new ProjectVM
    // {
    //     Project = p,
    //     NbCompletedTasks = p.Tasks.Count(
    //         t => t.CompletionDate != null),
    //     NbUncompletedTasks = p.Tasks.Count(
    //         t => t.CompletionDate == null)
    // }).ToListAsync();
    //
    // DANS LA VUE INDEX DE PROJECTS :
    // @model IEnumerable<RevisionFinDeSession.ViewModels.ProjectVM>
    //
    // @item.Project.Name
    // @item.NbCompletedTasks
    // @item.NbUncompletedTasks
    //
    // Pas besoin de migration pour un ViewModel
    // qui sert uniquement à l'affichage.
    public class ProjectVM
    {
        public Project Project { get; set; }

        [DisplayName("NbCompletedTasks")]
        public int NbCompletedTasks { get; set; }
        [DisplayName("NbUncompletedTasks")]
        public int NbUncompletedTasks { get; set; }
    }
}
