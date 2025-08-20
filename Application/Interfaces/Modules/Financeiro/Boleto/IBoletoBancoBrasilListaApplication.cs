namespace Application.Interfaces.Modules.Financeiro.Boleto
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Lista;
    using System.Collections.Generic;
    using ViewModel.Financeiro.Boleto.BancoBrasil;

    public interface IBoletoBancoBrasilListaApplication : IBaseApplication<BoletoBancoBrasilLista>
    {
        BoletoBancoBrasilConsultaLista InserirBoletos(RetornoListaBoletosBB retorno, ConsultaListaBoletosBB consulta, UsuarioLogado usuarioLogado);
        int ObterTotalDeBoletosJaInseridos(ConsultaListaBoletosBB consultaBoleto);
        List<ConsultaBoletoAgendadoOuLiquidadoDetalheViewModel> ObterBoletosAgendadosOuLiquidadosNaoProcessados();
        void MarcarComoProcessadoNaoLiquidado(int boletoBancoBrasilListaID, string mensagem, UsuarioLogado usuarioLogado);
    }
}