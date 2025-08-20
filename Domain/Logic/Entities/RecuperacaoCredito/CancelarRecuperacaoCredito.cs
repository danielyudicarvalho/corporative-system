namespace Domain.Logic.Entities.RecuperacaoCredito
{
    using Commons.Util;
    using ConstantTypes;
    using System.Collections.Generic;

    public partial class RecuperacaoCredito
    {
        public bool PodeCancelar()
        {
            if (!EhValido) return false;
            var mensagensAnteriores = new List<Mensagem>(ObterMensagens());

            VerificaSePodeCancelar();
            if (EhValido) return true;

            EhValido = true;
            LimparMensagem();
            AdicionarMensagens(mensagensAnteriores);
            return false;
        }

        public void Cancelar(int usuarioID)
        {
            VerificaSePodeCancelar();
            if (!EhValido) return;

            CancelarParcelasAtivas(usuarioID);
            if (!EhValido) return;

            CancelarDividasAtivas(usuarioID);
            if (!EhValido) return;

            CancelarTituloFinanceiro(usuarioID);
            if (!EhValido) return;

            CancelarAnuidadesAtivandoAnuidadeProfissionalOuAnuidadeEmpresa(usuarioID);
            if (!EhValido) return;

            AtribuirSituacao(ESituacaoRecuperacaoCredito.CANCELADA, usuarioID);
        }

        private void VerificaSePodeCancelar()
        {
            if (SituacaoValorID == ESituacaoRecuperacaoCredito.CANCELADA)
            {
                AdicionarQuebraDeRegra("A recuperação de crédito já foi cancelada!");
                return;
            }

            if (ExisteParcelamentoComBaixaManual)
            {
                AdicionarQuebraDeRegra("Não é possível cancelar recuperação de crédito com pagamento por baixa manual!");
                return;
            }

            if (!TituloID.HasValue || !Titulo.PossuiPagamentoComBaixaAutomatica()) return;

            AdicionarQuebraDeRegra("Não é permitido cancelar uma recuperação de crédito com pagamento realizado!");
        }
        private void CancelarDividasAtivas(int usuarioID)
        {
            if (TipoDividaRecuperacaoCreditoValorID != ETipoDividaRecuperacaoCredito.Dívida_Ativa) return;

            foreach (var dividaAtiva in DividasAtivasValidas)
            {
                dividaAtiva.Cancelar(usuarioID);
                if (dividaAtiva.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(dividaAtiva.ObterMensagens());
            }
        }
        private void CancelarParcelasAtivas(int usuarioID)
        {
            foreach (var parcela in ParcelasAtivas)
            {
                parcela.Cancelar(usuarioID);
                if (parcela.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(parcela.ObterMensagens());
            }
        }
        private void CancelarTituloFinanceiro(int usuarioID)
        {
            if (!TituloID.HasValue) return;

            Titulo.Cancelar(usuarioID);
            if (Titulo.EhValido) return;

            EhValido = false;
            AdicionarMensagens(Titulo.ObterMensagens());
        }
        private void CancelarAnuidadesAtivandoAnuidadeProfissionalOuAnuidadeEmpresa(int usuarioID)
        {
            if (TipoDividaRecuperacaoCreditoValorID != ETipoDividaRecuperacaoCredito.Anuidade) return;

            foreach (var anuidade in AnuidadesAtivas)
            {
                anuidade.CancelarAtivandoAnuidadeProfissionalOuAnuidadeEmpresa(usuarioID);
                if (anuidade.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(anuidade.ObterMensagens());
            }
        }
    }
}