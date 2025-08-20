namespace Domain.Logic.Services.Processo.AutoInfracao
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Processo.AutoInfracao;
    using Entities.Processo.AutoInfracao.Julgamento;
    using System.Linq;
    using System.Transactions;

    public partial class ProcessoAutoInfracaoService
    {
        public ProcessoAutoInfracao Distribuir(int processoAutoInfracaoID, ProcessoAIJulgamentoRelator relator, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            var profissionalRelator = _profissionalSistemaRepository.ObterPorID(relator.RelatorPessoaID);
            ValidarRelator(processoAutoInfracao, profissionalRelator);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            using (var scope = new TransactionScope())
            {
                if (!processoAutoInfracao.ProcessoAdministrativo.UsuarioRecebimentoAtualID.HasValue)
                {
                    processoAutoInfracao = ReceberProcessoAdministrativo(processoAutoInfracao, usuarioLogado);
                    if (!processoAutoInfracao.EhValido) return processoAutoInfracao;
                }

                processoAutoInfracao.Distribuir(relator.ProcessoAIJulgamentoID, relator.RelatorPessoaID, usuarioLogado.UsuarioID);
                if (processoAutoInfracao.EhValido) processoAutoInfracao.EhValido = _repository.Atualizar(processoAutoInfracao);

                if (processoAutoInfracao.EhValido)
                {
                    var processoAdm = _atiAtribuirProcessoAdmService.Atribuir(processoAutoInfracao.ProcessoAdministrativoID, profissionalRelator.Usuarios.First().UsuarioID, usuarioLogado);
                    if (!processoAdm.EhValido)
                    {
                        processoAutoInfracao.AdicionarMensagens(processoAdm.ObterMensagens());
                        processoAutoInfracao.EhValido = false;
                    }
                }

                if (processoAutoInfracao.EhValido)
                {
                    processoAutoInfracao.AdicionarMensagem("Processo de auto de infração distribuido com sucesso!", ETipoMensagem.SUCESSO);
                    EnviarEmailComNotificacao("Relatar Processo de Auto de Infração", processoAutoInfracao.ProcessoAdministrativo.NumeroProtocoloFormatado, "Aguarda seu relato.", profissionalRelator.Usuarios.First().UsuarioID, usuarioLogado);
                    scope.Complete();
                }
                else
                {
                    processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível distribuir o processo de auto de infração!");
                    processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                    scope.Dispose();
                }
            }

            return processoAutoInfracao;
        }
        private void ValidarRelator(ProcessoAutoInfracao processoAutoInfracao, ProfissionalSistema profissionalRelator)
        {
            if (profissionalRelator == null)
            {
                processoAutoInfracao.AdicionarQuebraDeRegra("Relator não encontrado!");
                return;
            }
            //Na distribuição em loto o estado valido precisa ser reinicializado.
            profissionalRelator.LimparMensagensEAtribuirEstadoValidoParaVerdadeiro();

            if (!profissionalRelator.PessoasAreasValidas.Any(x=>x.AreaID == processoAutoInfracao.ProcessoAdministrativo.AreaAtualID))
                processoAutoInfracao.AdicionarQuebraDeRegra($"O processo nº{processoAutoInfracao.ProcessoAdministrativo.NumeroProtocoloFormatado} encontrasse na área {processoAutoInfracao.ProcessoAdministrativo.AreaAtual?.Descricao} e o relator {profissionalRelator.Nome} não está vinculado a esta área!");

            //profissionalRelator.VerificaSeEstaVinculadaAArea(processoAutoInfracao.ProcessoAdministrativo.AreaAtual);

            profissionalRelator.VerificaEhSeConselheiroOuSuplentEPodeRelatarProcessoAI();

            if (profissionalRelator.EhValido) return;

            processoAutoInfracao.AdicionarQuebrasDeRegra(profissionalRelator.ObterMensagens());
            
        }
    }
}