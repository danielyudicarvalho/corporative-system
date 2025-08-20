namespace Domain.Logic.Entities.RecuperacaoCredito
{
    using Anuidade;
    using ConstantTypes;
    using System.Linq;
    public partial class RecuperacaoCredito
    {
        internal void VerificaSePodeInserirAnuidadeAposQuitacao()
        {
            VerificaSeEstaComSituacaoDoPagamento(ESituacaoPagamentoRecuperacaoCredito.PAGO);
            VerificaSeDividaDoTipo(ETipoDividaRecuperacaoCredito.Anuidade);
            if (!EhValido) return;

            if (Titulo.AnuidadesProfissionalAtivas.Any() || Titulo.AnuidadesEmpresaAtivas.Any())
                AdicionarQuebraDeRegra("Anuidade já foi inserida!");
        }
        public void InserirAnuidadeAposQuitacao(int usuarioID)
        {
            VerificaSePodeInserirAnuidadeAposQuitacao();

            if (!EhValido) return;

            foreach (var recuperacaoCreditoAnuidade in AnuidadesAtivas)
            {
                if (recuperacaoCreditoAnuidade.AnuidadeProfissionalID.HasValue)
                    AdicionarAnuidadeProfissionalAposQuitacao(recuperacaoCreditoAnuidade, usuarioID);
                else
                    AdicionarAnuidadeEmpresaAposQuitacao(recuperacaoCreditoAnuidade,usuarioID);
            }
        }

        private void AdicionarAnuidadeProfissionalAposQuitacao(RecuperacaoCreditoAnuidade recuperacaoCreditoAnuidade,int usuarioID)
        {
            var anuidade = new AnuidadeProfissional(recuperacaoCreditoAnuidade, usuarioID);

            if (!anuidade.QuitouTodasAsParcelas)
            {
                AdicionarQuebraDeRegra("Anuidade não foi paga!");
                return;
            }

            recuperacaoCreditoAnuidade.AnuidadeProfissional.ProfissionalSistema.AdicionarAnuidade(anuidade);
            if (recuperacaoCreditoAnuidade.AnuidadeProfissional.ProfissionalSistema.EhValido) return;

            AdicionarMensagens(recuperacaoCreditoAnuidade.AnuidadeProfissional.ProfissionalSistema.ObterMensagens());
            EhValido = false;
        }

        private void AdicionarAnuidadeEmpresaAposQuitacao(RecuperacaoCreditoAnuidade recuperacaoCreditoAnuidade, int usuarioID)
        {
            var anuidade = new AnuidadeEmpresa(recuperacaoCreditoAnuidade, usuarioID);

            if (!anuidade.QuitouTodasAsParcelas)
            {
                AdicionarQuebraDeRegra("Anuidade não foi paga!");
                return;
            }

            recuperacaoCreditoAnuidade.AnuidadeEmpresa.EmpresaSistema.AdicionarAnuidade(anuidade);
            if (recuperacaoCreditoAnuidade.AnuidadeEmpresa.EmpresaSistema.EhValido) return;

            AdicionarMensagens(recuperacaoCreditoAnuidade.AnuidadeEmpresa.EmpresaSistema.ObterMensagens());
            EhValido = false;
        }
    }
}