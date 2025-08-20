using Domain.Logic.Entities.Financeiro;

namespace Domain.Logic.Interfaces.Factories.Financeiro
{
    public interface ICaixaFactory
    {
        Caixa CaixaBoleto { get; }
    }
}