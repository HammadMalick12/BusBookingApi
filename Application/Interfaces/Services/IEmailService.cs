using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Services
{
    public interface IEmailService
    {
        Task<bool> SendConfirmationEmailAsync(string toEmail, Guid bookingId, string customerName);
    }

}
