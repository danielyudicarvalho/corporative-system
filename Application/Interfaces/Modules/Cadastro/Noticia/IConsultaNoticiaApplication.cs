using System.Collections.Generic;
using Application.Interfaces.Architecture;
using Application.ViewModel.Cadastro.Noticia;

namespace Application.Interfaces.Modules.Cadastro.Noticia
{
    public interface IConsultaNoticiaApplication : IBasePaginacaoApplication<ConsultaNoticiaViewModel>
    {
        NoticiaViewModel ObterPorID(int noticiaID);
        IEnumerable<ApresentacaoNoticiaViewModel> ObterNoticiasParaApresentacaoPorPerfilID(int perfilID);
    }
}
