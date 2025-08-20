namespace Domain.Logic.Entities.RecuperacaoCredito
{
    using ConstantTypes;

    public partial class RecuperacaoCredito
    {
        public void AtualizarSituacao(int usuarioID)
        {
            if (SituacaoValorID != ESituacaoRecuperacaoCredito.AGUARDANDO_ASSINATURA || !ProcessoAdmDocumento.FoiAssinadoPorTodosUsuarios()) return;

            AtribuirSituacao(ESituacaoRecuperacaoCredito.ATIVA, usuarioID);
            if (!EhValido) return;

            AtribuirSituacaoPagamento(ESituacaoPagamentoRecuperacaoCredito.EM_PAGAMENTO);

            if (TipoDividaRecuperacaoCreditoValorID == ETipoDividaRecuperacaoCredito.Anuidade)
                AtualizarSituacaoAnuidade(usuarioID);
        }

        private void AtualizarSituacaoAnuidade(int usuarioID)
        {
            foreach (var anuidade in AnuidadesAtivas)
            {
                if (anuidade.AnuidadeProfissional != null)
                {
                    anuidade.AnuidadeProfissional.AtribuirSituacaoEmRecuperacaoCreditoCancelandoTituloFinanceiro(usuarioID);
                    if (anuidade.AnuidadeProfissional.EhValido) continue;

                    AdicionarMensagens(anuidade.AnuidadeProfissional.ObterMensagens());
                    EhValido = false;
                }
                else
                {
                    anuidade.AnuidadeEmpresa.AtribuirSituacaoEmRecuperacaoCreditoCancelandoTituloFinanceiro(usuarioID);
                    if (anuidade.AnuidadeEmpresa.EhValido) continue;

                    AdicionarMensagens(anuidade.AnuidadeEmpresa.ObterMensagens());
                    EhValido = false;
                }
            }
        }
    }
}