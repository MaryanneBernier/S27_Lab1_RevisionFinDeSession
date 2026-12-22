using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RevisionFinDeSession.Models
{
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

        // RELATION 1 À PLUSIEURS
        // Clé étrangère du côté qui appartient à un seul élément.
        // ForeignKey indique le nom de la propriété de navigation.
        // projectId contient le Id du projet.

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
