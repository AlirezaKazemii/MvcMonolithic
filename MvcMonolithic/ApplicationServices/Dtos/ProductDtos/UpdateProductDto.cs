using System.ComponentModel.DataAnnotations;

namespace MvcMonolithic.ApplicationServices.Dtos.ProductDtos
{
    public class UpdateProductDto
    {
        public Guid Id { get; set; }
        [Required]
        public string ProductName { get; set; }
        [Required]
        public string ProductDescription { get; set; }
        [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true)]
        public decimal UnitPrice { get; set; }
        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
