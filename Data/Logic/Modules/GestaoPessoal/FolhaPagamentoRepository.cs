using Data.Architecture;
using Data.Logic.Context;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.GestaoPessoal;
using Domain.Logic.Interfaces.Repository.Modules.GestaoPessoal;

namespace Data.Logic.Modules.GestaoPessoal
{
    public class FolhaPagamentoRepository : BaseRepositorio<FolhaPagamento,ECreaContext>, IFolhaPagamentoRepository
    {
        public bool ExisteFolhaPagamentoComCodigo(int codigo)
        {
            return Existe(x => x.Codigo == codigo && x.SituacaoValorID != ESituacaoFolhaPagamento.CANCELADO);
        }
        public bool ExisteFolhaPagamentoAtivaComCodigo(int codigo)
        {
            return Existe(x => x.Codigo == codigo && x.SituacaoValorID == ESituacaoFolhaPagamento.ATIVO);
        }
    }
}
