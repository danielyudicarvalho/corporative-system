namespace Domain.Logic.Services.Processo.AutoInfracao
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Processo.AutoInfracao;
    using System.Linq;
    using System.Transactions;
    public partial class ProcessoAutoInfracaoService
    {
        public ProcessoAutoInfracao DistribuirInstrucaoTecnica(int processoAutoInfracaoID, int processoAIJulgamentoID, int analistaTecnicoPessoaID, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            var analistaTecnico = _profissionalSistemaRepository.ObterPorID(analistaTecnicoPessoaID);

            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            using (var scope = new TransactionScope())
            {
                if (!processoAutoInfracao.ProcessoAdministrativo.UsuarioRecebimentoAtualID.HasValue)
                {
                    processoAutoInfracao = ReceberProcessoAdministrativo(processoAutoInfracao, usuarioLogado);
                    if (!processoAutoInfracao.EhValido) return processoAutoInfracao;
                }

                processoAutoInfracao.DistribuirInstrucaoTecnica(processoAIJulgamentoID, analistaTecnico, usuarioLogado.UsuarioID);
                if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

                if (!_repository.Atualizar(processoAutoInfracao))
                {
                    processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível distribuir o processo de auto de infração!");
                    return processoAutoInfracao;
                }

                var processoAdm = _atiAtribuirProcessoAdmService.Atribuir(processoAutoInfracao.ProcessoAdministrativoID, analistaTecnico.Usuarios.First().UsuarioID, usuarioLogado);
                if (!processoAdm.EhValido)
                    processoAutoInfracao.AdicionarQuebrasDeRegra(processoAdm.ObterMensagens());

                if (processoAutoInfracao.EhValido)
                {
                    processoAutoInfracao.AdicionarMensagem("Processo de auto de infração distribuído com sucesso!", ETipoMensagem.SUCESSO);
                    scope.Complete();
                }

            }

            return processoAutoInfracao;
        }
    }
}