using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace R1Test.Model
{
    public class ApplicationDBcontext:IdentityDbContext<User>
    {
        public ApplicationDBcontext(DbContextOptions<ApplicationDBcontext> options) : base(options)
        {

        }
        public DbSet<Student> students { get; set; }
        public DbSet<User> users { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var hasher = new PasswordHasher<User>();

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = "1",
                    Name = "Admin",
                    UserName = "admin@test.com",
                    Email = "admin@test.com",
                    NormalizedEmail = "ADMIN@TEST.COM",
                    NormalizedUserName = "ADMIN@TEST.COM",
                    PasswordHash = hasher.HashPassword(null, "123456")
                },
                new User
                {
                    Id = "2",
                    Name = "Sandesh",
                    UserName = "sandesh@test.com",
                    Email = "sandesh@test.com",
                    NormalizedEmail = "SANDESH@TEST.COM",
                    NormalizedUserName = "SANDESH@TEST.COM",
                    PasswordHash = hasher.HashPassword(null, "123456")
                }
            );
        }
    }

}
