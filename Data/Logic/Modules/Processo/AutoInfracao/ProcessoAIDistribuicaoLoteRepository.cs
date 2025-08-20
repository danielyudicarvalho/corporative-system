namespace Data.Logic.Modules.Processo.AutoInfracao
{
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Processo.AutoInfracao.Distribuicao;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    public class ProcessoAIDistribuicaoLoteRepository : BaseRepositorio<ProcessoAIDistribuicaoLote, ECreaContext>, IProcessoAIDistribuicaoLoteRepository
    {
        public bool ExisteDistribuicaoAguardandoProcessamento(ETipoDistribuicao tipoDistribuicao,
            int instanciaJulgadoraID,
            ENivelInstanciaProcesso nivelInstancia, ESituacaoProcessoAutoInfracao situacaoProcessoAI,
            int? conselheiroPessoaID, int usuarioCadastroID)
        {
            return Existe(x => x.TipoDistribuicaoValorID == tipoDistribuicao &&
                                x.NivelInstanciaValorID == nivelInstancia &&
                               x.ProcessoAIInstanciaJulgadoraID == instanciaJulgadoraID &&
                               x.SituacaoProcessoAIValorID == situacaoProcessoAI
                               && x.ProfissionalPessoaID == conselheiroPessoaID
                               && x.UsuarioCadastroID != usuarioCadastroID
                               && x.SituacaoValorID == ESituacaoProcessoAIDistribuicaoLote.AGUARDANDO_PROCESSAMENTO);
        }
    }
}
