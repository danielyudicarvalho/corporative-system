using Domain.Logic.Entities.Financeiro.Boleto;

namespace Repository.Logic.Modules.IFinanceiro
{
    using Domain.Logic.Interfaces.Repository.Architecture;
    public interface IBoletoRepository : IBaseRepositorio<Boleto>
    {
        long RetornaSequenciaNossoNumero();
    }
}