using ConsoleApp4.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace TEST_Wizard
{
    public class UnitTest1
    {
        [Fact]
        public void AddDuplicateWizardName_ShouldThrowDbUpdateException()
        {
            var connection = new SqliteConnection("Filename=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<HogwartsDbContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new HogwartsDbContext(options))
            {
                context.Database.EnsureCreated();
            }

            using (var context = new HogwartsDbContext(options))
            {  
                var wizard1 = new Wizard { Name = "Гаррі Поттер", House = "Грифіндор" };
                context.Wizards.Add(wizard1);
                context.SaveChanges();

                var wizard2 = new Wizard { Name = "Гаррі Поттер", House = "Слизерин" };
                context.Wizards.Add(wizard2);

                Assert.Throws<DbUpdateException>(() =>
                {
                    context.SaveChanges();
                });
            }
            connection.Close();
        }
    }
}
