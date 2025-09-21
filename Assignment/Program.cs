using Assignment.DbContexts;
using Assignment.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
           using AirlineDbContext dbContext = new AirlineDbContext();

            #region Q A
            AirLine EgyptAir = new AirLine()
            {
                Name = "EgyptAir",
                ContactPerson = "Ahmed Ali",
                Address = "Cairo",
                AirlinePhones = new List<AirlinePhone>
                {
                    new AirlinePhone { PhoneNumber = "0123456789" },
                    new AirlinePhone { PhoneNumber = "0113654789" }
                }
            };

            //dbContext.AirLines.Add(EgyptAir);

            //dbContext.SaveChanges();
            #endregion

            #region Q B
            AirCraft aircraft = new AirCraft
            {
                Model = "Model01",
                Capacity = 180,
                AirLine = EgyptAir
            };
            //dbContext.AirCrafts.Add(aircraft);
            //dbContext.SaveChanges();
            #endregion

            #region Q c

            Transaction transaction = new Transaction
            {
                Amout = 50000,
                Description = "Tickets",
                Date = DateTime.Now,
                AirLine = EgyptAir
            };
            //dbContext.Transactions.Add(transaction);
            //dbContext.SaveChanges();
            #endregion

            #region Section A : Loading Related Data

            #region Q1 [Load "EgyptAir" With all its aircrafts and their routes]

            //var egyptAir = dbContext.AirLines
            //                        .Where(a => a.Name == "EgyptAir")
            //                        .Include(a => a.AirCrafts)
            //                        .ThenInclude(ac => ac.AssignedRoutes)
            //                        .ThenInclude(ra => ra.Route)
            //                        .FirstOrDefault();
            //if (egyptAir != null)
            //{
            //    Console.WriteLine($"Airline: {egyptAir.Name}");
            //    foreach (var airCraft in egyptAir.AirCrafts)
            //    {
            //        Console.WriteLine($"\tAircraft Model: {airCraft.Model}, Capacity: {airCraft.Capacity}");
            //        foreach (var assignedRoute in airCraft.AssignedRoutes)
            //        {
            //            Console.WriteLine($"\t\tRoute from {assignedRoute.Route.Origin} to {assignedRoute.Route.Destination}, Distance: {assignedRoute.Route.Distance} km");
            //        }
            //    }
            //}
            #endregion

            #region Q2 [Retrieve all airlines with their employees, and for each employee load their qualifications]

            //var airlinesWithEmployees = dbContext.AirLines
            //                                    .Include(a => a.Employees)
            //                                    .ThenInclude(e => e.Qualifications)
            //                                    .ToList();

            //foreach (var airline in airlinesWithEmployees)
            //{
            //    Console.WriteLine($"Airline: {airline.Name}");
            //    foreach (var employee in airline.Employees)
            //    {
            //        Console.WriteLine($"\tEmployee: {employee.Name}, Position: {employee.Position}");
            //        foreach (var qual in employee.Qualifications)
            //        {
            //            Console.WriteLine($"\t\tQualification: {qual.Qualification}");
            //        }
            //    }
            //}
            #endregion

            #region Q3 [Load all airlines with their transactions, but only include transactions where Amount > 10000]
            //var airlines = dbContext.AirLines.ToList();


            //foreach (var airline in airlines)
            //{
            //    dbContext.Entry(airline)
            //        .Collection(a => a.Transactions)
            //        .Query()
            //        .Where(t => t.Amout > 10000)
            //        .Load();
            //}

            //foreach (var airline in airlines)
            //{
            //    Console.WriteLine($"Airline: {airline.Name}");
            //    foreach (var trans in airline.Transactions)
            //    {
            //        Console.WriteLine($"\tTransaction: {trans.Description}, Amount: {trans.Amout}");
            //    }
            //}

            #endregion

            #region Q4 [Select all routes along with the model of aircrafts assigned to them]

            //var routes= dbContext.Routes.ToList();
            //foreach (var route in routes)
            //{
            //    dbContext.Entry(route).Collection(r => r.AssignedRoutes).Query().Include(ar => ar.AirCraft).Load();
            //}
            //foreach (var route in routes)
            //{
            //    Console.WriteLine($"Route from {route.Origin} to {route.Destination}, Distance: {route.Distance} km");
            //    foreach (var assignedRoute in route.AssignedRoutes)
            //    {
            //        Console.WriteLine($"\tAircraft Model: {assignedRoute.AirCraft.Model}, Capacity: {assignedRoute.AirCraft.Capacity}");
            //    }
            //}

            #endregion

            #region Q5 [Retrieve all aircrafts with their airline and the airline’s phones.]
            //var aircrafts = dbContext.AirCrafts.Include(a=>a.AirLine)
            //                                   .ThenInclude(ar=>ar.AirlinePhones)
            //                                   .ToList();

            //foreach (var ac in aircrafts)
            //{
            //    Console.WriteLine($"Aircraft Model: {ac.Model}, Capacity: {ac.Capacity}");
            //    Console.WriteLine($"\tAirline: {ac.AirLine.Name}");
            //    foreach (var phone in ac.AirLine.AirlinePhones)
            //    {
            //        Console.WriteLine($"\t\tPhone: {phone.PhoneNumber}");
            //    }
            //}


            #endregion

            #endregion


            #region Section B : Join Operators

            #region Q1 [List all employees with their airline name]
            //var employeesAirline= dbContext.Employees.Join(dbContext.AirLines,
            //                                 e=>e.AirLineId,
            //                                 ar=>ar.Id,
            //                                 (e,ar)=>new 
            //                                 { 
            //                                     EmployeeName=e.Name,
            //                                     AirlineName=ar.Name

            //                                 });

            //foreach (var item in employeesAirline)
            //    Console.WriteLine(item);
            #endregion

            #region Q2 [Show all routes with the aircraft model assigned and the airline name that owns the aircraft.]
            //var result = from ar in dbContext.AssignedRoutes
            //             join r in dbContext.Routes on ar.RouteId equals r.Id
            //             join ac in dbContext.AirCrafts on ar.AirCraftId equals ac.Id
            //             join al in dbContext.AirLines on ac.AirLineId equals al.Id
            //             select new
            //             {
            //                 Route = "from " + r.Origin + " to " + r.Destination,
            //                 aircraftName = ac.Model,
            //                 airLineName = al.Name
            //             };
            //foreach (var item in result)
            //    Console.WriteLine(item);

            #endregion

            #region Q3 [For each airline, list its aircraft models]
            //var airline = from al in dbContext.AirLines
            //              join ac in dbContext.AirCrafts on al.Id equals ac.AirLineId
            //              select new
            //              {
            //                  AirlineName = al.Name,
            //                  AircraftModel = ac.Model
            //              };
            //foreach (var item in airline)
            //{
            //    Console.WriteLine(item);

            //}
            #endregion


            #region Q4 [Show all transactions (id, amount, description) along with the airline name, but only where Amount > 20000]

            //var transactions = from t in dbContext.Transactions
            //                   join al in dbContext.AirLines on t.AirLineId equals al.Id
            //                   where t.Amout > 20000
            //                   select new
            //                   {
            //                       id = t.Id,
            //                       amount = t.Amout,
            //                       description = t.Description,
            //                       airlineName = al.Name
            //                   };
            //foreach (var item in transactions)
            //{
            //      Console.WriteLine(item);  
            //}
            #endregion


            #endregion




        }
    }
}
