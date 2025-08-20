using Domain.Logic.Entities.Atendimento.Certidao.PJ;
using Repository.Architecture;
using Repository.Logic.Context;
using Repository.Logic.Modules.IAtendimento;

namespace Repository.Logic.Modules.Atendimento
{
    public class CertidaoPessoaJuridicaRepository : RepositorioGenerico<CertidaoPessoaJuridica,AtendimentoContext>, ICertidaoPessoaJuridicaRepository
    {
    }
}
