namespace Application.Logic.Autenticacao
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Modules.Autenticacao;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public class GrupoAcessoPerfilApplication : BaseApplication<GrupoAcessoPerfil>, IGrupoAcessoPerfilApplication
    {
        private readonly IGrupoAcessoPerfilRepository _repository;

        public GrupoAcessoPerfilApplication(IGrupoAcessoPerfilRepository repository)
        {
            _repository = repository;
        }

        public List<SelectListItem> ObterPerfisAtivosPorGrupoAcesso(EGrupoPerfil grupoPerfilValorID)
        {
            return _repository.ObterPerfisAtivosPorGrupoAcesso(grupoPerfilValorID).GroupBy(perfil => perfil.PerfilID).Select(perfil => new SelectListItem { Text = perfil.First().Perfil.Nome, Value = perfil.Key.ToString() }).ToList();
        }
    }
}