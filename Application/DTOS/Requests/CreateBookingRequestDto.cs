using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOS.Requests
{
    public class CreateBookingRequestDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int SmallSuitcases { get; set; }
        public int LargeSuitcases { get; set; }
        public string? AdditionalInformation { get; set; }
    }

}
