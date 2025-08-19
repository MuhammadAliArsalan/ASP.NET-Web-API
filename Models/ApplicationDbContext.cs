using Microsoft.EntityFrameworkCore;
using System;

namespace WebAPI.Models
{
	public class ApplicationDbContext:DbContext
	{
		public ApplicationDbContext()
		{
		}

		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
		: base(options)
		{ }

		public DbSet<Product>Products { get; set; }
	}
}
