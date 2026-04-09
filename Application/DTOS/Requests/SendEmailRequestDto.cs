using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOS.Requests
{
    public class SendEmailRequestDto
    {
        public Guid BookingId { get; set; }
        public string Email { get; set; } = string.Empty;
    }

}
