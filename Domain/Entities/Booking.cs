using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Booking
    {
        public Guid Id { get; private set; }
        public string FromCity { get; private set; }
        public string ToCity { get; private set; }
        public DateTime TravelDate { get; private set; }
        public DateTime? ReturnDate { get; private set; }
        public int Passengers { get; private set; }
        public TripType TripType { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public string Telephone { get; private set; }
        public string Email { get; private set; }
        public int SmallSuitcases { get; private set; }
        public int LargeSuitcases { get; private set; }
        public string? AdditionalInformation { get; private set; }
        //Remove the Total Price
        public DateTime CreatedAt { get; private set; }

        private Booking() { }

        public Booking(
            string fromCity,
            string toCity,
            DateTime travelDate,
            DateTime? returnDate,
            int passengers,
            TripType tripType,
            string firstName,
            string lastName,
            string telephone,
            string email,
            int smallSuitcases,
            int largeSuitcases,
            string? additionalInformation)
        {
            Id = Guid.NewGuid();
            FromCity = fromCity;
            ToCity = toCity;
            TravelDate = travelDate;
            ReturnDate = returnDate;
            Passengers = passengers;
            TripType = tripType;
            FirstName = firstName;
            LastName = lastName;
            Telephone = telephone;
            Email = email;
            SmallSuitcases = smallSuitcases;
            LargeSuitcases = largeSuitcases;
            AdditionalInformation = additionalInformation;
            //TotalPrice = totalPrice;  // Removed
            CreatedAt = DateTime.UtcNow;
        }
    }
}