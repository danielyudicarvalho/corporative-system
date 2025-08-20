namespace Application.Logic.Cadastro.Calendario
{
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Calendario;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Architecture;
    using Application.Interfaces.Modules.Cadastro.Calendario;
    using Application.ViewModel.Cadastro.Calendario;
    using global::AutoMapper;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using Domain.Logic.Entities.Cadastro.Calendario;
    public class CalendarioApplication : BaseApplication<Calendario>, ICalendarioApplication
    {
        private ICalendarioRepository repository;
        private readonly ICalendarioService service;

        public CalendarioApplication(ICalendarioRepository repository, ICalendarioService service)
        {
            this.repository = repository;
            this.service = service;
        }

        public CalendarioViewModel Inserir(CalendarioViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Inserir(Mapper.Map<Calendario>(viewModel), usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public CalendarioViewModel ObterParaEditar(int id)
        {
            Entidade = service.ObterParaEditar(id);
            var viewModel =  Mapper.Map<CalendarioViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public CalendarioViewModel Editar(CalendarioViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Editar(Mapper.Map<Calendario>(viewModel), usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public VisualizarCalendarioViewModel Cancelar(int id, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Cancelar(id, usuarioLogado);
            var viewModel = Mapper.Map<VisualizarCalendarioViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarCalendarioViewModel ObterParaVisualizar(int id)
        {
            return Mapper.Map<VisualizarCalendarioViewModel>(repository.ObterPorID(id));
        }

        public VisualizarCalendarioViewModel ObterValidoParaAtualizacaoCadastralNaoRespondido(UsuarioLogado usuarioLogado)
        {
            Entidade = repository.ObterValidoParaAtualizacaoCadastralNaoRespondidoPorPessoaID(usuarioLogado.PerfilID,
                usuarioLogado.PessoaID);

            return Mapper.Map<VisualizarCalendarioViewModel>(Entidade);
        }

        public VisualizarCalendarioViewModel ObterValidoPorTipoEPrefil(ETipoCalendario tipo, int perfilID)
        {
            Entidade = repository.ObterValidoPorTipoEPefilId(tipo,perfilID);
            return Mapper.Map<VisualizarCalendarioViewModel>(Entidade);
        }

        public VisualizarCalendarioViewModel ObterValidoPorTipo(ETipoCalendario tipo)
        {
            Entidade = repository.ObterValidoPorTipo(tipo);
            return Mapper.Map<VisualizarCalendarioViewModel>(Entidade);
        }

        public IList<SelectListItem> ObterValidoPorTipos(ETipoCalendario[] tipos)
        {
            return repository.ObterValidosPorTipos(tipos).ToList().Select(x => new SelectListItem
                                                                                            {Text = x.ToString(), Value = x.CalendarioID.ToString()}).ToList();
        }
    }
}
