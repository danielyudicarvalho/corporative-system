namespace Domain.Logic.Interfaces.Service.Modules.Financeiro.DividaAtiva.Executiva
{
    using System;
    using Architecture;
    using Entities.Autenticacao;
    using Entities.DividaAtiva.Executiva;

    public interface IGerarBoletoDividaAtivaCobrancaExecucaoFiscalService : IBaseService<DividaAtivaCobrancaExecucaoFiscal>
    {
        DividaAtivaCobrancaExecucaoFiscal GerarBoleto(int dividaAtivaCobrancaExecucaoFiscalID, DateTime dataVencimento, UsuarioLogado usuarioLogado);
        DividaAtivaCobrancaExecucaoFiscal GerarBoletoHonorariosSucumbencia(int dividaAtivaCobrancaExecucaoFiscalID, DateTime dataVencimento, UsuarioLogado usuarioLogado);
    }
}