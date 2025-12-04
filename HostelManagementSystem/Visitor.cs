using System;

namespace HostelManagementSystem.Models
{
    public class Visitor
    {
        public int VisitorId { get; set; }
        public string Name { get; set; }
        public int StudentId { get; set; }
        public DateTime VisitDate { get; set; }
        public string Purpose { get; set; }
    }
}
