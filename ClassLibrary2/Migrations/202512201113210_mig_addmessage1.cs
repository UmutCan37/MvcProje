namespace ClassLibrary2.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class mig_addmessage1 : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Messsages", newName: "Messages");
        }
        
        public override void Down()
        {
            RenameTable(name: "dbo.Messages", newName: "Messsages");
        }
    }
}
