using Entities.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.ViewModels.FilesVM
{
    public class SaveFilesViewModel
    {
        public int FilesId { get; set; }

        public string? Name { get; set; }

        public string Description { get; set; }

        [Column("File_Year")]
        public int FileYear { get; set; }

        [Column("File_GUID")]
        public string? FileGuid { get; set; }

        public int MaterialId { get; set; }


        public virtual Material? Material { get; set; }

        public string Error { get; set; } = string.Empty;
    }
}
