using Data.Architecture;
using Data.Logic.Context;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Cadastro.Correios;
using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Correios;

namespace Data.Logic.Modules.Cadastro.Correios
{
    public class ConvenioCorreiosRepository : BaseRepositorio<ConvenioCorreios,ECreaContext>, IConvenioCorreiosRepository
    {
        public ConvenioCorreios ObterConvenioAtivo()
        {
            return ObterUltimo(x => x.SituacaoValorID == ESituacao.ATIVO);
        }
    }
}
