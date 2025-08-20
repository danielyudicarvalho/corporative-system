using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Application.Architecture;
using Application.Interfaces.Modules.Cadastro.Judicial;
using Application.ViewModel.Cadastro.Judicial;
using AutoMapper;
using Domain.Logic.Entities;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Cadastro.Judicial;
using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Judicial;
using Domain.Logic.Interfaces.Service.Modules.Cadastro.Judicial;

namespace Application.Logic.Cadastro.Judicial
{
    public class OrgaoJulgadorApplication : BaseApplication<OrgaoJulgador>, IOrgaoJulgadorApplication
    {
        private IOrgaoJulgadorRepository repository;
        private IOrgaoJulgadorService service;

        public OrgaoJulgadorApplication(IOrgaoJulgadorRepository repository, IOrgaoJulgadorService service)
        {
            this.repository = repository;
            this.service = service;
        }

        public List<SelectListItem> ObterSelectListAtivos()
        {
            return repository.ObterAtivos().Select(x => new SelectListItem
                {Text = x.Descricao, Value = x.OrgaoJulgadorID.ToString()}).ToList();
        }

        public List<Select2> ObterSelect2Ativos()
        {
            return repository.ObterAtivos().ToList().Select(x => new Select2(x.OrgaoJulgadorID,x.Descricao)).OrderBy(x=>x.text).ToList();
        }

        public OrgaoJulgadorViewModel Inserir(OrgaoJulgadorViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Inserir(Mapper.Map<OrgaoJulgador>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public void Cancelar(int orgaoJulgadorID, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Cancelar(orgaoJulgadorID, usuarioLogado);
        }
    }
}
