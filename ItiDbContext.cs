using EF_Core_01.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_01.Context
{
    internal class ItiDbContext : DbContext
    {
        public ItiDbContext() : base()
        {
            
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = DESKTOP-MDUDI8C ; Database = ItiDbContext ; Trusted_Connection = true ; TrustServerCertificate=True");
        }                                                                                                        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Stud_Course>()
                .HasKey(c => new { c.Stud_Id, c.Course_Id });

            modelBuilder.Entity<Course_Ins>()
                .HasKey(c => new { c.Ins_Id, c.Course_Id });

            modelBuilder.Entity<Instractor>()
                        .HasOne(I => I.InsDepartment)
                        .WithMany(D => D.ContainInstractor)
                        .OnDelete(DeleteBehavior.NoAction);
        }

        public DbSet<Student> Students { get; set; } 
        public DbSet<Stud_Course> Stud_Courses { get; set; }
        public DbSet<Course> Courses { get; set; }  
        public DbSet<Topic> Topics { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Course_Ins> Course_Ins { get; set; }
        public DbSet<Instractor> Instractors { get; set; }
    }
}
