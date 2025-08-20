using Data.Architecture;
using Data.Logic.Context;
using Domain.Logic.Entities.Eleicao;
using Domain.Logic.Interfaces.Repository.Modules.Eleicao;

namespace Data.Logic.Modules.Eleicao
{
    public class CadernoVotacaoRepository : BaseRepositorio<CadernoVotacao, ECreaContext> , ICadernoVotacaoRepository
    {
        public bool ExisteCadernoParaOExercicio(int exercicio)
        {
            return Existe(x => x.Ano == exercicio);
        }

        public CadernoVotacao ObterPorExercicioEProfissionalID(int exercicio, int profissionalID)
        {
            return Obter(x => x.ProfissionalSistemaID == profissionalID && x.Ano == exercicio);
        }
    }
}
