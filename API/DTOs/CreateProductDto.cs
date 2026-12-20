

using System.ComponentModel.DataAnnotations;

namespace API.DTOs
{
    public class CreateProductDto
    {
       [Required]
       public  string Name { get; set; }=string.Empty;

       
       public  string Description { get; set; }=string.Empty;

       [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
       public decimal Price { get; set; }
       [Required]
       public  string PictureUrl { get; set; }=string.Empty;
       [Required]
       public  string Type { get; set; }=string.Empty;
       [Required]           
       public  string Brand { get; set; }=string.Empty;

       [Range(0, int.MaxValue, ErrorMessage = "Quantity in stock must be greater than or equal to zero.")]
       public int QuantityInStock { get; set; }
    }
}

//DTOs are used to transfer data between the client and server. They are often used to encapsulate the data that is sent in a request or returned in a response. In this case, the CreateProductDto class is used to represent the data needed to create a new product. It includes properties for the product's name, description, price, picture URL, type, brand, and quantity in stock. The [Required] attribute is used to indicate that certain properties must have a value, while the [Range] attribute is used to enforce constraints on numeric properties.
// we used this dTO in the buggy controller to demonstrate validation errors. When a request is made to the GetValidationError endpoint with invalid data, the model binding process will validate the incoming data against the CreateProductDto class. If any validation errors occur, they will be returned in the response, indicating which properties were missing or invalid. This helps ensure that the data being sent to the server meets the required criteria before processing it further.