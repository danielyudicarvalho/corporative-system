namespace Domain.Logic.Interfaces.Service.Modules.Financeiro.DividaAtiva.Administrativa.Cobranca
{
    using System;
    using Architecture;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    public interface IBoletoCobrancaDividaAtivaAdmService : IBaseService<DividaAtiva>
    {
        DividaAtiva GerarBoletoDividaAtivaAdm(int dividaAtivaID,DateTime dataVencimento, UsuarioLogado usuarioLogado);
        DividaAtiva CancelarPagamentoDividaAtivaAdm(int dividaAtivaID, UsuarioLogado usuarioLogado);
    }
}