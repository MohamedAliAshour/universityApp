using Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.ViewModels.MaterialVM
{
    public class GetMaterialViewModel
    {
        public int MaterialId { get; set; }

        public string Name { get; set; }

        public bool? Valid { get; set; }

        public int GradId { get; set; }

        public int SemesterId { get; set; }

        public int SpecializationId { get; set; }

        public virtual ICollection<Files> Files { get; set; } = new List<Files>();

        public virtual Grad Grad { get; set; }

        public virtual Semester Semester { get; set; }

        public virtual Specialization Specialization { get; set; }
    }
}
