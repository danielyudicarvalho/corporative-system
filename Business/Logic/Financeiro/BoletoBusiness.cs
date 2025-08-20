namespace Business.Logic.Financeiro
{
    using Architecture;
    using Cadastro;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Financeiro.Boleto;
    using Domain.Logic.Entities.Financeiro.Poco;
    using FluentDateTime;
    using LinqKit;
    using Repository.Logic.Modules.Financeiro;
    using Repository.Logic.Modules.IFinanceiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using static System.DateTime;
    public class BoletoBusiness : BaseBusiness<Boleto>
    {
        private readonly IBoletoRepository _repository;
        private readonly FeriadoBusiness _feriadoBusiness;
        private Expression<Func<Boleto, bool>> _predicado;
        private const int LimiteDeRegistros = 8000;

        public BoletoBusiness()
        {
            _repository = new BoletoRepository();
            _feriadoBusiness = new FeriadoBusiness();
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public Boleto Obter(int id)
        {
            return _repository.Obter(x => x.BoletoID == id);
        }

        public void Atualizar(Boleto b)
        {
            EhValido = _repository.Atualizar(b);
        }

        public IQueryable<Boleto> ObterBoletosSemRemessa(int codigoCedente, RemessaQuantidade remessaQuantidade)
        {
            PrepararParametrosDaConsultaBoletosSemRemessa(codigoCedente, remessaQuantidade);
            return _repository.ObterSomenteComPredicado(_predicado).Take(LimiteDeRegistros);
        }

        public IQueryable<Boleto> ObterBoletosPorRemessa(int remessaID)
        {
            return _repository.ObterSomente(x => x.RemessaID == remessaID);
        }

        public void ConfigurarBoleto(IEnumerable<Guia> guias, Pessoa pessoa, string mensagem, string mensagemCriterio)
        {
            ConfigurarBoleto(guias, pessoa, mensagem, null, mensagemCriterio);
        }

        public void ConfigurarBoleto(IEnumerable<Guia> guias, Pessoa pessoa, string mensagem, Caixa caixa, string mensagemCriterio)
        {
            if (caixa == null)
            {
                var caixaBusiness = new CaixaBusiness();
                caixa = caixaBusiness.ObterCaixaBoleto();
                if (!caixaBusiness.EhValido)
                {
                    AdicionarQuebrasDeRegra(caixaBusiness.ObterMensagens());
                    return;
                }
            }

            var valorTotal = guias.Where(g => g.SituacaoValorID == ESituacaoGuia.ATIVO).Sum(g => g.Valor) - guias.Where(g => g.SituacaoValorID == ESituacaoGuia.ATIVO).Sum(g => g.ValorDesconto ?? 0);

            if (valorTotal < 10)
            {
                AdicionarMensagem($"O boleto não foi gerado pois valor de {valorTotal.ToString("C")} é inferior a R$ 10,00 (dez) reais!", ETipoMensagem.INFORMATIVO);
                return;
            }

            var totalParcelas = guias.Where(g => g.SituacaoValorID == ESituacaoGuia.ATIVO).Select(g => g.NumeroParcela).Distinct().OrderBy(g => g).Last();
            foreach (var guia in guias.Where(g => g.SituacaoValorID == ESituacaoGuia.ATIVO).GroupBy(g => g.NumeroParcela))
            {
                decimal valor = guia.Sum(g => g.Valor) - guia.Sum(g => g.ValorDesconto ?? 0);

                var convenio = caixa.ContaBancaria
                    .ObterConvenioPorGrupoParticionamentoID(guias.First().NaturezaFinanceira.GrupoParticionamentoID ?? 0);

                if (totalParcelas > 1) mensagem += $" Parcela {guia.First().NumeroParcela} / {totalParcelas}";

                var boleto = MontarBoleto(GerarSequenciaNossoNumero(), convenio, valor, pessoa, guia.First().DataVencimento, mensagem, mensagemCriterio);
                foreach (var g in guia)
                {
                    g.Boleto = boleto;
                    g.NaturezaFinanceira = null;
                }
            }
        }

        public string GerarSequenciaNossoNumero()
        {
            var sequencia = _repository.RetornaSequenciaNossoNumero();

            if (sequencia != 0) return sequencia.ToString();

            AdicionarQuebraDeRegra("Erro ao gera nosso número!");
            return null;
        }

        private Boleto MontarBoleto(string sequenciaNossoNumero, ContaBancariaConvenio convenio, decimal valor, Pessoa pessoa, DateTime dataVencimento, string mensagem, string mensagemCriterio)
        {
            if (pessoa.EnderecosValidos.All(e => e.TipoEnderecoValorID != ETipoEndereco.CORRESPONDÊNCIA))
            {
                EhValido = false;
                AdicionarMensagem($"O pagador {pessoa.Nome} não possui endereço de correspondência!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return null;
            }

            dataVencimento = dataVencimento < Today ? _feriadoBusiness.ObterDiaUtilMaisProximo(Today.LastDayOfMonth()) : dataVencimento;

            var boleto = new Boleto(convenio, valor, pessoa, ESituacaoBoleto.PENDENTE, dataVencimento, mensagem, mensagemCriterio, false, false);
            boleto.ConfiguraNossoNumero(sequenciaNossoNumero);

            boleto.Convenio = null;
            boleto.BeneficiarioContaBancaria = null;
            boleto.PagadorPessoa = null;

            return boleto;
        }
        private void PrepararParametrosDaConsultaBoletosSemRemessa(int codigoCedente, RemessaQuantidade remessaQuantidade)
        {
            _predicado = PredicateBuilder.New<Boleto>();
            _predicado = c => true;

            _predicado = _predicado.And(b => b.SituacaoValorID == ESituacaoBoleto.PENDENTE
                && b.PagadorPessoa.Enderecos.Any(u => u.TipoEnderecoValorID == ETipoEndereco.CORRESPONDÊNCIA && u.SituacaoValorID == ESituacaoEndereco.ATIVO)
                && b.RemessaID == null
                && b.BeneficiarioContaBancaria.CarteiraCobrancaValorID == ECarteiraCobranca.RG
                && b.Convenio.Codigo == codigoCedente);

            if (remessaQuantidade != null)
            {
                if (remessaQuantidade.DataInicio.HasValue && remessaQuantidade.DataInicio.Value != MinValue)
                    _predicado = _predicado.And(b => b.DataVencimento >= remessaQuantidade.DataInicio);

                if (remessaQuantidade.DataFinal.HasValue && remessaQuantidade.DataFinal.Value != MinValue)
                    _predicado = _predicado.And(b => b.DataVencimento <= remessaQuantidade.DataFinal);

                if (remessaQuantidade.BoletosParaImpressaoCaixa)
                    _predicado = _predicado.And(b => b.NossoNumero.StartsWith("11"));

                if (remessaQuantidade.Valor.HasValue && remessaQuantidade.Valor.Value > 0)
                    _predicado = _predicado.And(b => b.Valor >= remessaQuantidade.Valor);
            }
            else
                _predicado = _predicado.And(b => b.DataVencimento >= Today);
        }
    }
}