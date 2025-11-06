using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// Added this 'using' statement to get the DbContext class
using System.Data.Entity;

namespace MIP_Labor_2
{
    // Changed 'internal' to 'public' and made it inherit from 'DbContext'
    public class StoreContext : DbContext
    {
        // This 'DbSet' property tells Entity Framework that we
        // want a table based on our 'Product' class.
        // By default, the table will be named 'Products'.
        public DbSet<Product> Products { get; set; }
    }
}