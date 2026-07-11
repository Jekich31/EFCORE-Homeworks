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
        try
        {
            var wandsViewData = context.WizardWands.ToList();
            foreach (var item in wandsViewData)
            {
             
                Console.WriteLine($"Wizard: {item.Name}, House: {item.House}, Material: {item.CoreMaterial}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error of View: {ex.Message}");
        }
    }
    }
