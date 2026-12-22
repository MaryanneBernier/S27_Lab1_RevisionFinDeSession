using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RevisionFinDeSession.Models
{
    // ===== ANNOTATIONS ET VALIDATIONS =====
    //
    // [Required] : champ obligatoire.
    //
    // [StringLength(64, MinimumLength = 4)]
    // Texte entre 4 et 64 caractères.
    //
    // [Range(1, 100)] : nombre entre 1 et 100.
    //
    // [DisplayName("Name")] : nom affiché dans la vue.
    //
    // [ValidateNever] : ignorer la validation
    // d'une propriété de navigation.
    //
    // [NotMapped] : propriété non enregistrée dans la BD.
    //
    // ErrorMessage = "NameRequired"
    // Clé du message d'erreur pour la traduction.
    //
    // DANS LE CONTROLLER POST :
    // if (ModelState.IsValid)
    // Vérifier les validations avant d'enregistrer.
    //
    // DANS LA VIEW :
    // asp-validation-for : afficher l'erreur du champ.
    // asp-validation-summary : afficher un résumé des erreurs.
    public class MyTask
    {
        // UPLOAD D'IMAGES
        // ImageName : nom du fichier enregistré dans la BD.
        // L'image elle-même est sauvegardée dans wwwroot/images.
        //
        // Après l'ajout d'une propriété au modèle :
        // 1. Outils > Gestionnaire de packages NuGet
        // 2. Console du Gestionnaire de packages
        // 3. Add-Migration NomMigration
        // 4. Update-Database
        //
        // ERREUR "Invalid column name" :
        // La colonne n'existe pas dans la BD.
        // Vérifier si la migration a été appliquée.
        public string? ImageName { get; set; }


        public int Id { get; set; }


        // Required : champ obligatoire.
        // DisplayName : nom affiché dans la vue.
        // StringLength : longueur maximale en premier,
        // puis longueur minimale avec MinimumLength.
        // ErrorMessage : clé dans le fichier de traduction du modèle.

        [Required(ErrorMessage = "NameRequired")]
        [DisplayName("Name")]
        [StringLength(64, MinimumLength = 4, ErrorMessage = "NameLength")]
        public string Name { get; set; }

        [Required(ErrorMessage = "CommentsRequired")]
        [DisplayName("Comments")]
        [StringLength(1024, MinimumLength = 10, ErrorMessage = "CommentsLength")]
        public string Comments { get; set; }

        // DateTime? : la date peut être null.
        // null = tâche non complétée.
        // DateTime.Now = date et heure actuelles

        [DisplayName("CompletionDate")]
        public DateTime? CompletionDate { get; set; }

        // ===== RELATION 1 À PLUSIEURS =====
        //
        // Un projet possède plusieurs tâches.
        // Une tâche appartient à un seul projet.
        //
        // Dans MyTask (côté plusieurs) :
        // - Clé étrangère : public int projectId
        // - Navigation : public Project Project
        //
        // Dans Project (côté un) :
        // - Navigation : public List<MyTask> Tasks
        //
        // [ForeignKey("Project")] : indique la relation.
        // [ValidateNever] : ne pas valider la navigation.
        //
        // Pour récupérer le projet associé :
        // .Include(t => t.Project)
        //
        // Pour afficher son nom dans la vue :
        // @item.Project.Name
        //
        // Après modification : migration + Update-Database.

        [DisplayName("Project")]
        [ForeignKey("Project")]
        public int projectId { get; set; }


        // Propriété de navigation vers le projet.
        // ValidateNever : ne pas valider cette propriété
        // lors de la validation du formulaire.

        [DisplayName("Project")]
        [ValidateNever]
        public Project Project { get; set; }
    }
}
