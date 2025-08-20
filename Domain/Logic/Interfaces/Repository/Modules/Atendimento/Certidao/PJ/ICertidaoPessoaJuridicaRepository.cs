using Domain.Logic.Entities.Atendimento.Certidao.PJ;
using Domain.Logic.Interfaces.Repository.Architecture;

namespace Domain.Logic.Interfaces.Repository.Modules.Atendimento.Certidao.PJ
{
    public interface ICertidaoPessoaJuridicaRepository : IBaseRepositorio<CertidaoPessoaJuridica>
    {
        CertidaoPessoaJuridica ObterPorChave(string id);
    }
}
