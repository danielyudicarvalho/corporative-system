namespace Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo
{
    using System;
    using Domain.Logic.Entities.Autenticacao;
    using Architecture;
    using Entities.DividaAtiva;
    public interface IAlterarDataTermoInicialDividaAtivaAdmService : IBaseService<DividaAtiva>
    {
        DividaAtiva AlterarDataTermoInicial(int dividaAtivaID, string justificativa, DateTime dataTermo, DateTime dataInicioJurus, UsuarioLogado usuarioLogado);
    }
}
