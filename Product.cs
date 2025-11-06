using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// Added these 'using' statements for Data Annotations
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MIP_Labor_2
{
    // Changed 'internal' to 'public' so the DbContext can access it
    public class Product
    {
        [Key] // Marks this as the primary key (Unique identifier)
        public int Id { get; set; }

        [Required] // Ensures the name is not null
        [MaxLength(30)] // Name (max. 30 characters)
        public string Name { get; set; }

        [MaxLength(500)] // Product description (max. 500 characters)
        public string Description { get; set; }

        // Date of entry into the store
        public DateTime EntryDate { get; set; }

        // Expiration date
        public DateTime ExpirationDate { get; set; }

        // Quantity
        public int Quantity { get; set; }
    }
}