using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;

namespace RevisionFinDeSession.Models
{
    public class Project
    {
        public int Id { get; set; }

        [DisplayName("Name")]
        public string Name { get; set; }


        // RELATION 1 À PLUSIEURS
        // Un projet possède plusieurs tâches.
        // Du côté plusieurs, utiliser List<TypeDuModele>.
        //
        // Après avoir modifié les relations ou les validations,
        // dans la console du gestionnaire de package :
        // Add-Migration NomMigration
        // Update-Database

        [ValidateNever]
        public List<MyTask> Tasks { get; set; }
    }
}
