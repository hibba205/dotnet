using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using authapp.Data;
using Microsoft.EntityFrameworkCore;
using authapp.Models;

namespace authapp.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
    }
}

