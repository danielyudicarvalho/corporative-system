namespace Data.Logic.Modules.Financeiro.Boleto
{
    using Architecture;
    using Commons.Log;
    using Commons.Util;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Financeiro.Boleto;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto;
    using LinqKit;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using static System.DateTime;
    public class BoletoRepository : BaseRepositorio<Boleto, ECreaContext>, IBoletoRepository
    {
        private Expression<Func<Boleto, bool>> _predicado = c => true;

        public long RetornaSequenciaNossoNumero()
        {
            try
            {
                var rawQuery = context.Database.SqlQuery<long>("SELECT NEXT VALUE FOR dbo.SequenciaNossoNumero;");
                var task = rawQuery.SingleAsync();
                var nextVal = task.Result;
                return nextVal;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return 0;
            }
        }

        public IQueryable<Boleto> ObterManuaisPorTipoCriterioPagadorPessoaID(ETipoCriterioCobranca[] tiposCriterioCobranca, int pessoaID)
        {
            return ObterSomente(x => x.GeradoManual
                && x.Guias.Any(g => g.SituacaoValorID == ESituacaoGuia.ATIVO && tiposCriterioCobranca.Contains((ETipoCriterioCobranca)g.CriterioCobranca.TipoCriterioCobrancaID))
                && x.PagadorPessoaID == pessoaID);
        }

        public IQueryable<Boleto> ObterBoletosBaixadosPorTiposDeCriteriosEPeriodo(List<int> tiposDeCriterioCobranca, DateTime periodoBaixaInicial, DateTime periodoBaixaFinal)
        {
            return ObterSomente(b => b.Guias.Any(g =>
                g.Movimentos.Any(m => m.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO && m.DataPagamento >= periodoBaixaInicial && m.DataPagamento <= periodoBaixaFinal)
                && tiposDeCriterioCobranca.Contains(g.CriterioCobranca.TipoCriterioCobrancaID)));
        }

        public IQueryable<Boleto> ObterBoletosAguardandoTransmissao(ConsultaBoletoTransmissao consultaBoletoTransmissao)
        {
            PrepararConsultaBoletosPendentesAguardandoTransmissaoParaInstituicaoFinanceira(consultaBoletoTransmissao);

            var boletos = ObterSomenteComPredicado(_predicado);

            if (consultaBoletoTransmissao.Quantidade.HasValue)
                boletos = boletos.Take(consultaBoletoTransmissao.Quantidade.Value);

            return boletos;
        }

        public IQueryable<Boleto> ObterBoletosEmTransmissao()
        {
            return ObterSomente(x => x.EmTransmissao);
        }

        public IQueryable<Boleto> ObterBoletosEmTransmissaoCujoTempoLimtiteEsgotou(EBanco banco)
        {
            return ObterSomente(x => x.EmTransmissao && x.DataLimiteBloqueioTransmissao < Now && x.BeneficiarioContaBancaria.BancoID == (int)banco);
        }

        public int ContarBoletosAguardandoTransmissao(ConsultaBoletoTransmissao consultaBoletoTransmissao)
        {
            PrepararConsultaBoletosPendentesAguardandoTransmissaoParaInstituicaoFinanceira(consultaBoletoTransmissao);

            return consultaBoletoTransmissao.Quantidade.HasValue ? ObterSomentePaginando(_predicado, x => x.BoletoID, 0, consultaBoletoTransmissao.Quantidade.Value).Count() : ContarUtilizandoPredicado(_predicado);
        }

        public Boleto ObterPorNossoNumero(string nossoNumero)
        {
            return Obter(x => x.NossoNumero == nossoNumero);
        }

        public IQueryable<Boleto> ObterBoletosPendentesParaImpressaoAnuidadeEmpresaPorExercicio(int exercicio)
        {
            var lista = new[] { (int)ETipoCriterioCobrancaAnuidade.Anuidade_PJ, (int)ETipoCriterioCobrancaAnuidade.Renegociação_Anuidade_PJ };

            return ObterSomente(x => x.SituacaoValorID == ESituacaoBoleto.PENDENTE
                && x.DataVencimento > Today
                && x.Guias.Any(g => g.Titulo.TotalParcelas == 1 && g.CriterioCobranca.AnoReferencia == exercicio && lista.Contains(g.CriterioCobranca.TipoCriterioCobrancaID)));
        }


        public List<int> ObterBoletosPendentesParaImpressaoAnuidadeProfissionalPorExercicio(int exercicio)
        {
            try
            {
                var exercicioAnterior = exercicio - 1;



                var str = $@"
                                                                    SELECT DISTINCT b.BoletoID FROM dbo.Boleto b
                                                                    JOIN dbo.Pessoa p ON p.PessoaID = b.PagadorPessoaID
                                                                    JOIN dbo.ProfissionalSistema ps ON ps.PessoaID = p.PessoaID
                                                                    JOIN dbo.Guia g ON g.BoletoID = b.BoletoID
                                                                    JOIN dbo.Titulo t ON t.TituloID = g.TituloID
                                                                    JOIN dbo.CriterioCobranca cc ON cc.CriterioCobrancaID = g.CriterioCobrancaID
                                                                    JOIN dbo.TipoCriterioCobranca tc ON tc.TipoCriterioCobrancaID = cc.TipoCriterioCobrancaID
                                                                    WHERE cc.AnoReferencia = {exercicio} AND t.TotalParcelas = 1 AND tc.TipoCriterioCobrancaID IN(21,22) AND b.SituacaoValorID = 24
                                                                    ";



                return context.Database.SqlQuery<int>(str).ToList();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return new List<int>();
            }
        }


        public Boleto ObterPorNossoNumeroComBoletoID(string nossoNumero, int boletoID)
        {
            return ObterUltimo(x => x.NossoNumero == nossoNumero && x.BoletoID == boletoID);
        }

        public IQueryable<Boleto> ObterBoletosBaixadosPorRetornoOnlineParaBaixarParcelaAnuidade()
        {
            return ObterSomente(b => ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE == b.SituacaoValorID
                && (b.ParcelasAnuidadeProfissional.Any(p => p.SituacaoValorID == ESituacaoAnuidade.ATIVA && !p.SituacaoBaixaValorID.HasValue && !p.DataPagamentoBaixaManual.HasValue) || b.ParcelasAnuidadeEmpresa.Any(p => p.SituacaoValorID == ESituacaoAnuidade.ATIVA && !p.SituacaoBaixaValorID.HasValue && !p.DataPagamentoBaixaManual.HasValue)));
        }

        public Boleto ObterParaConsultaPublica(int boletoID, string nossoNumero)
        {
            return ObterUltimo(x => x.BoletoID == boletoID && x.NossoNumero == nossoNumero);
        }

        public List<ContaBancaria> ObterContasBancariasDeBoletosPendentesNaoVencidosDoBancoDoBrasil()
        {
            return ObterSomente(x => new[] { ESituacaoBoleto.PENDENTE, ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE }.Contains(x.SituacaoValorID) && x.DataTransmissaoCaixa.HasValue && x.DataVencimento >= Today && x.BeneficiarioContaBancaria.BancoID == (int)EBanco.BANCO_DO_BRASIL_S__________A__________)
                .Select(x => x.BeneficiarioContaBancaria)
                .GroupBy(x => x.ContaBancariaID)
                .ToList()
                .Select(x => x.First()).ToList();
        }

        private void PrepararConsultaBoletosPendentesAguardandoTransmissaoParaInstituicaoFinanceira(ConsultaBoletoTransmissao consultaBoletoTransmissao)
        {
            consultaBoletoTransmissao = consultaBoletoTransmissao ?? new ConsultaBoletoTransmissao();
            consultaBoletoTransmissao.NossoNumero = consultaBoletoTransmissao.NossoNumero.RemoveMascara();
            _predicado = _predicado.And(b => b.BeneficiarioContaBancaria.BancoID == consultaBoletoTransmissao.BancoID);

            switch (consultaBoletoTransmissao.OperacaoTransmissaoBoleto)
            {
                case EOperacaoTransmissaoBoletoBanco.Incluir:
                    _predicado = _predicado.And(b => b.SituacaoValorID == ESituacaoBoleto.PENDENTE
                        && !b.DataTransmissaoCaixa.HasValue
                        && !b.EmTransmissao
                        && !b.RemessaID.HasValue
                        && b.DataVencimento >= Today
                        && b.PagadorPessoa.Enderecos.Any(e => e.SituacaoValorID == ESituacaoEndereco.ATIVO && e.TipoEnderecoValorID == ETipoEndereco.CORRESPONDÊNCIA)
                        && (!consultaBoletoTransmissao.DataInicio.HasValue || b.DataDocumento >= consultaBoletoTransmissao.DataInicio)
                        && (!consultaBoletoTransmissao.DataFinal.HasValue || b.DataDocumento <= consultaBoletoTransmissao.DataFinal)
                        && (consultaBoletoTransmissao.NossoNumero == null || b.NossoNumero == consultaBoletoTransmissao.NossoNumero)
                        && (!consultaBoletoTransmissao.Valor.HasValue || b.Valor >= consultaBoletoTransmissao.Valor)
                        && (!consultaBoletoTransmissao.BoletoID.HasValue || b.BoletoID == consultaBoletoTransmissao.BoletoID));
                    break;
                case EOperacaoTransmissaoBoletoBanco.Alterar:
                    _predicado = _predicado.And(b => b.SituacaoValorID == ESituacaoBoleto.PENDENTE
                        && b.DataTransmissaoCaixa.HasValue
                        && !b.EmTransmissao
                        && !b.RemessaID.HasValue
                        && b.DataVencimento >= Today
                        && b.PagadorPessoa.Enderecos.Any(e => e.SituacaoValorID == ESituacaoEndereco.ATIVO && e.TipoEnderecoValorID == ETipoEndereco.CORRESPONDÊNCIA)
                        && (!consultaBoletoTransmissao.DataInicio.HasValue || b.DataDocumento >= consultaBoletoTransmissao.DataInicio)
                        && (!consultaBoletoTransmissao.DataFinal.HasValue || b.DataDocumento <= consultaBoletoTransmissao.DataFinal)
                        && (consultaBoletoTransmissao.NossoNumero == null || b.NossoNumero == consultaBoletoTransmissao.NossoNumero)
                        && (!consultaBoletoTransmissao.Valor.HasValue || b.Valor >= consultaBoletoTransmissao.Valor)
                        && (!consultaBoletoTransmissao.BoletoID.HasValue || b.BoletoID == consultaBoletoTransmissao.BoletoID));
                    break;
                case EOperacaoTransmissaoBoletoBanco.Cancelar:
                    _predicado = _predicado.And(b => new[] { ESituacaoBoleto.CANCELADO, ESituacaoBoleto.SUBSTITUÍDO }.Contains(b.SituacaoValorID)
                                                     && b.DataTransmissaoCaixa.HasValue
                                                     && !b.DataCancelamentoCaixa.HasValue
                                                     && !b.EmTransmissao
                                                     && !b.RemessaID.HasValue
                                                     && b.DataVencimento >= Today
                                                     && (!consultaBoletoTransmissao.DataInicio.HasValue || b.DataDocumento >= consultaBoletoTransmissao.DataInicio)
                                                     && (!consultaBoletoTransmissao.DataFinal.HasValue || b.DataDocumento <= consultaBoletoTransmissao.DataFinal)
                                                     && (consultaBoletoTransmissao.NossoNumero == null || b.NossoNumero == consultaBoletoTransmissao.NossoNumero)
                                                     && (!consultaBoletoTransmissao.Valor.HasValue || b.Valor >= consultaBoletoTransmissao.Valor)
                                                     && (!consultaBoletoTransmissao.BoletoID.HasValue || b.BoletoID == consultaBoletoTransmissao.BoletoID));
                    break;
            }
        }

        public IQueryable<Boleto> ObterBoletoEmAberto(int pagadorID)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoBoleto.PENDENTE && x.DataVencimento >= Today && (x.PagadorPessoaID == pagadorID || x.PessoaCorresponsavelID == pagadorID));
        }
    }
}