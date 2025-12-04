using System;

namespace HostelManagementSystem.Models
{
    public class Booking
    {
        public int BookingId { get; set; }
        public int StudentId { get; set; }
        public int RoomId { get; set; }
        public DateTime BookingDate { get; set; }
    }
}
