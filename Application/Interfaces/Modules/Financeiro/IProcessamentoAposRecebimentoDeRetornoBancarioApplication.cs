namespace Application.Interfaces.Modules.Financeiro
{
    using System.Collections.Generic;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    public interface IProcessamentoAposRecebimentoDeRetornoBancarioApplication
    {
        List<Mensagem> Processar(UsuarioLogado usuarioLogado);
    }
}