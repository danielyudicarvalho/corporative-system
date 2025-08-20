namespace Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto
{
    using Architecture;
    using Entities.Financeiro.Boleto.BancoBrasil;
    using Entities.Financeiro.Poco.Boleto.BB.Lista;
    using System.Collections.Generic;

    public interface IBoletoBancoBrasilListaRepository : IBaseRepositorio<BoletoBancoBrasilLista>
    {
        bool InserirLista(List<BoletoBancoBrasilLista> boletos);
        int ObterTotalDeBoletosJaInseridos(ConsultaListaBoletosBB consultaBoleto);
        List<BoletoBancoBrasilLista> ObterBoletosAgendadosOuLiquidadosNaoProcessados();
    }
}