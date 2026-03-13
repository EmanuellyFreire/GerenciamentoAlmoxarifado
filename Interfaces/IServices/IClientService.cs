using GerenciamentoAlmoxarifado.DTOs.Filters;
using GerenciamentoAlmoxarifado.Entities;

namespace GerenciamentoAlmoxarifado.Bussiness.Interfaces.IServices
{
    public interface IClientService
    {
        public void SaveClient(Client dto);
        public Paginator<Client> Paginate(ClientFilter dto);
        public void Delete(Client dto);
        public Client FindById(Guid id);
    }
}
