namespace Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using Entities.Financeiro;
    using Entities.Financeiro.Boleto;
    using Entities.Financeiro.Poco;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public interface IBoletoService : IBaseService<Boleto>
    {
        Boleto GerarBoleto(IEnumerable<Guia> guias, Pessoa pessoa, string mensagem, string mensagemCriterio, UsuarioLogado usuarioLogado);
        Boleto GerarBoleto(IEnumerable<Guia> guias, Pessoa pessoa, DateTime dataVencimento, string mensagem,string mensagemCriterio, UsuarioLogado usuarioLogado);
        ConsultaBoletoBaixadoPoco PodeEmitirRelatorioBoletosBaixados(ConsultaBoletoBaixadoPoco consultaBoletoBaixado);
        Boleto GerarSegundaVia(int boletoID, UsuarioLogado usuarioLogado);
        Boleto GerarSegundaVia(DateTime dataVencimento, int boletoID, UsuarioLogado usuarioLogado);
        Boleto ObterPorNossoNumero(string nossoNumero);
        Boleto ObterOuGerarBoletoParaImpressao(int tituloID, int numeroParcela, UsuarioLogado usuarioLogado);
        Boleto ObterOuGerarBoletoParaImpressaoBloqueandoImpressaoManutencao(int tituloID, int numeroParcela, UsuarioLogado usuarioLogado);
        Boleto ObterOuGerarBoletoParaImpressaoBloqueandoSegundaViaManutencao(int tituloID, int numeroParcela, UsuarioLogado usuarioLogado);
        Boleto GerarBoletoBloqueandoImpressaoManutencao(IEnumerable<Guia> guias, Pessoa pessoa, string mensagem, string mensagemCriterio, UsuarioLogado usuarioLogado);
        Boleto GerarBoletoBloqueandoImpressaoManutencao(IEnumerable<Guia> guias, Pessoa pessoa,DateTime dataVencimento, string mensagem, string mensagemCriterio, UsuarioLogado usuarioLogado);
        Boleto GerarBoletoBloqueandoSegundaViaManutencao(IEnumerable<Guia> guias, Pessoa pessoa, DateTime dataVencimento, string mensagemCriterio, UsuarioLogado usuarioLogado);
        Boleto GerarBoletoBloqueandoSegundaViaManutencao(IEnumerable<Guia> guias, Pessoa pessoa, string mensagem, string mensagemCriterio, UsuarioLogado usuarioLogado);
        Boleto GerarBoletoBloqueandoSegundaViaManutencao(IEnumerable<Guia> guias, Pessoa pessoa, DateTime dataVencimento, string mensagem, string mensagemCriterio, UsuarioLogado usuarioLogado);
        IQueryable<Boleto> ObterBoletosBaixadosPorRetornoOnlineParaBaixarParcelaAnuidade();
        Boleto AtualizarParaRotinaExecutada(string nossoNumero, int usuarioID);
        Boleto ObterParaGerarBoletoNet(int boletoID, UsuarioLogado usuarioLogado);
        Boleto CancelarBaixaPorRetornoOnLine(int boletoID, UsuarioLogado usuarioLogado);
    }
}