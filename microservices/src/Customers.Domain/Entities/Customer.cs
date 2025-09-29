using System.ComponentModel.DataAnnotations;

namespace Customers.Domain.Entities
{
    public class Customer
    {
        public Guid Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public required string Name { get; set; }
        
        [Required]
        [MaxLength(255)]
        [EmailAddress]
        public required string Email { get; set; }
        
        [Required]
        [MaxLength(500)]
        public required string Address { get; set; }
        
        public DateTime RegistrationDate { get; set; }
        
        public Customer()
        {
            Id = Guid.NewGuid();
            RegistrationDate = DateTime.UtcNow;
        }
        
      
        public Customer(string name, string email, string address)
        {
            Id = Guid.NewGuid();
            Name = name;
            Email = email;
            Address = address;
            RegistrationDate = DateTime.UtcNow;
        }
    }
}