namespace Domain.Logic.Interfaces.Service.Modules.Financeiro.DividaAtiva.Administrativa.Cobranca
{
    using System;
    using Domain.Logic.Entities.Autenticacao;
    using Architecture;
    using Entities.DividaAtiva;
    public interface IGerar2ViaBoletoDividaAtivaAdmService : IBaseService<Entities.DividaAtiva.DividaAtiva>
    {
        DividaAtiva Gerar(int dividaAtivaID, int boletoID, DateTime dataVencimento, UsuarioLogado usuarioLogado);
    }
}
