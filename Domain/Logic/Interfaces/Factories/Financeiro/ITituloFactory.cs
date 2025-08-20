using Domain.Logic.ConstantTypes.Financeiro;
using Domain.Logic.Entities.Financeiro;

namespace Domain.Logic.Interfaces.Factories.Financeiro
{
    public interface ITituloFactory
    {
        Titulo GerarTituloAtivo(ETipoCriterioCobranca tipoCriterioCobranca);
    }
}
