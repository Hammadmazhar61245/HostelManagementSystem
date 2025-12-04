namespace HostelManagementSystem.Models
{
    public class Room
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; }
        public string Type { get; set; } // Single, Double
        public int Capacity { get; set; }
        public string Status { get; set; } // Available, Occupied
        public int? HostelId { get; set; } // optional, if multiple hostels exist
    }
}
