namespace Application.Logic.GestaoDocumento
{
    using Architecture;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.GestaoDocumento;
    using Domain.Logic.Interfaces.Repository.Modules.GestaoDocumento;
    using Domain.Logic.Interfaces.Service.Modules.GestaoDocumento;
    using Interfaces.Modules.GestaoDocumento;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public class GeDocPalavraChaveApplication : BaseApplication<GeDocPalavraChave>, IGeDocPalavraChaveApplication
    {
        private readonly IGeDocPalavraChaveRepository _repository;
        private readonly IGeDocPalavraChaveService _service;

        public GeDocPalavraChaveApplication(IGeDocPalavraChaveRepository repository, IGeDocPalavraChaveService service)
        {
            _repository = repository;
            _service = service;
        }

        public List<Select2> ObterPalavrasAtivasPorDescricaoSelect2(Select2Query pesquisa)
        {
            return _repository.ObterPalavrasAtivasPorDescricao(pesquisa.q).ToList().Select(p => new Select2(p.GeDocPalavraChaveID, p.Descricao)).ToList();
        }

        public List<SelectListItem> ObterPalavrasAtivasSelectList()
        {
            return _repository.ObterPalavrasAtivas().ToList().Select(p => new SelectListItem { Text = p.Descricao, Value = p.GeDocPalavraChaveID.ToString() }).ToList();
        }

        public void Inserir(string descricao, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Inserir(descricao, usuarioLogado);
        }
    }
}