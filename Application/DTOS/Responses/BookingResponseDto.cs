using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOS.Responses
{

    public class BookingResponseDto
    {
        public Guid Id { get; set; }
        public string FromCity { get; set; } = string.Empty;
        public string ToCity { get; set; } = string.Empty;
        public DateTime TravelDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public int Passengers { get; set; }
        public string TripType { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int SmallSuitcases { get; set; }
        public int LargeSuitcases { get; set; }
        public string? AdditionalInformation { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}
