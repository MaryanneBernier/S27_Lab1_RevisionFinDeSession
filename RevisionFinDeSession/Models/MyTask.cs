using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RevisionFinDeSession.Models
{
    public class MyTask
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "NameRequired")]
        [DisplayName("Name")]
        [StringLength(64, MinimumLength = 4, ErrorMessage = "NameLength")]
        public string Name { get; set; }

        [Required(ErrorMessage = "CommentsRequired")]
        [DisplayName("Comments")]
        [StringLength(1024, MinimumLength = 10, ErrorMessage = "CommentsLength")]
        public string Comments { get; set; }

        [DisplayName("CompletionDate")]
        public DateTime? CompletionDate { get; set; }

        [DisplayName("Project")]
        [ForeignKey("Project")]
        public int projectId { get; set; }

        [DisplayName("Project")]
        [ValidateNever]
        public Project Project { get; set; }
    }
}
