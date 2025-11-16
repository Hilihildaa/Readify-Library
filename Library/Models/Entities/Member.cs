using System;
using System.Collections.Generic;

namespace Library.Models.Entities
{
    public class Member
    {
        public int Id { get; set; }  
        public string Name { get; set; } = string.Empty;  
        public string Email { get; set; } = string.Empty;  
        public string PhoneNumber { get; set; } = string.Empty;  
        public DateTime JoinDate { get; set; } = DateTime.Now;
        
        public ICollection<Borrow> Borrows { get; set; } = new List<Borrow>();
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
        public ICollection<Penalty> Penalties { get; set; } = new List<Penalty>();
    }
}