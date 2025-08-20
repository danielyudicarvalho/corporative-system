namespace Domain.Logic.Services.Financeiro.DividaAtiva.Administrativa.Cobranca
{
    using Commons.Util;
    using ConstantTypes.Financeiro;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Entities.Financeiro;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Service.Modules.DividaAtiva;
    using Interfaces.Service.Modules.Financeiro.Boleto;
    using Interfaces.Service.Modules.Financeiro.DividaAtiva.Administrativa.Cobranca;
    using Services.DividaAtiva;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class BoletoCobrancaDividaAtivaAdmService : BaseDividaAtivaService, IBoletoCobrancaDividaAtivaAdmService
    {
        private readonly ICriterioCobrancaRepository _criterioCobrancaRepository;
        private readonly IBoletoService _boletoService;
        private const int NumeroParcela = 1;

        public BoletoCobrancaDividaAtivaAdmService(IDividaAtivaRepository repository, IDividaAtivaMemoriaCalculoService dividaAtivaMemoriaCalculoService,
            ICriterioCobrancaRepository criterioCobrancaRepository, IBoletoService boletoService) : base(repository, dividaAtivaMemoriaCalculoService)
        {
            _criterioCobrancaRepository = criterioCobrancaRepository;
            _boletoService = boletoService;
        }

        public DividaAtiva GerarBoletoDividaAtivaAdm(int dividaAtivaID, DateTime dataVencimento, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.VerificaSePodeGerarBoletoCobrancaAdm();
            if (!dividaAtiva.EhValido) return dividaAtiva;

            var memoriaCalculo = GerarMemoriaCalculo(dividaAtiva, usuarioLogado);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            var titulo = GerarTituloFinanceiroCobrancaValida(dividaAtiva, memoriaCalculo, dataVencimento, usuarioLogado);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.AdicionarCobrancaPagamentoNaUltimaCobrancaValida(titulo, memoriaCalculo, usuarioLogado.UsuarioID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.EhValido = Repository.Atualizar(dividaAtiva);
            dividaAtiva.AdicionarMensagem(dividaAtiva.EhValido ? "Boleto gerado com sucesso!" : "Não foi possível gerar o boleto!", dividaAtiva.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return dividaAtiva;
        }

        public DividaAtiva CancelarPagamentoDividaAtivaAdm(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.CancelarPagamento(usuarioLogado.UsuarioID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.EhValido = Repository.Atualizar(dividaAtiva);
            dividaAtiva.AdicionarMensagem(dividaAtiva.EhValido ? "Pagamento cancelado com sucesso!" : "Não foi possível cancelar o pagamento!", dividaAtiva.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return dividaAtiva;
        }

        private DividaAtivaPagamentoMemoriaCalculo GerarMemoriaCalculo(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            var memoriaCalculo = DividaAtivaMemoriaCalculoService.GerarMemoriaCalculoParaPagamento(dividaAtiva, usuarioLogado);
            if (memoriaCalculo.EhValido) return new DividaAtivaPagamentoMemoriaCalculo(memoriaCalculo, usuarioLogado.UsuarioID);

            dividaAtiva.EhValido = false;
            dividaAtiva.AdicionarMensagens(memoriaCalculo.ObterMensagens());
            return null;
        }
        private Titulo GerarTituloFinanceiroCobrancaValida(DividaAtiva dividaAtiva, DividaAtivaPagamentoMemoriaCalculo memoriaCalculo, DateTime dataVencimento, UsuarioLogado usuarioLogado)
        {
            var criterioCobranca = ObterCriterioCobranca(dividaAtiva, dividaAtiva.ObterTipoCriterioCobranca());
            if (!dividaAtiva.EhValido) return null;

            var titulo = new Titulo(ETipoTitulo.À_Receber, (ETipoCriterioCobranca)criterioCobranca.TipoCriterioCobrancaID, dividaAtiva.ObterInteressado().PessoaID ?? 0, memoriaCalculo.MemoriaCalculo.ValorAtualizado, dataVencimento, usuarioLogado.UsuarioID);

            titulo = GerarGuiasAcrescimoTituloFinanceiroCobrancaValida(dividaAtiva, titulo, memoriaCalculo, dataVencimento, usuarioLogado.UsuarioID);
            if (!dividaAtiva.EhValido) return null;

            titulo = GerarGuiaPrincipalTituloFinanceiroCobrancaValida(dividaAtiva, titulo, memoriaCalculo, criterioCobranca, dataVencimento, usuarioLogado.UsuarioID);
            if (!dividaAtiva.EhValido) return null;

            titulo = GerarBoletoTituloFinanceiroCobrancaValida(dividaAtiva, titulo, usuarioLogado);
            if (!dividaAtiva.EhValido) return null;

            if (dividaAtiva.DividaAtivaCobrancaValida.PodeGerarBoletoDeEmolumentoCartorio())
            {
                titulo = GerarGuiaEmolumentoCartorioTituloFinanceiroCobrancaValida(dividaAtiva, titulo, dataVencimento, usuarioLogado.UsuarioID);
                if (!dividaAtiva.EhValido) return null;

                titulo = GerarBoletoEmolumentoCartorioTituloFinanceiroCobrancaValida(dividaAtiva, titulo, usuarioLogado);
                if (!dividaAtiva.EhValido) return null;
            }

            titulo.VerificaSeOValorDoTituloEIgualASomaDosValoresDasGuiasAtivas();
            if (dividaAtiva.EhValido) return titulo;

            dividaAtiva.EhValido = false;
            dividaAtiva.AdicionarMensagens(titulo.ObterMensagens());
            return null;
        }
        private Titulo GerarBoletoTituloFinanceiroCobrancaValida(DividaAtiva dividaAtiva, Titulo titulo, UsuarioLogado usuarioLogado)
        {
            GerarBoleto(dividaAtiva, titulo.Guias, dividaAtiva.ObterTipoCriterioCobranca().Descricao(), usuarioLogado);
            return titulo;
        }
        private CriterioCobranca ObterCriterioCobranca(DividaAtiva dividaAtiva, ETipoCriterioCobranca tipoCriterioCobranca)
        {
            var criterioCobranca = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(tipoCriterioCobranca, Today.Year);
            if (criterioCobranca != null) return criterioCobranca;

            dividaAtiva.AdicionarQuebraDeRegra("Não foi possível obter o critério de cobrança!");
            return null;
        }
        private Titulo GerarGuiasAcrescimoTituloFinanceiroCobrancaValida(DividaAtiva dividaAtiva, Titulo titulo, DividaAtivaPagamentoMemoriaCalculo memoriaCalculo, DateTime dataVencimento, int usuarioID)
        {
            foreach (var memoriaCalculoAcrescimo in memoriaCalculo.MemoriaCalculo.Acrescimos)
            {
                var guiaAcrescimoDecrescimo = new Guia(usuarioID, memoriaCalculoAcrescimo.Valor, memoriaCalculoAcrescimo.AcrescimoDecrescimo.Criterio.AnoReferencia, memoriaCalculoAcrescimo.AcrescimoDecrescimo.Criterio, memoriaCalculoAcrescimo.AcrescimoDecrescimo.NaturezaFinanceira, memoriaCalculoAcrescimo.AcrescimoDecrescimo, dataVencimento, NumeroParcela, EFormaPagamento.Boleto_Bancário);
                titulo.AdicionarGuia(guiaAcrescimoDecrescimo);
                if (titulo.EhValido) continue;

                dividaAtiva.EhValido = false;
                dividaAtiva.AdicionarMensagens(titulo.ObterMensagens());
                return null;
            }

            return titulo;
        }
        private Titulo GerarGuiaPrincipalTituloFinanceiroCobrancaValida(DividaAtiva dividaAtiva, Titulo titulo, DividaAtivaPagamentoMemoriaCalculo memoriaCalculo, CriterioCobranca criterioCobranca, DateTime dataVencimento, int usuarioID)
        {
            var guia = new Guia(usuarioID, memoriaCalculo.MemoriaCalculo.ValorOriginal, criterioCobranca.AnoReferencia, criterioCobranca, criterioCobranca.NaturezaFinanceira, dataVencimento, NumeroParcela, EFormaPagamento.Boleto_Bancário);
            titulo.AdicionarGuia(guia);
            if (titulo.EhValido) return titulo;

            dividaAtiva.EhValido = false;
            dividaAtiva.AdicionarMensagens(titulo.ObterMensagens());
            return null;
        }
        private Titulo GerarGuiaEmolumentoCartorioTituloFinanceiroCobrancaValida(DividaAtiva dividaAtiva, Titulo titulo, DateTime dataVencimento, int usuarioID)
        {
            var criterioCobrancaEmolumentoCartorio = ObterCriterioCobrancaEmolumentoCartorio(dividaAtiva, dividaAtiva.ObterTipoCriterioCobrancaEmolumentoCartorio());
            if (!dividaAtiva.EhValido) return null;

            var guia = new Guia(usuarioID, criterioCobrancaEmolumentoCartorio.Valor ?? 0, criterioCobrancaEmolumentoCartorio.AnoReferencia, criterioCobrancaEmolumentoCartorio, criterioCobrancaEmolumentoCartorio.NaturezaFinanceira, dataVencimento, NumeroParcela, EFormaPagamento.Boleto_Bancário);
            titulo.AdicionarGuia(guia);
            if (titulo.EhValido) return titulo;

            dividaAtiva.EhValido = false;
            dividaAtiva.AdicionarMensagens(titulo.ObterMensagens());
            return null;
        }
        private Titulo GerarBoletoEmolumentoCartorioTituloFinanceiroCobrancaValida(DividaAtiva dividaAtiva, Titulo titulo, UsuarioLogado usuarioLogado)
        {
            var guiaEmolumento = titulo.Guias.Last(g => g.CriterioCobranca.TipoCriterioCobrancaID == (int)dividaAtiva.ObterTipoCriterioCobrancaEmolumentoCartorio());
            GerarBoleto(dividaAtiva, new List<Guia> { guiaEmolumento }, dividaAtiva.ObterTipoCriterioCobrancaEmolumentoCartorio().Descricao(), usuarioLogado);
            return titulo;
        }
        private void GerarBoleto(DividaAtiva dividaAtiva, IEnumerable<Guia> guias, string mensagemCriterio, UsuarioLogado usuarioLogado)
        {
            var boleto = _boletoService.GerarBoletoBloqueandoSegundaViaManutencao(guias, dividaAtiva.ObterInteressado().Pessoa, dividaAtiva.ObterMensagemBoleto(), mensagemCriterio, usuarioLogado);
            if (boleto.EhValido) return;

            dividaAtiva.EhValido = false;
            dividaAtiva.AdicionarMensagens(boleto.ObterMensagens());
        }
        private CriterioCobranca ObterCriterioCobrancaEmolumentoCartorio(DividaAtiva dividaAtiva, ETipoCriterioCobranca tipoCriterioCobranca)
        {
            var criterioCobranca = ObterCriterioCobranca(dividaAtiva, tipoCriterioCobranca);
            if (!dividaAtiva.EhValido) return null;

            criterioCobranca.VerificaSePossuiValor();
            if (criterioCobranca.EhValido) return criterioCobranca;

            dividaAtiva.EhValido = false;
            dividaAtiva.AdicionarMensagens(criterioCobranca.ObterMensagens());
            return null;
        }
    }
}