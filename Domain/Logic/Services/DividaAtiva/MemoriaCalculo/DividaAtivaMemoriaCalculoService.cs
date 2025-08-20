namespace Domain.Logic.Services.DividaAtiva.MemoriaCalculo
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes.DividaAtiva;
    using ConstantTypes.Financeiro;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Entities.DividaAtiva.MemoriaCalculo;
    using Entities.Financeiro;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Service.Modules.DividaAtiva;
    using System;
    using static System.DateTime;

    public partial class DividaAtivaMemoriaCalculoService : BaseService<DividaAtivaMemoriaCalculo>, IDividaAtivaMemoriaCalculoService
    {
        private readonly IINPCRepository _inpcRepository;
        private readonly ICriterioCobrancaRepository _criterioCobrancaRepository;
        private const int DiferencaDiasParaCalculoJurosMora2Via = 30;

        public DividaAtivaMemoriaCalculoService(IDividaAtivaMemoriaCalculoRepository repository, ICriterioCobrancaRepository criterioCobrancaRepository, IINPCRepository inpcRepository) : base(repository)
        {
            _criterioCobrancaRepository = criterioCobrancaRepository;
            _inpcRepository = inpcRepository;
        }

        public DividaAtivaMemoriaCalculo GerarMemoriaCalculoParaPagamento(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            var memoriaCalculo = new DividaAtivaMemoriaCalculo();
            var criterioCobranca = ObterCriterioCobrancaPorTipo(dividaAtiva.ObterTipoCriterioCobranca(), memoriaCalculo);
            if (!memoriaCalculo.EhValido) return memoriaCalculo;


            if (dividaAtiva.CobrancaValidaPossuiCDAGerada())
            {
                memoriaCalculo.AdicionarDescricaoAoCalculo(ObterDescricaoInicial(dividaAtiva.DividaAtivaCobrancaValida.ObterDataInicioParaCalculo(), Today, dividaAtiva.ObterDescricaoParaMemoriaCalculoParaPagamento()));
                return GerarMemoriaCalculoParaPagamentoOu2Via(memoriaCalculo, dividaAtiva.DividaAtivaCobrancaValida.Valor, dividaAtiva.DividaAtivaCobrancaValida.ObterDataInicioParaCalculo(), Today, criterioCobranca, false, usuarioLogado);
            }

            switch (dividaAtiva.TipoProcessoValorID)
            {
                case ETipoProcessoDividaAtiva.Anuidade:
                    return GerarMemoriaCalculoProcessoAnuidade(dividaAtiva, usuarioLogado);
                case ETipoProcessoDividaAtiva.Auto_de_infração:
                    return GerarMemoriaCalculoProcessoAI(dividaAtiva, usuarioLogado);
                case ETipoProcessoDividaAtiva.Termo_de_Confissão:
                    return GerarMemoriaCalculoTermoRescindido(dividaAtiva, usuarioLogado);
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public DividaAtivaMemoriaCalculo GerarMemoriaCalculoPara2Via(decimal valor, DateTime dataInicial, DateTime dataFinal, int criterioCobrancaID, UsuarioLogado usuarioLogado)
        {
            var memoriaCalculo = new DividaAtivaMemoriaCalculo();
            var criterioCobranca = ObterCriterioCobrancaPorID(criterioCobrancaID, memoriaCalculo);
            return !memoriaCalculo.EhValido ? memoriaCalculo : GerarMemoriaCalculoParaPagamentoOu2Via(memoriaCalculo, valor, dataInicial, dataFinal, criterioCobranca, true, usuarioLogado);
        }

        public DividaAtivaMemoriaCalculo GerarMemoriaCalculoParaRecuperacaoDeCredito(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            switch (dividaAtiva.TipoProcessoValorID)
            {
                case ETipoProcessoDividaAtiva.Anuidade:
                    return GerarMemoriaCalculoProcessoAnuidade(dividaAtiva, usuarioLogado);
                case ETipoProcessoDividaAtiva.Auto_de_infração:
                    return GerarMemoriaCalculoProcessoAI(dividaAtiva, usuarioLogado);
                case ETipoProcessoDividaAtiva.Termo_de_Confissão:
                    return GerarMemoriaCalculoTermoRescindido(dividaAtiva, usuarioLogado);
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void GerarMemoriaCalculoINPC(DateTime dataInicial, DateTime dataFinal, DividaAtivaMemoriaCalculo memoriaCalculo, AcrescimoDecrescimo acrescimoDecrescimo)
        {
            var inpc = new INPC();
            var valorInpc = CalcularINPC(dataInicial, dataFinal, inpc, memoriaCalculo);
            if (valorInpc <= 0) return;

            memoriaCalculo.AdicionarDescricaoAoCalculo(inpc.ObterProvaDoCalculo());
            memoriaCalculo.AdicionarAcrescimo(acrescimoDecrescimo, valorInpc);
        }
        private void GerarMemoriaCalculoAtualizacaoMonetaria(DateTime dataInicial, DateTime dataFinal, DividaAtivaMemoriaCalculo memoriaCalculo, AcrescimoDecrescimo acrescimoDecrescimo)
        {
            var inpc = new INPC();
            var valorInpc = CalcularINPC(dataInicial, dataFinal, inpc, memoriaCalculo);
            if (valorInpc <= 0) return;

            memoriaCalculo.AdicionarDescricaoAoCalculo(inpc.ObterProvaDoCalculo());
            memoriaCalculo.AdicionarAcrescimo(acrescimoDecrescimo, valorInpc);
        }
        private decimal CalcularINPC(DateTime dataInicial, DateTime dataFinal, INPC inpc, DividaAtivaMemoriaCalculo memoriaCalculo)
        {
            var inpcs = _inpcRepository.ObterAtivosPorPeriodo(dataInicial, dataFinal);
            inpc.ValidarPeriodoDoCalculo(dataInicial, dataFinal, inpcs);
            if (inpc.EhValido) return inpc.CalcularINPC(dataInicial, dataFinal, memoriaCalculo.ValorAtualizado, inpcs);

            memoriaCalculo.AdicionarQuebrasDeRegra(inpc.ObterMensagens());
            return 0;
        }
        private void GerarMemoriaCalculoJuros(DateTime dataInicial, DateTime dataFinal, DividaAtivaMemoriaCalculo memoriaCalculo, CriterioCobranca criterioCobranca)
        {
            var valorJuros = criterioCobranca.CalcularValorJurosProRataDie(dataInicial, dataFinal, memoriaCalculo.ValorAtualizado);
            if (valorJuros <= 0) return;

            var acrescimoJuros = criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros);
            memoriaCalculo.AdicionarDescricaoAoCalculo(criterioCobranca.ObterProvaDoCalculo());
            memoriaCalculo.AdicionarAcrescimo(acrescimoJuros, valorJuros);
        }
        private void GerarMemoriaCalculoJurosMora2Via(DateTime dataInicial, DateTime dataFinal, DividaAtivaMemoriaCalculo memoriaCalculo, CriterioCobranca criterioCobranca)
        {
            var valorJuros = criterioCobranca.CalcularValorJurosMora2ViaProRataDie(dataInicial, dataFinal, memoriaCalculo.ValorAtualizado);
            if (valorJuros <= 0) return;

            var acrescimoJuros = criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros_Mora_2ª_Via);
            memoriaCalculo.AdicionarDescricaoAoCalculo(criterioCobranca.ObterProvaDoCalculo());
            memoriaCalculo.AdicionarAcrescimo(acrescimoJuros, valorJuros);
        }
        private void GerarMemoriaCalculoMulta(DividaAtivaMemoriaCalculo memoriaCalculo, CriterioCobranca criterioCobranca)
        {
            var valorMulta = criterioCobranca.CalcularValorMultaIndependenteDoPeriodo(memoriaCalculo.ValorAtualizado);
            if (valorMulta <= 0) return;

            var acrescimoMulta = criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa);
            memoriaCalculo.AdicionarDescricaoAoCalculo(criterioCobranca.ObterProvaDoCalculo());
            memoriaCalculo.AdicionarAcrescimo(acrescimoMulta, valorMulta);
        }
        private void ConfigurarValorETipoCriterioParaIniciarMemoriaDeCalculo(decimal valor, DividaAtivaMemoriaCalculo memoriaCalculo, CriterioCobranca criterioCobranca)
        {
            memoriaCalculo.ValorOriginal = valor;
            memoriaCalculo.AdicionarAoValorAtualizado(valor);
            memoriaCalculo.TipoCriterioCobrancaID = criterioCobranca.TipoCriterioCobrancaID;
        }
        private CriterioCobranca ObterCriterioCobrancaPorTipo(ETipoCriterioCobranca tipoCriterioCobranca, DividaAtivaMemoriaCalculo memoriaCalculo)
        {
            var criterioDividaAtiva = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(tipoCriterioCobranca, Today.Year);
            if (criterioDividaAtiva != null) return criterioDividaAtiva;

            memoriaCalculo.AdicionarQuebraDeRegra($"Não foi possível obter o critério de cobrança {tipoCriterioCobranca.Descricao()}!");
            return null;
        }
        private CriterioCobranca ObterCriterioCobrancaPorID(int criterioCobrancaID, DividaAtivaMemoriaCalculo memoriaCalculo)
        {
            var criterioDividaAtiva = _criterioCobrancaRepository.ObterPorID(criterioCobrancaID);

            if (criterioDividaAtiva != null)
                return criterioDividaAtiva.AnoReferencia == Today.Year ? criterioDividaAtiva : ObterCriterioCobrancaPorTipo((ETipoCriterioCobranca)criterioDividaAtiva.TipoCriterioCobrancaID, memoriaCalculo);

            memoriaCalculo.AdicionarQuebraDeRegra("Não foi possível obter o critério de cobrança!");
            return null;

        }
        private string ObterDescricaoInicial(DateTime dataInicial, DateTime dataFinal, string descricaoInicialCalculo)
        {
            return string.IsNullOrEmpty(descricaoInicialCalculo) ? $"Período <b>{dataInicial.ToShortDateString()}</b> a <b>{dataFinal.ToShortDateString()}</b>:<br><br>" : descricaoInicialCalculo;
        }
        private DividaAtivaMemoriaCalculo GerarMemoriaCalculoParaPagamentoOu2Via(DividaAtivaMemoriaCalculo memoriaCalculo, decimal valor, DateTime dataInicial, DateTime dataFinal, CriterioCobranca criterioCobranca, bool segundaVia, UsuarioLogado usuarioLogado)
        {
            ConfigurarValorETipoCriterioParaIniciarMemoriaDeCalculo(valor, memoriaCalculo, criterioCobranca);
            GerarMemoriaCalculoINPC(dataInicial, dataFinal, memoriaCalculo, criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(segundaVia ? EAcrescimoDecrescimo.Recalculo_INPC : EAcrescimoDecrescimo.Atualização_monetária));

            if (!segundaVia)
                GerarMemoriaCalculoJuros(dataInicial, dataFinal, memoriaCalculo, criterioCobranca);
            else
                GerarMemoriaCalculoJurosMora2ViaQuandoDiferencaEntreDatasForMaiorQue30Dias(memoriaCalculo, dataInicial, dataFinal, criterioCobranca);

            memoriaCalculo.AdicionarDescricaoValorAtualizado();
            memoriaCalculo.InformarUsuarioDataCadastro(usuarioLogado.UsuarioID);
            memoriaCalculo.EstadoValido();
            return memoriaCalculo;
        }
        private void GerarMemoriaCalculoJurosMora2ViaQuandoDiferencaEntreDatasForMaiorQue30Dias(DividaAtivaMemoriaCalculo memoriaCalculo, DateTime dataInicial, DateTime dataFinal, CriterioCobranca criterioCobranca)
        {
            if (dataFinal.Subtract(dataInicial).Days <= DiferencaDiasParaCalculoJurosMora2Via) return;

            GerarMemoriaCalculoJurosMora2Via(dataInicial, dataFinal, memoriaCalculo, criterioCobranca);
        }
    }
}