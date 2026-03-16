using SimpleCommerceAdmin.DAL.Repositories;
using SimpleCommerceAdmin.Domain;

namespace SimpleCommerceAdmin.BLL.Services
{
    public class ProductService
    {
        private readonly IGenericRepository<Product> _repository;

        public ProductService(IGenericRepository<Product> repository)
        {
            _repository = repository;
        }

        public IEnumerable<Product> GetAll()
        {
            return _repository.GetAll();
        }

        public Product GetById(int id)
        {
            return _repository.GetById(id);
        }

        public void Create(Product product)
        {
            _repository.Insert(product);
            _repository.Save();
        }

        public void Update(Product product)
        {
            _repository.Update(product);
            _repository.Save();
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
            _repository.Save();
        }
    }
}