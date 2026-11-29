namespace ECommerceApi.DTOs.Product;

            public class ReadProductDto
            {
                public int Id { get; set; }
public string Name { get; set; } = string.Empty;
public decimal Price { get; set; }
public int CategoryId { get; set; }
            }
