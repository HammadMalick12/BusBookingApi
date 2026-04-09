using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Services
{

    public interface IPricingService
    {
        Task<decimal> CalculateBasePriceAsync(string fromCity, string toCity, int passengers);
        decimal CalculateSuitcasePrice(int smallSuitcases, int largeSuitcases);
        decimal ApplyDiscounts(decimal totalPrice, int passengers, DateTime travelDate);
    }

}
