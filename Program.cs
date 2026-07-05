using ConsoleApp4.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        var context = new HogwartsDbContext();
        Console.WriteLine("ADD");

        if (!context.Wizards.Any())
        {
            var harry = new Wizard { Name = "Гаррі Поттер", House = "Грифіндор", BloodStatus = "Half-blood" };
            var hermione = new Wizard { Name = "Герміона Ґрейнджер", House = "Грифіндор", BloodStatus = "Muggle-born" };
            var ron = new Wizard { Name = "Рон Візлі", House = "Грифіндор", BloodStatus = "Pure-blood" };
            var draco = new Wizard { Name = "Драко Мелфой", House = "Слизерин", BloodStatus = "Pure-blood" };
            var luna = new Wizard { Name = "Луна Лавґуд", House = "Рейвенклов", BloodStatus = "Pure-blood" };

            context.Wizards.AddRange(harry, hermione, ron, draco, luna);
            context.SaveChanges();
            Console.WriteLine("The Wizards is added!");
        }
        else
        {
            Console.WriteLine("The Wizards are already exist.");
        }

        Console.WriteLine("\nList of all of the Wizards:");
        var allWizards = context.Wizards.ToList();
        foreach (var w in allWizards)
        {
            Console.WriteLine($"ID: {w.WizardId}, Name: {w.Name}, House: {w.House}, Bloodstatus: {w.BloodStatus}");
        }


        Console.WriteLine("\nFilter by House");
        var gryffindorWizards = context.Wizards
            .Where(w => w.House == "Грифіндор")
            .ToList();

        Console.WriteLine("Wizards of Грифіндор:");
        foreach (var w in gryffindorWizards)
        {
            Console.WriteLine($" - {w.Name}, House: {w.House}");
        }

        Console.WriteLine("\nData update for Rone Whistle...");

        var ronToUpdate = context.Wizards.FirstOrDefault(w => w.Name == "Rone Whistle");

        if (ronToUpdate != null)
        {
            ronToUpdate.BloodStatus = "Pure-blood (Updated)";
            Console.WriteLine($"Data for {ronToUpdate.Name} is updated and saved successfully!");
        }
        else
        {
            Console.WriteLine("Rone Whistle.");
        }
    }
}
