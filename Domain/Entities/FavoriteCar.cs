using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class FavoriteCar
    {
        public int UserId { get; set; }
        public AppUser User { get; set; } = null!;

        public int CarId { get; set; }
        public Car Car { get; set; } = null!;
    }
}
