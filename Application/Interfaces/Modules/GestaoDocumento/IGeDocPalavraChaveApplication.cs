namespace Application.Interfaces.Modules.GestaoDocumento
{
    using Architecture;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.GestaoDocumento;
    using System.Collections.Generic;
    using System.Web.Mvc;

    public interface IGeDocPalavraChaveApplication : IBaseApplication<GeDocPalavraChave>
    {
        List<Select2> ObterPalavrasAtivasPorDescricaoSelect2(Select2Query pesquisa);
        List<SelectListItem> ObterPalavrasAtivasSelectList();
        void Inserir(string descricao, UsuarioLogado usuarioLogado);
    }
}