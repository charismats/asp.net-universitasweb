using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using Universitasweb.Models;

namespace Universitasweb.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {

        }
        
        public DbSet<Mahasiswa> Mahasiswas { get; set; }
    }
}
