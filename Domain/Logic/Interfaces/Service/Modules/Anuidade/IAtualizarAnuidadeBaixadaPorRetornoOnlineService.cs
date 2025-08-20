namespace Domain.Logic.Interfaces.Service.Modules.Anuidade
{
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using System.Collections.Generic;

    public interface IAtualizarAnuidadeBaixadaPorRetornoOnlineService
    {
        List<Mensagem> Atualizar(UsuarioLogado usuarioLogado);
    }
}