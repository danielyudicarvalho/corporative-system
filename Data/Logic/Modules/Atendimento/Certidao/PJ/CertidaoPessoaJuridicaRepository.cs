using System;
using Data.Architecture;
using Data.Logic.Context;
using Domain.Logic.Entities.Atendimento.Certidao.PJ;
using Domain.Logic.Interfaces.Repository.Modules.Atendimento.Certidao.PJ;

namespace Data.Logic.Modules.Atendimento.Certidao.PJ
{
    public class CertidaoPessoaJuridicaRepository : BaseRepositorio<CertidaoPessoaJuridica,ECreaContext>, ICertidaoPessoaJuridicaRepository
    {
        public CertidaoPessoaJuridica ObterPorChave(string id)
        {
            Guid guid = new Guid(id);
            return Obter(x => x.Numero == guid);
        }
    }
}
