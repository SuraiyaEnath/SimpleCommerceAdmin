using SimpleCommerceAdmin.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleCommerceAdmin.DAL.Repositories
{
    public class ProductRepository(SimpleCommerceDbContext dbContext)
    : GenericRepository<Product>(dbContext), IProductRepository
    {
    }
}
