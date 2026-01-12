using System.Data.Entity;
using TeeTrove.Models;

namespace TeeTrove.Data;

public class DataContext : DbContext
{
	public DbSet<User> User { get; set; }

	public DbSet<Tee> Tee { get; set; }

	public DataContext()
		: base("DataContext")
	{
	}
}
