namespace HostelManagementSystem.Models
{
    public class Staff
    {
        public int StaffId { get; set; }
        public string Name { get; set; }
        public string Role { get; set; } // Admin, Warden, Accountant
        public string Contact { get; set; }
    }
}
