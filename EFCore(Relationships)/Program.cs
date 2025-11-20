using EFCore_Relationships_.DbContext;
using EFCore_Relationships_.Entity;
using Microsoft.EntityFrameworkCore;

namespace EFCore_Relationships_
{
    internal class Program
    {
         static void Main(string[] args)
        {
            using AirLineDbContext db = new AirLineDbContext();

            //var egyptAir = new AirLine
            //{
            //    Name = "EgyptAir",
            //    ContactPerson = "Ahmed Ali",
            //    Phone = "0123456789",
            //    Address = "Cairo"
            //};
            //db.AirLines.Add(egyptAir);
            //db.SaveChanges();

            // var airLine = db.AirLines.FirstOrDefault(a => a.Name == "EgyptAir");
            // if (airLine == null)
            //     Console.WriteLine("EgyptAir not found");

            // var airCraft = new AirCraft
            // {
            //     Model = "Model01",
            //     Capacity = 180,
            //     AirLineId = airLine!.Id,
            // };
            //db.AirCrafts.Add(airCraft);
            // db.SaveChanges();

            //var airLine = db.AirLines.FirstOrDefault(a => a.Name == "EgyptAir");
            //if(airLine == null)
            //    Console.WriteLine("EgyptAir not found");

            //var transaction = new Transaction
            //{
            //    Amount = 5000,
            //    Description = "Tickets",
            //    Date = DateTime.Now,
            //    AirLineId = airLine!.Id,

            //};
            //db.Transactions.Add(transaction);
            //db.SaveChanges();

            //var allEmployees = db.Employees
            //    .Include(e => e.AirLine)
            //    .Where(e => e.AirLine != null && e.AirLine.Name == "EgyptAir").ToList();

            //foreach (var employee in allEmployees)
            //{
            //    Console.WriteLine(employee);
            //}

            //var allTransaction = db.Transactions
            //    .Where(t => t.AirLine.Name == "EgyptAir").ToList();

            //foreach (var transaction in allTransaction)
            //{
            //
            //    Console.WriteLine($"{transaction.Id} - {transaction.Description} - {transaction.Amount}");
            //}

            //var totalNumOfEmployees = db.AirLines
            //    .Select(a => new
            //    {
            //        AirLine = a.Name,
            //        NumEmployees = a.EmployeessWorks.Count
            //    }).ToList();

            //foreach (var employee in totalNumOfEmployees)
            //{
            //    Console.WriteLine($"{employee.AirLine} = {employee.NumEmployees}");

            //}


            //var craft = db.AirCrafts.FirstOrDefault(a=>a.Model == "Model01");
            //if (craft == null)
            //    throw new Exception("Model01 not found");
            //craft.Capacity = 200;
            //db.SaveChanges();

            //var insertRoute = new Route
            //{
            //    Orgin = "Cairo",
            //    Destination = "Dubai",
            //    Classification = "International",
            //    Distance = 2400
            //};

            //db.routes.Add(insertRoute);
            //db.SaveChanges();
        }
    }
}
