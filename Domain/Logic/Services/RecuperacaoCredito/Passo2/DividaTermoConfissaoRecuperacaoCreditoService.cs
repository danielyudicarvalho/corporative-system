namespace Domain.Logic.Services.RecuperacaoCredito.Passo2
{
    using Commons.Util;
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.Financeiro;
    using Entities.Poco.RecuperacaoCredito;
    using Entities.RecuperacaoCredito;
    using static System.DateTime;

    public partial class DividaRecuperacaoCreditoService
    {
        public RecuperacaoCredito SalvarDadosPasso2TermoConfissao(RecuperacaoCredito recuperacaoCreditoTela, UsuarioLogado usuarioLogado)
        {
            var recuperacaoCredito = SalvarDadosPasso2OuDadosPasso2TermoConfissao(recuperacaoCreditoTela.RecuperacaoCreditoID, recuperacaoCreditoTela, usuarioLogado);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            recuperacaoCredito = AtribuirValoresParcelasSalvarDadosPasso2TermoConfissao(recuperacaoCredito, recuperacaoCreditoTela);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            recuperacaoCredito.PreencherCamposTermoConfissao(recuperacaoCreditoTela, usuarioLogado.UsuarioID);
            recuperacaoCredito.SalvarDadosPasso2TermoConfissao(usuarioLogado.UsuarioID);
            return !recuperacaoCredito.EhValido ? recuperacaoCredito : AtualizarRecuperacaoCreditoPasso2(recuperacaoCredito);
        }

        public RecuperacaoCreditoParcelaTermo ObterValoresParcelaTermoConfissao(CalcularValoresParcelaTermoRecuperacaoCredito calcularValoresParcelaTermoRecuperacaoCredito)
        {
            var recuperacaoCreditoParcelaTermo = new RecuperacaoCreditoParcelaTermo { DataVencimento = calcularValoresParcelaTermoRecuperacaoCredito.DataVencimento };
            var recuperacaoCredito = ObterPorID(calcularValoresParcelaTermoRecuperacaoCredito.RecuperacaoCreditoID);
            if (!recuperacaoCredito.EhValido)
            {
                recuperacaoCreditoParcelaTermo.EhValido = false;
                recuperacaoCreditoParcelaTermo.AdicionarMensagens(recuperacaoCredito.ObterMensagens());
                return recuperacaoCreditoParcelaTermo;
            }

            if (calcularValoresParcelaTermoRecuperacaoCredito.TipoDividaRecuperacaoCreditoValorID == ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração)
            {
                calcularValoresParcelaTermoRecuperacaoCredito.ProcessoAIPenalidade = calcularValoresParcelaTermoRecuperacaoCredito.ProcessoAIPenalidadeID.HasValue ? _penalidadeRepository.ObterPorID(calcularValoresParcelaTermoRecuperacaoCredito.ProcessoAIPenalidadeID.Value) : null;

                //Atribui os valores para fazer uso do método TipoCriterioCobranca().ObterTipoCriterioCobrancaParaGerarTituloFinanceiro(recuperacaoCredito)
                recuperacaoCredito.ProcessoAIPenalidadeID = calcularValoresParcelaTermoRecuperacaoCredito.ProcessoAIPenalidadeID;
                recuperacaoCredito.ProcessoAIPenalidade = calcularValoresParcelaTermoRecuperacaoCredito.ProcessoAIPenalidade;
                recuperacaoCredito.ProcessoAISituacaoPenalidadeValorID = calcularValoresParcelaTermoRecuperacaoCredito.ProcessoAISituacaoPenalidadeValorID;
            }

            if (!calcularValoresParcelaTermoRecuperacaoCredito.EstadoValido())
            {
                recuperacaoCreditoParcelaTermo.EhValido = false;
                recuperacaoCreditoParcelaTermo.AdicionarMensagens(calcularValoresParcelaTermoRecuperacaoCredito.ObterMensagens());
                return recuperacaoCreditoParcelaTermo;
            }

            return ObterValoresParcelaTermoConfissao(recuperacaoCredito, recuperacaoCreditoParcelaTermo, calcularValoresParcelaTermoRecuperacaoCredito.ValorParcela);
        }

        private RecuperacaoCredito SalvarDadosPasso2OuDadosPasso2TermoConfissao(int recuperacaoCreditoID, RecuperacaoCredito recuperacaoCreditoTela, UsuarioLogado usuarioLogado)
        {
            var recuperacaoCredito = ObterParaInformarDadosDivida(recuperacaoCreditoID, usuarioLogado);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            recuperacaoCredito = SalvarDadosProcessoAIPasso2OuDadosPasso2TermoConfissao(recuperacaoCredito, recuperacaoCreditoTela);
            return recuperacaoCredito;
        }
        private RecuperacaoCredito SalvarDadosProcessoAIPasso2OuDadosPasso2TermoConfissao(RecuperacaoCredito recuperacaoCredito, RecuperacaoCredito recuperacaoCreditoTela)
        {
            if (recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID != ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração) return recuperacaoCredito;

            recuperacaoCredito = VerificaSeExisteRecuperacaoCreditoComProcessoAIValidoPorNumeroProcesso(recuperacaoCredito, recuperacaoCreditoTela.ProcessoAINumero);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            recuperacaoCreditoTela.ProcessoAIPenalidade = recuperacaoCreditoTela.ProcessoAIPenalidadeID.HasValue ? _penalidadeRepository.ObterPorID(recuperacaoCreditoTela.ProcessoAIPenalidadeID.Value) : null;
            recuperacaoCredito.PreencherCamposProcessoAI(recuperacaoCreditoTela);
            return recuperacaoCredito;
        }
        private RecuperacaoCreditoParcelaTermo ObterValoresParcelaTermoConfissao(RecuperacaoCredito recuperacaoCredito, RecuperacaoCreditoParcelaTermo recuperacaoCreditoParcelaTermo, decimal valorParcela)
        {
            var tipoCriterioCobranca = new TipoCriterioCobranca().ObterTipoCriterioCobrancaParaGerarTituloFinanceiro(recuperacaoCredito);
            var criterioCobranca = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(tipoCriterioCobranca, Today.Year);
            if (criterioCobranca == null)
            {
                recuperacaoCreditoParcelaTermo.AdicionarQuebraDeRegra($"Não foi localizado o critério de cobrança {tipoCriterioCobranca.Descricao()} para o exercício {Today.Year}!");
                return recuperacaoCreditoParcelaTermo;
            }

            recuperacaoCreditoParcelaTermo.CalcularValores(valorParcela, criterioCobranca, _inpcRepository.ObterAtivosPorPeriodo(recuperacaoCreditoParcelaTermo.DataVencimento, Today));
            return recuperacaoCreditoParcelaTermo;
        }
        private RecuperacaoCredito AtribuirValoresParcelasSalvarDadosPasso2TermoConfissao(RecuperacaoCredito recuperacaoCredito, RecuperacaoCredito recuperacaoCreditoTela)
        {
            foreach (var recuperacaoCreditoParcelaTermo in recuperacaoCreditoTela.ParcelasTermoConfissao)
            {
                var parcela = ObterValoresParcelaTermoConfissao(recuperacaoCredito, recuperacaoCreditoParcelaTermo, recuperacaoCreditoTela.ValorParcelaTermo ?? 0);
                if (parcela.EhValido)
                {
                    recuperacaoCreditoParcelaTermo.ValorAtualDevido = parcela.ValorAtualDevido;
                    recuperacaoCreditoParcelaTermo.ValorJurosMora = parcela.ValorJurosMora;
                    recuperacaoCreditoParcelaTermo.ValorINPC = parcela.ValorINPC;
                    continue;
                }

                recuperacaoCredito.EhValido = false;
                recuperacaoCredito.AdicionarMensagens(parcela.ObterMensagens());
                return recuperacaoCredito;
            }

            return recuperacaoCredito;
        }
    }
}