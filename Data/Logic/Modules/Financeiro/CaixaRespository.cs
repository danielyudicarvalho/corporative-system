namespace Data.Logic.Modules.Financeiro
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro;

    public class CaixaRepository : BaseRepositorio<Caixa, ECreaContext>, ICaixaRepository
    {
        public Caixa ObterCaixaAtivoBoleto()
        {
            return ObterUltimo(x => x.GeraBoleto && x.SituacaoValorID == ESituacao.ATIVO);
        }
    }
}