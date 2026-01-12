using System.CodeDom.Compiler;
using System.Data.Entity.Migrations;
using System.Data.Entity.Migrations.Builders;
using System.Data.Entity.Migrations.Infrastructure;
using System.Data.Entity.Migrations.Model;
using System.Resources;

namespace TeeTrove.Migrations;

[GeneratedCode("EntityFramework.Migrations", "6.4.4")]
public sealed class Initial : DbMigration, IMigrationMetadata
{
	private readonly ResourceManager Resources = new ResourceManager(typeof(Initial));

	string IMigrationMetadata.Id => "202309301316580_Initial";

	string IMigrationMetadata.Source => null;

	string IMigrationMetadata.Target => Resources.GetString("Target");

	public override void Up()
	{
		CreateTable("dbo.Tees", delegate(ColumnBuilder c)
		{
			ColumnModel id = c.Int(false, identity: true);
			ColumnModel userId = c.Int(false);
			int? maxLength = int.MaxValue;
			ColumnModel title = c.String(null, maxLength);
			maxLength = int.MaxValue;
			return new
			{
				Id = id,
				UserId = userId,
				Title = title,
				ImagePath = c.String(null, maxLength),
				Price = c.Double(false)
			};
		}).PrimaryKey(t => t.Id);
		CreateTable("dbo.Users", delegate(ColumnBuilder c)
		{
			ColumnModel id = c.Int(false, identity: true);
			int? maxLength = int.MaxValue;
			ColumnModel username = c.String(null, maxLength);
			maxLength = int.MaxValue;
			ColumnModel email = c.String(null, maxLength);
			maxLength = int.MaxValue;
			ColumnModel password = c.String(null, maxLength);
			maxLength = int.MaxValue;
			return new
			{
				Id = id,
				Username = username,
				Email = email,
				Password = password,
				RememberToken = c.String(null, maxLength)
			};
		}).PrimaryKey(t => t.Id);
	}

	public override void Down()
	{
		DropTable("dbo.Users");
		DropTable("dbo.Tees");
	}
}
