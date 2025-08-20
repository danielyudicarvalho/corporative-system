namespace Application.Logic.Cadastro.Cartorio
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Architecture;
    using Application.Interfaces.Modules.Cadastro.Cartorio;
    using Application.ViewModel.Cadastro.Cartorio;
    using global::AutoMapper;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    public class CartorioApplication : BaseApplication<Cartorio>, ICartorioApplication
    {

        private readonly ICartorioRepository repository;
        private readonly ICartorioService service;

        public CartorioApplication(ICartorioRepository repository, ICartorioService service)
        {
            this.repository = repository;
            this.service = service;
        }

        public List<SelectListItem> ObterSelectListAtivos()
        {
            return repository.ObterAtivos().Select(x => new SelectListItem
                { Text = x.Nome, Value = x.CartorioID.ToString() }).ToList();
        }

        public List<Select2> ObterSelect2Ativos()
        {
            return repository.ObterAtivos().ToList().Select(x => new Select2(x.CartorioID, x.Nome)).ToList();
        }

        public CartorioViewModel Inserir(CartorioViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Inserir(Mapper.Map<Cartorio>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());

            return viewModel;
        }

        public void Cancelar(int cartorioID, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Cancelar(cartorioID, usuarioLogado);
        }
    }
}
