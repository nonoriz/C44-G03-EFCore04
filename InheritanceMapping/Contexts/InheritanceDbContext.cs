using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InheritanceMapping.TBH;
using InheritanceMapping.TPCT;
using InheritanceMapping.TPT;
using Microsoft.EntityFrameworkCore;

namespace InheritanceMapping.Contexts

{
    internal class InheritanceDbContext: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server =.;Database=InheritanceDB;Trusted_Connection=True;trustservercertificate=true");
        }

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Vehicle>()
                        .HasDiscriminator<string>("VehicleType")
                        .HasValue<Car>("Car")
                        .HasValue<Bus>("Bus");

            modelBuilder.Entity<CreditCardPayment>().ToTable("CreditCardPayments");
            modelBuilder.Entity<CashPayment>().ToTable("CashPayments");

            //modelBuilder.Entity<Book>().HasBaseType(typeof(Product));
            //modelBuilder.Entity<Electronics>().HasBaseType(typeof(Product));

        }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Payment> Payments { get; set; }
        //public DbSet<CreditCardPayment> CreditCardPayments { get; set; }
        //public DbSet<CashPayment> CashPayments { get; set; }

        public DbSet<Book> Books { get; set; }
        public DbSet<Electronics> Electronics { get; set; }
    }
}
