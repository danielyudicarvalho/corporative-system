using Domain.Logic.Entities.Eleicao;
using Domain.Logic.Interfaces.Repository.Architecture;

namespace Domain.Logic.Interfaces.Repository.Modules.Eleicao
{
    public interface ICadernoVotacaoRepository : IBaseRepositorio<CadernoVotacao>
    {
        bool ExisteCadernoParaOExercicio(int exercicio);
        CadernoVotacao ObterPorExercicioEProfissionalID(int exercicio, int profissionalID);
    }
}
