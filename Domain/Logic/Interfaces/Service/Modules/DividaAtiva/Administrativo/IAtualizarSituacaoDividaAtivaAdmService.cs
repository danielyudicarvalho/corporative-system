namespace Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using System;

    public interface IAtualizarSituacaoDividaAtivaAdmService : IBaseService<DividaAtiva>
    {
        void AtualizarSituacao(Action<DividaAtiva, int, int> atualizacao, Action<string> fimAtualizacao, UsuarioLogado usuarioLogado);
    }
}