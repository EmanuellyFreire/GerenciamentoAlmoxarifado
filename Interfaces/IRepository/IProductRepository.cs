using GerenciamentoAlmoxarifado.DTOs.Filters;
using GerenciamentoAlmoxarifado.Entities;

namespace GerenciamentoAlmoxarifado.Bussiness.Interfaces.IRepository
{
    public interface IProductRepository
    {
        public Product FindById(Guid Id);
        public Product FindBySku(string sku);
        public void SaveProduct(Product product);
        public List<Product> GetProducts();
        public Paginator<Product> Paginate(FilterBase filter);
    }
}
