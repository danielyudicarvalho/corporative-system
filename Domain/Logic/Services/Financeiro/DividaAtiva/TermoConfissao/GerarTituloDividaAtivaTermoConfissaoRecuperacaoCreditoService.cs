namespace Domain.Logic.Services.Financeiro.DividaAtiva.TermoConfissao
{
    using System;
    using Commons.Util;
    using System.Collections.Generic;
    using System.Linq;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;
    using Domain.Logic.Entities.Financeiro;
    public partial class GerarTituloDividaAtivaTermoConfissaoService
    {
        public Titulo GerarRecuperacaoCredito(List<DividaAtivaMemoriaCalculo> memorias, DateTime dataVencimentoPrimeiraParcela, int quantidadeDeParcelas, EFaseDividaAtiva faseValorID, ETipoProcessoDividaAtiva tipoProcessoValorID, Pessoa pessoa, UsuarioLogado usuarioLogado)
        {
            var titulo = new Titulo();

            var criterioCobranca = ObterEValidarCriterioPorFaseTipoProcessoETipoPessoa(faseValorID, tipoProcessoValorID, pessoa.ObterTipoPessoa(), quantidadeDeParcelas);
            if (!criterioCobranca.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(criterioCobranca.ObterMensagens());
                return titulo;
            }

            var paramentros = ConfigurarValoresParaParcelamento(criterioCobranca, memorias.Sum(x => x.ValorAtualizado), quantidadeDeParcelas,dataVencimentoPrimeiraParcela);

            titulo = new Titulo(ETipoTitulo.À_Receber, (ETipoCriterioCobranca)criterioCobranca.TipoCriterioCobrancaID, pessoa.PessoaID, paramentros.ValorTotal, paramentros.DataVencimento, usuarioLogado.UsuarioID, null, quantidadeDeParcelas);

            titulo = GerarGuiasRecuperacaoCredito(memorias, titulo, paramentros, usuarioLogado.UsuarioID);

            titulo.RecalcularDiferencaEntreGuiasEValorDoTitulo();
            titulo.ConfigurarSaldoEValorDoTitulo();
            titulo.VerificaSeOValorDoTituloEIgualASomaDosValoresDasGuiasAtivas();
            titulo.EstadoValido();
            if (titulo.TotalParcelas != 1)
                titulo.ValidarParcelamento();

            return titulo;
        }
        private Titulo GerarGuiasRecuperacaoCredito(List<DividaAtivaMemoriaCalculo> memorias, Titulo titulo, ValorDoParcelamento parametros, int usuarioID)
        {

            foreach (var memoria in memorias)
            {
                var descricao = memoria.DividaAtiva?.ProcessoAdministrativo.NumeroProtocoloFormatado;

                foreach (var memoriaCalculoAcrescimo in memoria.AcrescimosSemDesconto)
                {
                    var valorParcelaAcrescimo = decimal.Round(memoriaCalculoAcrescimo.Valor / parametros.Parcelas.Count, 2);

                    if (valorParcelaAcrescimo <= 0) continue;

                    var valorParcelaDesconto = memoriaCalculoAcrescimo.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Juros ?
                        CalcularValorDescontoRecuperacaoDeCreditoPorParcelas(valorParcelaAcrescimo, parametros.Parcelas.Count) : (decimal?)null;

                    foreach (var parcela in parametros.Parcelas)
                    {
                        var guiaAcrescimoDecrescimo = new Guia(usuarioID, valorParcelaAcrescimo,
                            memoriaCalculoAcrescimo.AcrescimoDecrescimo.Criterio.AnoReferencia,
                            memoriaCalculoAcrescimo.AcrescimoDecrescimo.Criterio,
                            memoriaCalculoAcrescimo.AcrescimoDecrescimo.NaturezaFinanceira,
                            memoriaCalculoAcrescimo.AcrescimoDecrescimo, parcela.DataVencimento, parcela.Numero,
                            EFormaPagamento.Boleto_Bancário);

                        guiaAcrescimoDecrescimo.Descricao = descricao;
                        guiaAcrescimoDecrescimo.ValorDesconto = valorParcelaDesconto;

                        titulo.AdicionarGuia(guiaAcrescimoDecrescimo);
                        guiaAcrescimoDecrescimo.Titulo = titulo;

                        if (titulo.EhValido) continue;
                        break;
                    }
                }

                var valorParcelaDesc = memoria.AcrescimosDeDesconto.Any() ? decimal.Round(memoria.ObterValorTotalDesconto() / parametros.Parcelas.Count, 2) : (decimal?)null;
                var valorParcela = decimal.Round(memoria.ObterSomatorioValorOriginalEAcompanhamento() / parametros.Parcelas.Count, 2);

                if (valorParcelaDesc.HasValue && valorParcelaDesc < valorParcela)
                    valorParcela -= valorParcelaDesc.Value;


                foreach (var parcela in parametros.Parcelas)
                {
                    var guia = new Guia(usuarioID, valorParcela, parametros.CriterioCobranca.AnoReferencia, parametros.CriterioCobranca, parametros.CriterioCobranca.NaturezaFinanceira, parcela.DataVencimento, parcela.Numero, EFormaPagamento.Boleto_Bancário);
                    guia.Descricao = descricao;                    
                    titulo.AdicionarGuia(guia);
                    guia.Titulo = titulo;

                    if (titulo.EhValido) continue;
                    
                    break;
                }
            }

            if (titulo.GuiasAtivas.Any(x => x.ValorDesconto.HasValue))
            {                
                var valorJuros = memorias.Sum(x => x.AcrescimosPorTipo(EAcrescimoDecrescimo.Juros).Sum(a => a.Valor));
                titulo.RecalcularDiferencaEntreGuiasEValor(EAcrescimoDecrescimo.Juros, valorJuros);
                titulo.RecalcularDiferencaEntreGuiasEValorDesconto(titulo.GuiasAtivas.Where(x=>x.ValorDesconto.HasValue),CalcularValorDescontoRecuperacaoDeCreditoPorParcelas(valorJuros, parametros.Parcelas.Count));
            }

            return titulo;
        }


        public decimal CalcularValorDescontoRecuperacaoDeCreditoPorPercentual(decimal valor, EPercentualDescontoRecuperacaoCredito percentual)
        {
            return CalcularValorDescontoRecuperacaoDeCreditoPorParcelas(valor, ObterParcelarPorPercentualDeDesconto(percentual));
        }

        private decimal CalcularValorDescontoRecuperacaoDeCreditoPorParcelas(decimal valor, int quantidadeParcela)
        {
            var porcentagem = ObterPorcentagemDescontoPorParcela(quantidadeParcela) / 100;

            return decimal.Round(valor * porcentagem, 2);
        }


        private int ObterParcelarPorPercentualDeDesconto(EPercentualDescontoRecuperacaoCredito percentual)
        {
            switch (percentual)
            {
                case EPercentualDescontoRecuperacaoCredito._À_vista:
                    return 1;
                case EPercentualDescontoRecuperacaoCredito._2_a_12_parcelas:
                    return 2;
                case EPercentualDescontoRecuperacaoCredito._13_a_24_parcelas:
                    return 13;
                case EPercentualDescontoRecuperacaoCredito._25_a_36_parcelas:
                    return 25;
                default:
                    throw new ArgumentOutOfRangeException(nameof(percentual), percentual, null);
            }
        }

        public decimal ObterPorcentagemDescontoPorParcela(int quantidadeParcela)
        {
            if (quantidadeParcela == 1)
                return EPercentualDescontoRecuperacaoCredito._À_vista.ToInt32();

            if (quantidadeParcela >= 2 && quantidadeParcela <= 12)
                return EPercentualDescontoRecuperacaoCredito._2_a_12_parcelas.ToInt16();

            if (quantidadeParcela >= 13 && quantidadeParcela <= 24)
                return EPercentualDescontoRecuperacaoCredito._13_a_24_parcelas.ToInt16();

            if (quantidadeParcela >= 25 && quantidadeParcela <= 36)
                return EPercentualDescontoRecuperacaoCredito._25_a_36_parcelas.ToInt16();

            return 0;
        }
    }
}
