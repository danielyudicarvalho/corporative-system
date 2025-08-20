namespace Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using System;

    public interface IProtestoDividaAtivaAdmService : IBaseService<DividaAtiva>
    {
        DividaAtiva EnviarParaProtesto(int dividaAtivaID, DateTime dataEnvioProtesto, UsuarioLogado usuarioLogado);
        DividaAtiva InformarCartorioEDataProtesto(int dividaAtivaID, DateTime dataProtesto,int cartorioID, UsuarioLogado usuarioLogado);
        DividaAtiva InformarDataPagamentoCartorio(int dividaAtivaID, DateTime dataPagamentoCartorio, UsuarioLogado usuarioLogado);
        DividaAtiva CancelarProtesto(int dividaAtivaID, UsuarioLogado usuarioLogado);
    }
}