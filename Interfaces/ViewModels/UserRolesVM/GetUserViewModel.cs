using Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.ViewModels.UserRolesVM
{
    public class GetUserViewModel
    {
        public string Id { get; set; }
        public string StudentName { get; set; }
        public string Email { get; set; }
        public int GradId { get; set; }
        public string GradName { get; set; }
        public int SpecializationId { get; set; }
        public string SpecializationName { get; set; }

        public IEnumerable<string> Roles { get; set; }

    }
}
