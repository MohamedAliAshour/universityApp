using Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.ViewModels.GradVM
{
    public class SaveGradViewModel
    {
        public int GradId { get; set; }

        public string Name { get; set; }

        public bool? Valid { get; set; }

        public virtual ICollection<Material> Materials { get; set; } = new List<Material>();

        public string Error { get; set; } = string.Empty;
    }
}
