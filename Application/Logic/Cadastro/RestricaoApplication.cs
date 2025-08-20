namespace Application.Logic.Cadastro
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Architecture;
    using Application.Interfaces.Modules.Cadastro;
    using Application.ViewModel.Cadastro.Restricao;
    using global::AutoMapper;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro;
    public class RestricaoApplication : BaseApplication<Restricao>, IRestricaoApplication
    {
        private readonly IRestricaoService service;

        public RestricaoApplication(IRestricaoService service)
        {
            this.service = service;
        }

        public VisualizarRestricaoViewModel ObterPorID(int id)
        {
            Entidade = service.ObterPorID(id);

            var viewModel = Mapper.Map<VisualizarRestricaoViewModel>(Entidade);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public RestricaoViewModel Inserir(RestricaoViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Inserir(Mapper.Map<Restricao>(viewModel),nomeBanco,usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public RestricaoViewModel ObterParaEditar(int id)
        {
            Entidade = service.ObterPorID(id);

            var viewModel = Mapper.Map<RestricaoViewModel>(Entidade);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public RestricaoViewModel Editar(RestricaoViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Editar(Mapper.Map<Restricao>(viewModel), nomeBanco, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public FinalizarRestricaoViewModel Finalizar(FinalizarRestricaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Finalizar(viewModel.RestricaoID, viewModel.DataFinalizar ?? DateTime.MinValue, usuarioLogado);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public RestricaoViewModel Finalizar(int restricaoID, DateTime dataFinal, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Finalizar(restricaoID,dataFinal, usuarioLogado);
            var viewModel = Mapper.Map<RestricaoViewModel>(Entidade);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public RestricaoViewModel Cancelar(int restricaoID, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Cancelar(restricaoID, usuarioLogado);
            var viewModel = Mapper.Map<RestricaoViewModel>(Entidade);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public IList<SelectListItem> ObterAtivasSelectList()
        {
            throw new NotImplementedException();
        }
    }
}
