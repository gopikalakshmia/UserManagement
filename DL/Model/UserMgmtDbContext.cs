using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DL.Model
{
    public class UserMgmtDbContext:DbContext
    {
        public UserMgmtDbContext()
        {
        }
        public DbSet<UserDetail> UserDetails { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if(!optionsBuilder.IsConfigured)
            {
                // Example configuration, replace with actual connection string or configuration as needed
                optionsBuilder.UseSqlServer("Server=localhost;Database=UserMgmt;User Id=sa;Password=password;TrustServerCertificate=True");
            }

            base.OnConfiguring(optionsBuilder);
        }
    }
}
