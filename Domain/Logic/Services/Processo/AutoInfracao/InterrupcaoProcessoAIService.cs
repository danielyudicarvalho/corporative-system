namespace Domain.Logic.Services.Processo.AutoInfracao
{
    using Entities.Autenticacao;
    using Entities.Processo.AutoInfracao;
    public partial class ProcessoAutoInfracaoService
    {
        public ProcessoAutoInfracao Interromper(int processoAutoInfracaoID, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            
            processoAutoInfracao.Interromper(usuarioLogado.UsuarioID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            if (_repository.Atualizar(processoAutoInfracao))
                processoAutoInfracao.AdicionarMensagemDeSucesso("Processo interrompido com sucesso!");
            else
                processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível interromper o processo AI!");

            return processoAutoInfracao;
        }
        
        public ProcessoAutoInfracao RemoverImpedimento(int processoAutoInfracaoID, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;


            processoAutoInfracao.RemoverImpedimento(usuarioLogado.UsuarioID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            if (_repository.Atualizar(processoAutoInfracao))
                processoAutoInfracao.AdicionarMensagemDeSucesso("Impedimento removido com sucesso!");
            else
                processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível remover o impedimento do processo AI!");

            return processoAutoInfracao;
        }
    }
}