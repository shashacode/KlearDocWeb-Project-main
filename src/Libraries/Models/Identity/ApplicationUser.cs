using Microsoft.AspNetCore.Identity;
using Models.Settings;
using System;
using System.Collections.Generic;

namespace Identity.Models
{
    public class ApplicationUser : IdentityUser<int>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public long KDID { get; } = KDIDGenerator.GenerateRandom10Digit();
        public ICollection<ApplicationUserRole> UserRoles { get; set; }
    }

}
