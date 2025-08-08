using Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.ViewModels.FilesVM
{
    public class GetFilesViewModel
    {
        public int FilesId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public int FileYear { get; set; }

        public string FileGuid { get; set; }

        public int MaterialId { get; set; }

        public virtual Material Material { get; set; }
    }
}
