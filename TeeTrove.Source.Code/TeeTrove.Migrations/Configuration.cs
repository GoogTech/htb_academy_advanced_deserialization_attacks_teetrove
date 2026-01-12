using System.Data.Entity.Migrations;
using System.Data.SQLite.EF6.Migrations;
using TeeTrove.Data;

namespace TeeTrove.Migrations;

public class Configuration : DbMigrationsConfiguration<DataContext>
{
	public Configuration()
	{
		base.AutomaticMigrationsEnabled = false;
		SetSqlGenerator("System.Data.SQLite", new SQLiteMigrationSqlGenerator());
	}
}
