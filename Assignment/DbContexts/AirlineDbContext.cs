using Assignment.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.DbContexts
{
    internal class AirlineDbContext : DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server =.;Database=AirLineDB;Trusted_Connection=True;trustservercertificate=true");
        }

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region Airline , Phone (One-to-Many)
            modelBuilder.Entity<AirlinePhone>()
                        .HasOne(p => p.Airline)
                        .WithMany(a => a.AirlinePhones)
                        .HasForeignKey(p => p.AirlineId);
            #endregion

            #region Employee , Qualification (One-to-Many)
            modelBuilder.Entity<EmployeeQualification>()
                        .HasOne(q => q.Employee)
                        .WithMany(e => e.Qualifications)
                        .HasForeignKey(q => q.EmployeeId);
            #endregion

            #region Airline , Employee (One-to-Many)
            modelBuilder.Entity<Employee>()
                   .HasOne(e => e.AirLine)
                   .WithMany(a => a.Employees)
                   .HasForeignKey(e => e.AirLineId);

            #endregion

            #region Airline , Transaction (One-to-Many)
            modelBuilder.Entity<Transaction>()
               .HasOne(t => t.AirLine)
               .WithMany(a => a.Transactions)
               .HasForeignKey(t => t.AirLineId);
            #endregion



            #region  Airline , AirCraft (One-to-Many)
            modelBuilder.Entity<AirCraft>()
                   .HasOne(ac => ac.AirLine)
                   .WithMany(a => a.AirCrafts)
                   .HasForeignKey(ac => ac.AirLineId);
            #endregion

            #region Aircraft , Route (Many-to-Many)
            modelBuilder.Entity<AssignedRoutes>()
               .HasKey(AR => new { AR.AirCraftId, AR.RouteId });

            modelBuilder.Entity<AssignedRoutes>()
            .HasOne(AR => AR.AirCraft)
            .WithMany(a => a.AssignedRoutes)
            .HasForeignKey(AR => AR.AirCraftId);

            modelBuilder.Entity<AssignedRoutes>()
                .HasOne(AR => AR.Route)
                .WithMany(r => r.AssignedRoutes)
                .HasForeignKey(AR => AR.RouteId);
            #endregion







        }

        public DbSet<AirLine> AirLines { get; set; }

        public DbSet<AirlinePhone> AirlinePhones { get; set; }

        public DbSet<Employee> Employees { get; set; }

        public DbSet<EmployeeQualification> EmployeeQualifications { get; set; }

        public DbSet<Transaction> Transactions { get; set; }

        public DbSet<AirCraft> AirCrafts { get; set; }

        public DbSet<Route> Routes { get; set; }

        public DbSet<AssignedRoutes> AssignedRoutes
        {
            get; set;


        }
    }
}
