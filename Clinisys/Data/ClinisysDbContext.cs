using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Clinisys.Data
{
    public class ClinisysDbContext(DbContextOptions<ClinisysDbContext> options) : IdentityDbContext(options)
    {
    }
}
