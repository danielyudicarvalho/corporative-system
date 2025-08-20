namespace Domain.Logic.Services.RecuperacaoCredito
{
    using Commons.Util;
    using ConstantTypes.Administracao;
    using Entities.Autenticacao;
    using Entities.Poco.Processo.Administrativo;
    using Entities.RecuperacaoCredito;
    using System.Transactions;

    public partial class RecuperacaoCreditoService
    {
        public RecuperacaoCredito EncaminharParaDividaAtiva(int recuperacaoCreditoID, UsuarioLogado usuarioLogado)
        {
            var recuperacaoCredito = ObterPorID(recuperacaoCreditoID);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            using (var scope = new TransactionScope())
            {
                TramitarProcessoAdmParaDividaAtiva(recuperacaoCredito, usuarioLogado);
                if (recuperacaoCredito.EhValido) recuperacaoCredito.EncaminharParaDividaAtiva(usuarioLogado.UsuarioID);

                if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

                if (_repository.Atualizar(recuperacaoCredito))
                {
                    recuperacaoCredito.AdicionarMensagem("A situação da recuperação de crédito foi atualizada para encaminhar para dívida ativa!", ETipoMensagem.SUCESSO);
                    scope.Complete();
                }
                else
                    recuperacaoCredito.AdicionarQuebraDeRegra("Não foi possível atualizar a situação da recuperação de crédito!");

                return recuperacaoCredito;
            }
        }

        public RecuperacaoCredito AtivarAposEncaminharParaDividaAtiva(int recuperacaoCreditoID, UsuarioLogado usuarioLogado)
        {
            var recuperacaoCredito = ObterPorID(recuperacaoCreditoID);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            recuperacaoCredito.AtivarAposEncaminharParaDividaAtiva(usuarioLogado.UsuarioID);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            recuperacaoCredito.EhValido = _repository.Atualizar(recuperacaoCredito);
            recuperacaoCredito.AdicionarMensagem(recuperacaoCredito.EhValido ? "A situação da recuperação de crédito foi atualizada para ativa!" : "Não foi possível atualizar a situação da recuperação de crédito!", recuperacaoCredito.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return recuperacaoCredito;
        }

        private void TramitarProcessoAdmParaDividaAtiva(RecuperacaoCredito recuperacaoCredito, UsuarioLogado usuarioLogado)
        {
            if (recuperacaoCredito.ProcessoAdministrativo.AreaAtualID == (int)EArea.ÁREA_DE_DÍVIDA_ATIVA) return;

            var tramite = _tramitarProcessoAdmService.Tramitar(new ProcessoAdmTramitar(EArea.ÁREA_DE_DÍVIDA_ATIVA, recuperacaoCredito.ProcessoAdministrativoID ?? 0), usuarioLogado);
            if (tramite.EhValido) return;

            recuperacaoCredito.AdicionarMensagens(tramite.ObterMensagens());
            recuperacaoCredito.EhValido = false;
        }
    }
}