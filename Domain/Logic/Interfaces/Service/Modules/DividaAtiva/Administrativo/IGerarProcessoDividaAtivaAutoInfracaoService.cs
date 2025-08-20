namespace Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Entities.Processo.AutoInfracao;
    using System;
    public interface IGerarProcessoDividaAtivaAutoInfracaoService : IBaseService<DividaAtiva>
    {
        ProcessoAutoInfracao ObterParaGerarProcessoDividaAtivaOuDevolverParaInstrucao(int processoAutoInfracaoID);
        DateTime CalcularDataTermoInicialDividaAtiva(DateTime data);
        DividaAtivaAI ValoresDataPrescricaoDividaAtiva(DateTime dataTermoInicial, DateTime dataAutuacao, decimal valorMulta);
        decimal ObterValorMulta(int processoAutoInfracaoID);
        DividaAtiva Gerar(int processoAutoInfracaoID, DateTime dataTermoInicial, UsuarioLogado usuarioLogado);
        DividaAtiva RevisaoDecisao(int dividaAtivaID, UsuarioLogado usuarioLogado);
    }
}