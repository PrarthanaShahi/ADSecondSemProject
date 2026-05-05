using L3C4WebApi.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace L3C4WebApi.Data
{
	public class AppDbContext : IdentityDbContext<User,IdentityRole<Guid>,Guid>
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
		{
			
		}

		public DbSet<Course> Courses { get; set; }
		public DbSet<Module> Modules { get; set; }

		protected override void OnModelCreating(ModelBuilder builder)
		{
			base.OnModelCreating(builder);

			builder.Entity<User>().ToTable("Users");
			builder.Entity<IdentityRole<Guid>>().ToTable("Roles");

			SeedRoles(builder);
		}

		public void SeedRoles(ModelBuilder builder)
		{
			List<IdentityRole<Guid>> identityRoles = [
					
				new IdentityRole<Guid>{
					Id = Guid.NewGuid(),
					Name = "Admin",
					NormalizedName = "ADMIN",
					ConcurrencyStamp = Guid.NewGuid().ToString(),
				},
				new IdentityRole<Guid>{
					Id = Guid.NewGuid(),
					Name = "Student",
					NormalizedName = "STUDENT",
					ConcurrencyStamp = Guid.NewGuid().ToString(),
				},
				new IdentityRole<Guid>{
					Id = Guid.NewGuid(),
					Name = "Staff",
					NormalizedName = "STAFF",
					ConcurrencyStamp = Guid.NewGuid().ToString(),
				}
				
				];

			builder.Entity<IdentityRole<Guid>>().HasData(identityRoles);
		}
	}
}
