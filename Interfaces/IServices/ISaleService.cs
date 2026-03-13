using GerenciamentoAlmoxarifado.Bussiness.Dtos;

namespace GerenciamentoAlmoxarifado.Bussiness.Interfaces.IServices
{
    public interface ISaleService
    {
        public void Create(CreateSaleDto saleDto);
    }
}
