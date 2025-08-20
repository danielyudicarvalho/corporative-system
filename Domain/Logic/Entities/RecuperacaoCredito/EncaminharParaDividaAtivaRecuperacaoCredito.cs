namespace Domain.Logic.Entities.RecuperacaoCredito
{
    using Autenticacao;
    using Cadastro.PJ.Empresa;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using ConstantTypes.DividaAtiva;
    using System.Collections.Generic;
    using System.Linq;
    public partial class RecuperacaoCredito
    {
        public bool PodeEncaminharParaDividaAtiva()
        {
            if (!EhValido) return false;
            var mensagensAnteriores = new List<Mensagem>(ObterMensagens());

            VerificaSePodeEncaminharParaDividaAtiva();
            if (EhValido) return true;

            EhValido = true;
            LimparMensagem();
            AdicionarMensagens(mensagensAnteriores);
            return false;
        }

        public void VerificaSePodeEncaminharParaDividaAtiva()
        {
            VerificaSeEstaAtivaComParcelaVencidaSemPagamento();
        }

        public void EncaminharParaDividaAtiva(int usuarioID)
        {
            VerificaSePodeEncaminharParaDividaAtiva();
            if (!EhValido) return;

            AtribuirSituacao(ESituacaoRecuperacaoCredito.ENCAMINHAR_PARA_DÍVIDA_ATIVA, usuarioID);
        }

        internal void AtribuirSituacaoEmDividaAtivaECancelarFianceiroNaoPago(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoRecuperacaoCredito.ENCAMINHAR_PARA_DÍVIDA_ATIVA);
            if (!EhValido) return;

            CancelarGuiasEBoletoSemPagamento(usuarioID);
            if (!EhValido) return;

            AtribuirSituacao(ESituacaoRecuperacaoCredito.EM_DÍVIDA_ATIVA, usuarioID);
        }

        public void VerificaSePodeGerarProcessoDaDividaAtiva(UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoRecuperacaoCredito.ENCAMINHAR_PARA_DÍVIDA_ATIVA);
            if (!EhValido) return;

            if (TipoDividaRecuperacaoCreditoValorID == ETipoDividaRecuperacaoCredito.Dívida_Ativa && DividasAtivasValidas.Any(x => x.FaseValorID == EFaseDividaAtiva.Executiva))
            {
                AdicionarQuebraDeRegra("Não é permitido gerar uma nova Dívida de Termo de confissão da Fase Executiva!");
                if (!EhValido) return;
            }

            if (Pessoa.PossuiRestricaoAtiva(ETipoRestricao.Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa))
            {
                AdicionarQuebraDeRegra($"{(Pessoa is EmpresaSistema empresaSistema ? $"A empresa {empresaSistema.RazaoSocial ?? empresaSistema.Nome}" : $"O profissional {Pessoa.Nome}")} possui restrição do tipo {ETipoRestricao.Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa.Descricao()}!");
                return;
            }

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            ProcessoAdministrativo.VerificaSeUsuarioPertenceAhAreaAtualDoProcesso(usuarioLogado);
            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }

        private void CancelarGuiasEBoletoSemPagamento(int usuarioID)
        {
            Titulo.CancelarGuiasSemPagamento(usuarioID);
            if (Titulo.EhValido) return;

            AdicionarQuebrasDeRegra(Titulo.ObterMensagens());
        }
    }
}