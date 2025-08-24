using Api_Day1.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Api_Day1.Data
{
	public class ApplicationDbContext : DbContext
	{
		protected ApplicationDbContext()
		{
		}
		public ApplicationDbContext(DbContextOptions options) : base(options)
		{
		}

		public DbSet<Course> Courses { get; set; }

	}
}
	