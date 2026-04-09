using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Trip
    {
        public Guid Id { get; private set; }
        public string FromCity { get; private set; }
        public string ToCity { get; private set; }
        public decimal Distance { get; private set; }

        private Trip() { }

        public Trip(string fromCity, string toCity, decimal distance)
        {
            Id = Guid.NewGuid();
            FromCity = fromCity;
            ToCity = toCity;
            Distance = distance;
        }
    }

}
