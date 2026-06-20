using Microsoft.EntityFrameworkCore;
using SGPIR.Domain.Entities;
using System;

namespace SGPIR.Infrastructure.Persistance
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            Database.EnsureCreated();
        }

        public DbSet<SMS> SMS { get; set; }
        public DbSet<SmsMessage> SmsMessages { get; set; }
        public DbSet<Channel> Channels { get; set; }
        public DbSet<ChannelRuntimeState> ChannelRuntimeStates { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<User> Users { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

    }
}
