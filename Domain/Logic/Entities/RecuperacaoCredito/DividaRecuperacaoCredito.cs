namespace Domain.Logic.Entities.RecuperacaoCredito
{
    using Cadastro.PF.Profissional;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using System.Linq;
    using static System.DateTime;

    public partial class RecuperacaoCredito
    {
        internal ETipoCriterioCobranca ObterTipoCriterioCobrancaAnuidade()
        {
            if (Pessoa is ProfissionalSistema profissional) return (ETipoCriterioCobranca)profissional.TipoCriterioCobrancaAnuidade;

            return ETipoCriterioCobranca.Anuidade_PJ;
        }

        public void SalvarDadosPasso2(int usuarioID)
        {
            VerificaSePodeSalvarDadosPasso2OuPasso2TermoConfissao();
            if (!EhValido) return;

            ValorDevido = CalcularValorDevido();
            CalcularValorJurosTotalDividaAtiva();
            AtribuirProximoPasso(EPassoRecuperacaoCredito.Passo_3________Parcelamento, usuarioID);
        }

        public void PreencherCamposProcessoAI(RecuperacaoCredito recuperacaoCreditoTela)
        {
            if (TipoDividaRecuperacaoCreditoValorID != ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração) return;

            ProcessoAINumero = recuperacaoCreditoTela.ProcessoAINumero;
            ProcessoAIDataUltimoJulgamento = recuperacaoCreditoTela.ProcessoAIDataUltimoJulgamento;
            ValorDevido = recuperacaoCreditoTela.ValorDevido;
            ProcessoAIPenalidadeID = recuperacaoCreditoTela.ProcessoAIPenalidadeID;
            ProcessoAIPenalidade = recuperacaoCreditoTela.ProcessoAIPenalidade;
            ProcessoAISituacaoPenalidadeValorID = recuperacaoCreditoTela.ProcessoAISituacaoPenalidadeValorID;
            ProcessoAIAno = recuperacaoCreditoTela.ProcessoAIAno;
        }

        public void AdicionarDividaAtiva(RecuperacaoCreditoDividaAtiva recuperacaoCreditoDividaAtiva, int usuarioID)
        {
            VerificaSePodeSalvarDadosDoPasso(EPassoRecuperacaoCredito.Passo_2________Dívida);
            if (!EhValido) return;

            recuperacaoCreditoDividaAtiva.ConfigurarCamposInsercao(usuarioID);
            recuperacaoCreditoDividaAtiva.EstadoValido(this);
            if (recuperacaoCreditoDividaAtiva.EhValido)
            {
                DividasAtivas.Add(recuperacaoCreditoDividaAtiva);
                return;
            }

            EhValido = false;
            AdicionarMensagens(recuperacaoCreditoDividaAtiva.ObterMensagens());
        }

        public void AdicionarParcelaTermoConfissao(RecuperacaoCreditoParcelaTermo recuperacaoCreditoParcelaTermo)
        {
            var totalParcelasEmAberto = (QuantidadeTotalParcelasTermo ?? 0) - (QuantidadeTotalParcelasPagasTermo ?? 0);
            recuperacaoCreditoParcelaTermo.EstadoValido(totalParcelasEmAberto, DataCelebracaoTermo ?? MinValue, ValorParcelaTermo ?? 0, ParcelasTermoConfissaoAtivas.ToList());
            if (recuperacaoCreditoParcelaTermo.EhValido)
            {
                ParcelasTermoConfissao.Add(recuperacaoCreditoParcelaTermo);
                return;
            }

            EhValido = false;
            AdicionarMensagens(recuperacaoCreditoParcelaTermo.ObterMensagens());
        }

        public void ValidarPasso2()
        {
            switch (TipoDividaRecuperacaoCreditoValorID)
            {
                case ETipoDividaRecuperacaoCredito.Anuidade:
                    foreach (var anuidade in AnuidadesAtivas)
                    {
                        anuidade.EstadoValido();
                        anuidade.EstadoValidoAtribuirValores();
                        if (anuidade.EhValido) continue;

                        EhValido = false;
                        AdicionarMensagens(anuidade.ObterMensagens());
                    }
                    break;
                case ETipoDividaRecuperacaoCredito.Dívida_Ativa:
                    VerificaSeInformouDividaAtiva();
                    foreach (var dividaAtiva in DividasAtivasValidas)
                    {
                        dividaAtiva.EstadoValido(this);
                        if (dividaAtiva.EhValido) continue;

                        EhValido = false;
                        AdicionarMensagens(dividaAtiva.ObterMensagens());
                    }
                    break;
                case ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração:
                    EstadoValidoSalvarDadosPasso2ProcessoAI();
                    break;
            }

            if (!string.IsNullOrWhiteSpace(NumeroTermo))
                EstadoValidoSalvarDadosPasso2TermoConfissao();
        }
        private decimal CalcularValorDevido()
        {
            switch (TipoDividaRecuperacaoCreditoValorID)
            {
                case ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração:
                    return decimal.Round(ValorDevido ?? 0, 2);
                case ETipoDividaRecuperacaoCredito.Dívida_Ativa:
                    return decimal.Round(DividasAtivasValidas.Sum(d => d.ValorAtualizado), 2);
                case ETipoDividaRecuperacaoCredito.Anuidade:
                    return decimal.Round(Anuidades.Sum(d => d.ValorTotalDevido ?? 0), 2);
            }

            return 0;
        }
        private void CalcularValorJurosTotalDividaAtiva()
        {
            if (TipoDividaRecuperacaoCreditoValorID != ETipoDividaRecuperacaoCredito.Dívida_Ativa) return;

            ValorTotalJuros = decimal.Round(DividasAtivasValidas.Sum(d => d.ValorJurosMora), 2);
        }
        private void EstadoValidoSalvarDadosPasso2ProcessoAI()
        {
            if (string.IsNullOrWhiteSpace(ProcessoAINumero))
                AdicionarQuebraDeRegra("Obrigatório informar o Número do Processo!");

            if (!ProcessoAISituacaoPenalidadeValorID.HasValue || ProcessoAISituacaoPenalidadeValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação da Penalidade!");

            if (!ProcessoAIPenalidadeID.HasValue || ProcessoAIPenalidadeID <= 0 || ProcessoAIPenalidade == null)
                AdicionarQuebraDeRegra("Obrigatório informar a Penalidade!");

            if (!ValorDevido.HasValue || ValorDevido <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Valor Devido!");

            if (!ProcessoAIDataUltimoJulgamento.HasValue || ProcessoAIDataUltimoJulgamento == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data do Último Julgamento!");
            else if (ProcessoAIDataUltimoJulgamento.Value.Date > Calendario.DataLimiteDebito.Date)
                AdicionarQuebraDeRegra($"A Data do Último Julgamento não pode ser maior que {Calendario.DataLimiteDebito.ToShortDateString()}!");

            if (!ProcessoAIAno.HasValue || ProcessoAIAno <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Data do Último Julgamento!");
            else if (ProcessoAIAno > Calendario.DataLimiteDebito.Year)
                AdicionarQuebraDeRegra($"O Ano não pode ser maior que {Calendario.DataLimiteDebito.Year}!");
        }
        private void EstadoValidoCamposProcessoAI()
        {
            if (TipoDividaRecuperacaoCreditoValorID != ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração) return;

            EstadoValidoSalvarDadosPasso2ProcessoAI();
        }
        private void VerificaSePodeSalvarDadosPasso2OuPasso2TermoConfissao()
        {
            VerificaSePodeSalvarDadosDoPasso(EPassoRecuperacaoCredito.Passo_2________Dívida);
            if (!EhValido) return;

            VerificaSeInformouDividaAtiva();
            if (!EhValido) return;

            EstadoValidoCamposProcessoAI();
        }
        private void VerificaSeInformouDividaAtiva()
        {
            if (TipoDividaRecuperacaoCreditoValorID != ETipoDividaRecuperacaoCredito.Dívida_Ativa || DividasAtivasValidas.Any()) return;

            AdicionarQuebraDeRegra("Obrigatório informar ao menos uma Dívida Ativa");
        }
    }
}