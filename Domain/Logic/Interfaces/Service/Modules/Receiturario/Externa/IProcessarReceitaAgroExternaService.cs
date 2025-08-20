using System.Collections.Generic;
using Commons.Util;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Receituario.Externa;
using Domain.Logic.Interfaces.Service.Architecture;

namespace Domain.Logic.Interfaces.Service.Modules.Receiturario.Externa
{
    public interface IProcessarReceitaAgroExternaService : IBaseService<ReceitaAgroExterna>
    {
        List<Mensagem> ProcessarReceitas(int quantidadeRegistros, UsuarioLogado usuarioLogado);

        List<Mensagem> ProcessarReceitasQueForamValidadasNoWbsIagro(List<ReceitaAgroExterna> receitas,UsuarioLogado usuarioLogado);

        List<Mensagem> ReprocessarReceitas(int quantidadeRegistros, UsuarioLogado usuarioLogado);

        ReceitaAgroExterna ReprocessarReceita(int receitaAgroExternaID, UsuarioLogado usuarioLogado);

    }
}
