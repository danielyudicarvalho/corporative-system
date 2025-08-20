namespace Domain.Logic.Entities.Art
{
    using Cadastro.PF.Profissional;
    using ConstantTypes;
    using static System.DateTime;

    public partial class Art
    {
        public void Baixar(int usuarioID)
        {
            if (!(SituacaoValorID == ESituacaoART.ATIVA)) return;

            DataBaixa = Now;
            AtualizarSituacao(ESituacaoART.BAIXADA, usuarioID);
        }

        internal void BaixarPorSaldoVencidoRA(int usuarioID)
        {
            VerificaSePodeSerBaixadaPorSaldoRA();
            if (!EhValido) return;

            BaixarPorSaldoRA($"Saldo baixado pelo vencimento no dia <b>{DataValidadeSaldoRA:dd/MM/yyyy}</b> da ART Nº <b>{Numero}</b>.", true, usuarioID);
        }

        internal void BaixarPorGeracaoBlocoReceita(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoART.ATIVA);
            if (!EhValido) return;

            BaixarPorSaldoRA($"Saldo baixado pela emissão de bloco de receita da ART Nº <b>{Numero}</b>.", false, usuarioID);
        }

        private void BaixarPorSaldoRA(string descricao, bool expiracaoSaldoART, int usuarioID)
        {
            if (SaldoRA > 0)
            {
                var movimentoRA = new ProfissionalSistemaMovimentoRA(this, descricao, (SaldoRA ?? 0) * -1, expiracaoSaldoART, usuarioID);

                Profissional.AdicionarMovimentoReceitaAgronomica(movimentoRA);
                if (!Profissional.EhValido)
                {
                    AdicionarQuebrasDeRegra(Profissional.ObterMensagens());
                    return;
                }
            }

            Baixar(usuarioID);
            if (!EhValido) return;

            SaldoRA = 0;
            DataBaixaSaldoRA = Now;
            UsuarioBaixaSaldoRAID = usuarioID;
        }
        private void VerificaSePodeSerBaixadaPorSaldoRA()
        {
            VerificaSeEstaComSituacao(ESituacaoART.ATIVA);
            if (!EhValido) return;

            if (SaldoRA == 0 || DataValidadeSaldoRA < Today) return;

            AdicionarQuebraDeRegra($"A ART nº {Numero} possui saldo de RA e a data de validade do saldo não está vencida!");
        }
    }
}