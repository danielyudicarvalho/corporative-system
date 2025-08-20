namespace Application.Interfaces.Modules.Financeiro.Boleto
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro.Boleto;
    using Domain.Logic.Entities.Financeiro.Poco;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB;
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using ViewModel.Financeiro;
    using ViewModel.Financeiro.Boleto;
    using ViewModel.Financeiro.Boleto.BancoBrasil;
    using ViewModel.Financeiro.ContaBancaria;

    public interface IBoletoApplication : IBaseApplication<Boleto>
    {
        int? ObterBoletoIDPorNossoNumero(string nossoNumero);
        VisualizarBoletoViewModel ObterPorNossoNumero(string nossoNumero);
        EmissorDeRelatorio EmitirRelatorioBoletosBaixados(ConsultaBoletoBaixadoViewModel consultaBoletoBaixado);
        EmissorDeRelatorio EmitirRelatorioReciboBoletoQuite(string nossoNumero);
        ConsultaBoletoBaixadoPoco PodeEmitirRelatorioBoletosBaixados(ConsultaBoletoBaixadoViewModel consultaBoletoBaixado);
        BoletoViewModel ObterOuGerarBoletoParaImpressao(int tituloID, int numeroParcela, UsuarioLogado usuarioLogado);

        BoletoViewModel ObterOuGerarBoletoParaImpressaoBloqueandoSegundaViaManutencao(int tituloID, int numeroParcela, UsuarioLogado usuarioLogado);

        void GerarSegundaVia(int boletoID, UsuarioLogado usuarioLogado);
        List<ResultadoConsultaBoletoViewModel> ObterParcelasPorNossoNumero(string nossoNumero);
        void BaixarBoletoPorArquivoRetorno(Action<int, int, int, string, Boleto> atualizacaoProcessamento, List<ArquivoRetornoCaixaViewModel> arquivos, UsuarioLogado usuarioLogado);
        GerarRelatorioRetornoBoletoViewModel GerarRelatorioRetornoPorPeriodo(GerarRelatorioRetornoBoletoViewModel viewModel);
        GerarRelatorioRetornoBoletoViewModel GerarRelatorioRetornoPorNossoNumero(GerarRelatorioRetornoBoletoViewModel viewModel);
        List<SelectListItem> ObterManuaisPorTipoCriterioPagadorPessoaID(ETipoCriterioCobranca[] tiposCriterioCobranca, int pessoaID);
        VisualizarBoletoViewModel ObterPorID(int boletoID);
        List<ResultadoConsultaContaBancariaViewModel> ObterContasBancariasDeBoletosPendentesNaoVencidosDoBancoDoBrasil();
        int? ObterCodigoConvenioPorNossoNumero(string nossoNumero);
        void BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(ConsultaBoletoAgendadoOuLiquidadoDetalheViewModel boletoLista, RetornoBoletoDetalheBB boletoDetalhe, UsuarioLogado usuarioLogado);
        void BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(string nossoNumero, RetornoBoletoDetalheBB boletoDetalhe, UsuarioLogado usuarioLogado);
        BoletoViewModel CancelarBaixaPorRetornoOnLine(int boletoID, UsuarioLogado usuarioLogado);

        IList<ResultadoBoletoEmAbertoViewModel> ObterBoletosEmAberto(int? pagadorPessoaID,UsuarioLogado usuarioLogado);
    }
}