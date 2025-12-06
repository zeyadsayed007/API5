using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public static class SeedData
    {
        public static async Task SeedAsync(DemoContext context)
        {
            if (!await context.CarTypes.AnyAsync())
            {
                context.CarTypes.AddRange(
                    new CarType { Name = "SUV" },
                    new CarType { Name = "Sedan" },
                    new CarType { Name = "Truck" }
                );
            }

            if (!await context.Dealers.AnyAsync())
            {
                context.Dealers.AddRange(
                    new Dealer { Name = "Cairo Auto", Phone = "0100000000", Address = "Nasr City" },
                    new Dealer { Name = "Alex Motors", Phone = "0111111111", Address = "Alex" }
                );
            }

            await context.SaveChangesAsync();

            if (!await context.Cars.AnyAsync())
            {
                context.Cars.AddRange(
                    new Car { Make = "Toyota", Model = "RAV4", Price = 250000, Year = 2021, DealerId = 1, CarTypeId = 1 },
                    new Car { Make = "Hyundai", Model = "Elantra", Price = 180000, Year = 2020, DealerId = 2, CarTypeId = 2 }
                );
            }

            await context.SaveChangesAsync();
        }
    }
}
