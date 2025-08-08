using Entities.Models;
using Interfaces.ViewModels.MaterialVM;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.ViewModels.FilesVM
{
    public class GetFilessWithPaginationViewModel
    {

        public int FilesId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public int FileYear { get; set; }

        public string GradName { get; set; }

        public string Semester { get; set; }

        public string Specialization { get; set; }

        public Guid FileGuid { get; set; }

        public int MaterialId { get; set; }

        public string MaterialName { get; set; }

        public virtual Material Material { get; set; }

    }
}
