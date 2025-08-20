using Domain.Logic.Entities.Atendimento;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.IAtendimento;

namespace Repository.Logic.Modules.Atendimento
{
    public class SolicitacaoItemRegistroRepository : RepositorioGenerico<SolicitacaoItemRegistro, AtendimentoContext>, ISolicitacaoItemRegistroRepository
    {
    }
}
