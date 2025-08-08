using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using Entities.Models;
using Microsoft.AspNetCore.Identity;

namespace universityApp.Areas.Identity.Data;

// Add profile data for application users by adding properties to the UserSample class
public class UserSample : IdentityUser
{
    public string StudentName { get; set; }

    [Column("Grad_ID")]
    public int GradId { get; set; }

    [Column("Specialization_ID")]
    public int SpecializationId { get; set; }
    [Column("ProfilePicture")]
    public byte[]? ProfilePicture { get; set; }

}

