using GerenciamentoAlmoxarifado.Bussiness.Interfaces.IRepository;
using GerenciamentoAlmoxarifado.Bussiness.Interfaces.IServices;
using GerenciamentoAlmoxarifado.DTOs;
using GerenciamentoAlmoxarifado.DTOs.Filters;
using GerenciamentoAlmoxarifado.Entities;

namespace GerenciamentoAlmoxarifado.Services
{
    public class ProductService : IProductService
    {
        private IProductRepository _productRepository;
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public Product FindById(Guid Id)
        { 
            try 
            { 
                return _productRepository.FindById(Id); 
            } 
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        public void CreateProduct(CreateProductDTO productDto)
        {
            Product savedProduct = _productRepository.FindBySku(productDto.Sku);

            if (savedProduct != null)
            {
                throw new Exception("Produto já cadastrado.");
            }

            Product newProduct = new Product();
            newProduct.Sku = productDto.Sku;
            newProduct.Price = productDto.Price;
            newProduct.Description = productDto.Description;
            newProduct.Name = productDto.Name;

            _productRepository.SaveProduct(newProduct);
        }

        public void AddStock(Guid Id, int addStock)
        {
            Product product = _productRepository.FindById(Id); 

            if(addStock <= 0) {
                 throw new Exception("Quantidade a ser adicionada no estoque deve ser maior que 0.");
            }

            int stockAtual = product.Stock;
            product.Stock = stockAtual + addStock;


            _productRepository.SaveProduct(product);
        }

        public void RemoveStock(Guid Id, int removeStock)
        {
            Product product = _productRepository.FindById(Id); 

            int stockAtual = product.Stock;

             if(removeStock <= 0) {
                 throw new Exception("Quantidade a ser removida no estoque deve ser maior que 0.");
            }

            if ((stockAtual - removeStock) < 0)
            {
                throw new Exception("Sem estoque suficiente.");
            }

            product.Stock = stockAtual - removeStock;


            _productRepository.SaveProduct(product);
        }

        public Paginator<string> GetProducts(ProductFilter filter)
        {
            Paginator<Product> paginator = _productRepository.Paginate(filter);

            List<string> result = new List<string>();

            foreach (Product product in paginator.Items)
            {
                result.Add(product.Name);
            }

            return new Paginator<string>(result, paginator.PageSize, paginator.PageOffset);
        }
    }
}
