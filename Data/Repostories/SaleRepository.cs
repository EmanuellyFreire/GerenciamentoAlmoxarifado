using GerenciamentoAlmoxarifado.Bussiness.Interfaces.IRepository;
using GerenciamentoAlmoxarifado.Data.Context;
using GerenciamentoAlmoxarifado.Entities;

namespace GerenciamentoAlmoxarifado.Data.Repostories
{
    public class SaleRepository : ISaleRepository
    {
        private readonly BaseContext _db;

        public SaleRepository(BaseContext baseContext)
        {
            _db = baseContext;
        }
        public void Save(Sale sale)
        {
            _db.Sales.Add(sale);
            _db.SaveChanges();
        }
    }
}
