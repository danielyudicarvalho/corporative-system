namespace Domain.Logic.Interfaces.Service.Modules.Financeiro.DividaAtiva.Executiva
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.DividaAtiva.Executiva;
    using System;

    public interface IGerar2ViaBoletoDividaAtivaCobrancaExecucaoFiscalService :IBaseService<DividaAtivaCobrancaExecucaoFiscal>
    {
        DividaAtivaCobrancaExecucaoFiscal Gerar2Via(int dividaAtivaCobrancaExecucaoFiscalID, int boletoID, DateTime dataVencimento, UsuarioLogado usuarioLogado);
    }
}