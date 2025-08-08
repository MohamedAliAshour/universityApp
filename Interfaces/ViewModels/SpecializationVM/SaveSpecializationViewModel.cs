using Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.ViewModels.SpecializationVM
{
    public class SaveSpecializationViewModel
    {
        public int SpecializationId { get; set; }

        public string Name { get; set; }

        public bool? Valid { get; set; }

        public virtual ICollection<Material> Materials { get; set; } = new List<Material>();

        public string Error { get; set; } = string.Empty;
    }
}
