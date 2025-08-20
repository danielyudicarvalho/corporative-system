namespace Application.Interfaces.Modules.Anuidade
{
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using System.Collections.Generic;

    public interface IAtualizarAnuidadeBaixadaPorRetornoOnlineApplication
    {
        List<Mensagem> Atualizar(UsuarioLogado usuarioLogado);
    }
}