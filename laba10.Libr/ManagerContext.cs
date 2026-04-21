using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace laba10.Libr
{
    public class ManagerContext : DbContext
    {
        public ManagerContext()
        {
            Database.EnsureCreated();
        }

        public DbSet<Manager> Managers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder building_context)
        => building_context.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=Var7_ManagerDB;Trusted_Connection=True;TrustServerCertificate=True;");

        private static ManagerContext? _context;

        public static ManagerContext GetContext()
        {
            if(_context == null)
            {
                _context = new ManagerContext();
            } 
            return _context;
        }
    }
}
