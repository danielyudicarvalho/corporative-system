namespace Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao
{
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;
    using Domain.Logic.Entities.Processo.AutoInfracao.Distribuicao;
    using Architecture;
    public interface IProcessoAIDistribuicaoLoteRepository : IBaseRepositorio<ProcessoAIDistribuicaoLote>
    {
        bool ExisteDistribuicaoAguardandoProcessamento(ETipoDistribuicao tipoDistribuicao,int instanciaJulgadoraID, ENivelInstanciaProcesso nivelInstancia, ESituacaoProcessoAutoInfracao situacaoProcessoAI, int? conselheiroPessoaID,  int usuarioCadastroID);
    }
}
