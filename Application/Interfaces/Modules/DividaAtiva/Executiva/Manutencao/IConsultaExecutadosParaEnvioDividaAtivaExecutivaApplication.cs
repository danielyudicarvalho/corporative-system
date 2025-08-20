namespace Application.Interfaces.Modules.DividaAtiva.Executiva.Manutencao
{
    using Architecture;
    using ViewModel.DividaAtiva.Executiva.Envio;

    public interface IConsultaExecutadosParaEnvioDividaAtivaExecutivaApplication : IBasePaginacaoApplication<ConsultaExecutadoEnviarProcessoExecucaoFiscalViewModel>
    {
        EnviarProcessoExecucaoFiscalViewModel ObterParaEnviarProcessoParaExecucaoFiscal(int pessoaID);
    }
}