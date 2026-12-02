using System;
using System.Collections.Generic;

namespace UniRide.Controllers
{
    public class Ride
    {
        public int Id { get; set; }
        public string DriverName { get; set; }
        public string Pickup { get; set; }
        public string Destination { get; set; }
        public int AvailableSeats { get; set; }
        public decimal TotalFare { get; set; }
    }

    public class RideController
    {
        private static List<Ride> rides = new List<Ride>();

        public void AddRide(Ride ride)
        {
            ride.Id = rides.Count + 1;
            rides.Add(ride);
            Console.WriteLine("Ride posted successfully: " + ride.Pickup + " to " + ride.Destination);
        }

        public List<Ride> GetAllRides()
        {
            return rides;
        }
    }
}
