using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assissment_Ahmed_ghalaab.Models
{
    public class Connectionstring : DbContext
    {
        public DbSet<User> Users { get; set; }

        public DbSet<Department> Department { get; set; }
        public DbSet<LeaveRequest> LeaveRequest { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=COM184-LAB3\\SQLEXPRESS;Initial Catalog=HR_System;Integrated Security=True;Trust Server Certificate=True");
        }
    }
}
