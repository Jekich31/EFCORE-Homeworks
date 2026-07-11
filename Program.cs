using ConsoleApp4.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Text;

class Program
{
    static async Task Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        using (var context = new HogwartsDbContext())
        {
            var house = "Грифіндор";
            var wizards = await context.Wizards
                .FromSqlRaw("EXEC sp_GetWizardsByHouse @House = {0}", house)
                .ToListAsync();
            Console.WriteLine($"Wizards of the house {house}:");

            if (wizards.Count == 0)
            {
                Console.WriteLine("Here is studying no one.");
            }
            else
            {
                foreach (var wizard in wizards)
                {
                    Console.WriteLine($"- {wizard.Name}");
                }
            }
        }
    }
}