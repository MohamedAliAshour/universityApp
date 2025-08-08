using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.ViewModels.UserRolesVM
{
    public class EditUserViewModel
    {
        public string Id { get; set; }
        [Required]
        [Display(Name = "StudentName")]
        public string StudentName { get; set; }

        [Required]
        [Display(Name = "Grad")]
        [Column("Grad_ID")]
        public int GradId { get; set; }

        [Required]
        [Display(Name = "Specialization")]
        [Column("Specialization_ID")]
        public int SpecializationId { get; set; }

        [Required]
        [Display(Name = "Email")]
        public string Email { get; set; }

        public List<UserRoleViewModel> Roles { get; set; }
    }
}
