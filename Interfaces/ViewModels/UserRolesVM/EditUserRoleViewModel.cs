using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.ViewModels.UserRolesVM
{
    public class EditUserRoleViewModel
    {
        public string UserId { get; set; }
        public string StudentName { get; set; }
        public List<UserRoleViewModel> Roles { get; set; }
    }
}
