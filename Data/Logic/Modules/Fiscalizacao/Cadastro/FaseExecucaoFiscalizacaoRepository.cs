using System.Linq;
using Data.Architecture;
using Data.Logic.Context;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Fiscalizacao.Cadastro;
using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Cadastro;

namespace Data.Logic.Modules.Fiscalizacao.Cadastro
{
    public class FaseExecucaoFiscalizacaoRepository :  BaseRepositorio<FaseExecucaoFiscalizacao,ECreaContext>, IFaseExecucaoFiscalizacaoRepository
    {
        public IQueryable<FaseExecucaoFiscalizacao> ObterAtivos()
        {
            return ObterSomente(f => f.SituacaoValorID == ESituacaoFaseExecucaoFiscalizada.ATIVO);
        }
    }
}
