using System.ComponentModel.DataAnnotations;

namespace Products.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; set; }
        
        [Required]
        [MaxLength(200)]
        public required string Name { get; set; }
        
        [Required]
        [MaxLength(1000)]
        public required string Description { get; set; }
        
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor que 0")]
        public decimal Price { get; set; }
        
        [Range(0, int.MaxValue, ErrorMessage = "La cantidad en stock no puede ser negativa")]
        public int StockQuantity { get; set; }
        
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        
     
        public Product()
        {
            Id = Guid.NewGuid();
            CreatedDate = DateTime.UtcNow;
        }
        
      
        public Product(string name, string description, decimal price, int stockQuantity)
        {
            Id = Guid.NewGuid();
            Name = name;
            Description = description;
            Price = price;
            StockQuantity = stockQuantity;
            CreatedDate = DateTime.UtcNow;
        }
        
        public void UpdateStock(int quantityChange)
        {
            var newStock = StockQuantity + quantityChange;
            
            if (newStock < 0)
                throw new InvalidOperationException($"No hay suficiente stock disponible. Stock actual: {StockQuantity}, cambio solicitado: {quantityChange}");
                
            StockQuantity = newStock;
            UpdatedDate = DateTime.UtcNow;
        }
        
        public void SetStock(int newStock)
        {
            if (newStock < 0)
                throw new InvalidOperationException("El stock no puede ser negativo");
                
            StockQuantity = newStock;
            UpdatedDate = DateTime.UtcNow;
        }
        
        public void UpdateProduct(string name, string description, decimal price, int stockQuantity)
        {
            Name = name;
            Description = description;
            Price = price;
            StockQuantity = stockQuantity;
            UpdatedDate = DateTime.UtcNow;
        }
    }
}