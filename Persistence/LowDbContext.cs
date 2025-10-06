using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Persistence
{
    public class LowDbContext : DbContext
    {
        public LowDbContext(DbContextOptions<LowDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(LowDbContext).Assembly);
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Case> Cases { get; set; }
        public DbSet<Lawyer> Lawyers { get; set; }
        public DbSet<Document>  Documents { get; set; }
        public DbSet<LawyerRating> LawyerRating { get; set; }
        public DbSet<Court> Courts { get; set; }
        public DbSet<Hearing> Hearings { get; set; }
        public DbSet<ConsultationBooking> consultationBookings { get; set; }
        public DbSet<LawyerAvailability> lawyerAvailabilities { get; set; }




    }
}
