using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Client.Library.Entities;

namespace Client.Library
{
    public class ClientDatabaseContext : DbContext
    {
        public ClientDatabaseContext(DbContextOptions<ClientDatabaseContext> options) : base(options)
        { }
        public DbSet<Users> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ClientDatabaseContext).Assembly);
            base.OnModelCreating(modelBuilder);

            //set the primary key

            modelBuilder.Entity<Users>().HasKey(c => c.Id);
            //set the identity column: identity increment and identity seed
            modelBuilder.Entity<Users>().Property(c => c.Id).UseIdentityColumn(1, 100000);

            modelBuilder.Entity<Users>().HasData(
                new Users { Id = 1, ClientName = "William Walkon", location = "Tableview", RegisteredOn = new DateTime(2025,06,11, 9, 15, 0) },
                new Users { Id = 2, ClientName = "Steve Skiena", location = "Pretoria", RegisteredOn = new DateTime(2023,06,11, 9, 15, 0) },
                new Users { Id = 3, ClientName = "Adnan Aziz", location = "Middleburg", RegisteredOn = new DateTime(2024,08,11, 9, 15, 0) },
                new Users { Id = 4, ClientName = "George Heineman", location = "Polokwane", RegisteredOn = new DateTime(2022,06,20, 9, 15, 0) },
                new Users { Id = 5, ClientName = "Eric Matthes", location = "Cape Town", RegisteredOn = new DateTime(2024,06,11, 9, 15, 0) },
                new Users { Id = 6, ClientName = "Joshua Bloch", location = "Polokwane", RegisteredOn = new DateTime(2024, 01, 21, 9, 15, 0) },
                new Users { Id = 7, ClientName = "Brian W. Kernighan", location = "Cape Town", RegisteredOn = new DateTime(2024,09,16, 9, 15, 0) },
                new Users { Id = 8, ClientName = "Gary Donahue", location = "Pretoria", RegisteredOn = new DateTime(2024,06,11, 9, 15, 0) },
                new Users { Id = 9, ClientName = "Rich Seifert and James Edwards", location = "Johannesburg", RegisteredOn = new DateTime(2024,08,16, 9, 15, 0) },
                new Users { Id = 10, ClientName = "Marijn Haverbeke", location = "Pretoria", RegisteredOn = new DateTime(2024,05,11, 9, 15, 0) },

                new Users { Id = 11, ClientName = "James F Kurose and Keith W Ross", location = "Johannesburg", RegisteredOn = new DateTime(2024,06,11, 9, 15, 0) },
                new Users { Id = 12, ClientName = "Gary Donahue", location = "Tableview", RegisteredOn = new DateTime(2024,05,11, 9, 15, 0) },
                new Users { Id = 13, ClientName = "Brian W. Kernighan, Dennis M", location = "Pretoria", RegisteredOn = new DateTime(2023,03,11, 9, 15, 0) },
                new Users { Id = 14, ClientName = "Kathy Sierra and Bert Bates", location = "tableview", RegisteredOn = new DateTime(2024,06,11, 9, 15, 0) },
                new Users { Id = 15, ClientName = "Forouzan", location = "Pretoria", RegisteredOn = new DateTime(2025,10,11, 9, 15, 0) },
                new Users { Id = 16, ClientName = "Paul Barry", location = "Pretoria", RegisteredOn = new DateTime(2024,06,11, 9, 15, 0) },

                new Users { Id = 17, ClientName = "Paul Donald E. Knuth", location = "Johannesburg", RegisteredOn = new DateTime(2024,06,11, 9, 15, 0) },
                new Users { Id = 18, ClientName = "James F Kurose", location = "Pretoria", RegisteredOn = new DateTime(2025,10,11, 9, 15, 0) },
                new Users { Id = 19, ClientName = "James Edwards", location = "Middleburg", RegisteredOn = new DateTime(2026,01,09, 9, 15, 0) },
                new Users { Id = 20, ClientName = "Marijn Haverbeke", location = "Pretoria", RegisteredOn = new DateTime(2024,06,11, 9, 15, 0) },
                new Users { Id = 21, ClientName = "Alan Dennis", location = "Middleburg", RegisteredOn = new DateTime(2024,11,20, 9, 15, 0) },
                new Users { Id = 22, ClientName = "Kathy Sierra", location = "Johannesburg", RegisteredOn = new DateTime(2024,06,11, 9, 15, 0) },
                new Users { Id = 23, ClientName = "Dennis M. Ritchie", location = "Cape Town", RegisteredOn = new DateTime(2023,03,11, 9, 15, 0) },
                new Users { Id = 24, ClientName = "Donald E. Knuth", location = "Pretoria", RegisteredOn = new DateTime(2024, 06, 11, 9, 15, 0) });

        }
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in base.ChangeTracker.Entries<BaseEntity>()
                .Where(q => q.State == EntityState.Added || q.State == EntityState.Modified))
            {
                entry.Entity.DateModified = DateTime.Now;
                entry.Entity.ModifiedBy = "Admin";
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.DateCreated = DateTime.Now;
                    entry.Entity.CreatedBy = "Admin";
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}