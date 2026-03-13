using GerenciamentoAlmoxarifado.DTOs;
using GerenciamentoAlmoxarifado.DTOs.Filters;
using GerenciamentoAlmoxarifado.Entities;

namespace GerenciamentoAlmoxarifado.Bussiness.Interfaces.IServices
{
    public interface IProductService
    {
        public Product FindById(Guid Id);
        public Paginator<string> GetProducts(FilterBase filter);
        public void CreateProduct(CreateProductDTO newProduct);
    }
}
