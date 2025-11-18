using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem2.Models;


namespace LibraryManagementSystem2.Data
{
	public class ApplicationDbContext : DbContext
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
		  : base(options) { }

		public DbSet<Book> Books { get; set; } = null!;
		}
}
