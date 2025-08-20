namespace Application.Logic.Administracao
{
    using Application.ViewModel.Administracao.Area.Visualizar;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using Domain.Logic.Interfaces.Service.Modules.Administracao;
    using global::AutoMapper;
    using Interfaces.Modules.Administracao.Area;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Administracao;
    using ViewModel.Administracao.Area;
    using area = Domain.Logic.Entities.Administracao;
    public class AreaApplication : BaseApplication<area.Area>, IAreaApplication
    {
        private readonly IAreaRepository repository;
        private readonly IAreaService service;
        public AreaApplication(IAreaRepository repository, IAreaService service)
        {
            this.repository = repository;
            this.service = service;
        }

        public VisualizarAreaViewModel ObterParaVisualizar(int id)
        {
            return Mapper.Map<VisualizarAreaViewModel>(repository.ObterPorID(id));
        }

        public VisualizarAreaViewModel InserirCargo(InserirAreaCargoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.InserirCargo(Mapper.Map<area.AreaCargo>(viewModel), usuarioLogado);

            var viewModelVisualizar = Mapper.Map<VisualizarAreaViewModel>(Entidade);
            viewModelVisualizar.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModelVisualizar;
        }

        public VisualizarAreaViewModel CancelarCargo(int id, int cargoID, UsuarioLogado usuarioLogado)
        {
            Entidade = service.CancelarCargo(id,cargoID, usuarioLogado);

            var viewModelVisualizar = Mapper.Map<VisualizarAreaViewModel>(Entidade);
            viewModelVisualizar.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModelVisualizar;
        }

        public List<SelectListItem> ObterAreasOrigemNoProcessoAdministrativo()
        {
            return repository.ObterAreasOrigemNoProcessoAdministrativo().ToList().Select(a => new SelectListItem { Text = a.DescricaoComSigla, Value = a.AreaID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public List<SelectListItem> ObterAreasAtuaisNoProcessoAdministrativo()
        {
            return repository.ObterAreasAtuaisNoProcessoAdministrativo().ToList().Select(a => new SelectListItem { Text = a.DescricaoComSigla, Value = a.AreaID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public List<SelectListItem> ObterAreasInteressadasNoProcessoAdministrativo()
        {
            return repository.ObterAreasInteressadasNoProcessoAdministrativo().ToList().Select(a => new SelectListItem { Text = a.DescricaoComSigla, Value = a.AreaID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public List<AreaViewModel> ObterAreasAtivasDiferenteDaAreaID(int areaID)
        {
            return Mapper.Map<List<AreaViewModel>>(repository.ObterAreasAtivasDiferenteDaAreaID(areaID).OrderBy(x => x.Descricao));
        }

        public List<SelectListItem> ObterAreasAtivasVinculadasAoUsuario(int pessoaID)
        {
            return ObterAreasAtivasVinculadasAoUsuario(pessoaID, null);
        }

        public List<SelectListItem> ObterAreasVinculadasAControleDePostagemNoProcessoAdm()
        {
            return repository.ObterAreasVinculadasAControleDePostagemNoProcessoAdm().ToList().Select(a => new SelectListItem { Text = a.DescricaoComSigla, Value = a.AreaID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public List<SelectListItem> ObterAreasVinculadasARelatorioDePostagemNoProcessoAdm()
        {
            return repository.ObterAreasVinculadasARelatorioDePostagemNoProcessoAdm().ToList().Select(a => new SelectListItem { Text = a.DescricaoComSigla, Value = a.AreaID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public List<SelectListItem> ObterAreasAtivasVinculadasAoUsuarioComAreaSelecionada(int pessoaID, int areaSelecionadaID)
        {
            return ObterAreasAtivasVinculadasAoUsuario(pessoaID, areaSelecionadaID);
        }

        public IEnumerable<Select2> ObterAreasAtivasSelect2Query(Select2Query param, int usuarioLogadoID)
        {
            var areas = Enumerable.Empty<Select2>();

            if (usuarioLogadoID == 0 || string.IsNullOrWhiteSpace(param?.q.RemoveMascara())) return areas;

            param.q = param.q.RemoveMascara();
            areas = repository.ObterAreasAtivasPorDescricaoOuSigla(param.q).ToList().Select(a => new Select2(a.AreaID, a.DescricaoComSigla));
            return areas;
        }

        public IEnumerable<Select2> ObterAreasFilhasAtivasSelect2(int areaID, int usuarioLogadoID)
        {
            var areas = Enumerable.Empty<Select2>();
            if (usuarioLogadoID == 0 || areaID == 0) return areas;

            areas = repository.ObterAreasFilhasAtivas(areaID).ToList().Select(a => new Select2(a.AreaID, a.DescricaoComSigla));
            return areas;
        }

        public List<SelectListItem> ObterAreasUtilizadasNoGeDoc()
        {
            return repository.ObterAreasUtilizadasNoGeDoc().ToList().Select(t => new SelectListItem { Text = t.DescricaoComSigla, Value = t.AreaID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public List<SelectListItem> ObterAreasFilhasAtivas(int areaID)
        {
            return repository.ObterAreasFilhasAtivas(areaID).ToList().Select(t => new SelectListItem { Text = t.DescricaoComSigla, Value = t.AreaID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public List<Select2> ObterAreasDestinoTarefa(Select2Query query)
        {
            var areas = new List<Select2>();

            if(string.IsNullOrWhiteSpace(query?.q.RemoveMascara())) return areas;

            query.q = query.q.RemoveMascara();
            areas = repository.ObterAreasAtivasPorDescricaoOuSigla(query.q).Where(a=>a.TarefasOrigem.Any()).ToList().Select(a => new Select2(a.AreaID, a.DescricaoComSigla)).ToList();
            return areas;
        }

        public List<SelectListItem> ObterAreasFilhasQuePossuaTarefaDestino(int areaID)
        {
            return repository.ObterAreasFilhasQuePossuaTarefaDestino(areaID).ToList().Select(t => new SelectListItem { Text = t.DescricaoComSigla, Value = t.AreaID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public List<SelectListItem> ObterAreasFilhasQuePossuaTarefaOrigem(int areaID)
        {
            return repository.ObterAreasFilhasQuePossuaTarefaOrigem(areaID).ToList().Select(t => new SelectListItem { Text = t.DescricaoComSigla, Value = t.AreaID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public List<Select2> ObterDestinosTarefaPorAreaID(int areaID)
        {
            return repository.ObterPorID(areaID).AreasDestinoTarefaAtivas.ToList()
                .Select(x => new Select2(x.AreaID, x.DescricaoComSigla)).ToList();
        }

        public IList<SelectListItem> ObterAreasUtilizadosNoGeDocPermitidoNaConsultaPublica()
        {
          return   repository.ObterAreasUtilizadosNoGeDocPermitidoNaConsultaPublica().ToList().Select(t => new SelectListItem { Text = t.DescricaoComSigla, Value = t.AreaID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public List<Select2> ObterPorModalidadeCursoValorID(int modalidadeValorID)
        {
            return repository.ObterAreaPorModalidade(modalidadeValorID).ToList()
                .Select(x => new Select2(x.AreaID, x.DescricaoComSigla)).ToList();
        }

        public List<Select2> ObterPorFinalidadeReuniaoValorID(int finalidadeReuniaoValorID)
        {
            return repository.ObterPorFinalidadeReuniao(finalidadeReuniaoValorID).ToList()
                .Select(x => new Select2(x.AreaID, x.DescricaoComSigla)).ToList();
        }

        public IList<SelectListItem> ObterAreasQueEstaoVinculadasEstruturaBasica()
        {
            return repository.ObterAreasQueEstaoVinculadasEstruturaBasica().ToList().Select(t => new SelectListItem { Text = t.DescricaoComSigla, Value = t.AreaID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public IList<SelectListItem> ObterAtivasQuePossuamCargosDaEstruturaBasica()
        {
            return repository.ObterAtivasQuePossuamCargosDaEstruturaBasica().ToList().Select(t => new SelectListItem { Text = t.DescricaoComSigla, Value = t.AreaID.ToString() }).OrderBy(x => x.Text).ToList();
        }
        public List<SelectListItem> ObterAreasOrigemTarefaPorDestino(Select2Query query)
        {
            return repository.ObterAreasOrigemTarefaPorDestino(query.q, query.campoFiltro.StrToInt32()).ToList().Select(t => new SelectListItem { Text = t.DescricaoComSigla, Value = t.AreaID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public List<SelectListItem> ObterAreaESuasFilhasAtivas(int areaID)
        {
            return repository.ObterAreaESuasFilhasAtivas(areaID).ToList().Select(t => new SelectListItem { Text = t.DescricaoComSigla, Value = t.AreaID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public List<SelectListItem> ObterAreasQuePossuamAlcadasDeAprovacoesSelectList()
        {
            return repository.ObterAreasQuePossuamAlcadasDeAprovacoes().ToList().Select(t => new SelectListItem { Text = t.DescricaoComSigla, Value = t.AreaID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public List<SelectListItem> ObterAreasQuePessoaNaoEstaVinculada(int pessoaID)
        {
            return repository.ObterAreasQuePessoaNaoEstaVinculada(pessoaID).ToList().Select(t => new SelectListItem { Text = t.DescricaoComSigla, Value = t.AreaID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public List<SelectListItem> ObterAreasQueColaboradorNaoEstaVinculado(int colaboradorID)
        {
            return repository.ObterAreasQueColaboradorNaoEstaVinculado(colaboradorID).ToList().Select(t => new SelectListItem { Text = t.DescricaoComSigla, Value = t.AreaID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public AreaViewModel ObterAreaPorID(int areaID)
        {
            return Mapper.Map<AreaViewModel>(repository.ObterPorID(areaID));
        }

        private List<SelectListItem> ObterAreasAtivasVinculadasAoUsuario(int pessoaID, int? areaSelecionadaID)
        {
            var lista = new List<SelectListItem>();

            var areas = repository.ObterAreasAtivasVinculadasAPessoaID(pessoaID).ToList();

            foreach (var area in areas)
            {
                lista.Add(new SelectListItem { Text = area.DescricaoComSigla, Value = area.AreaID.ToString(), Selected = area.AreaID == areaSelecionadaID });
            }

            return lista.OrderBy(x => x.Text).ToList();
        }

        public List<AreaViewModel> ObterAreasAtivasQueContenhamPessoaAreaValidaComUsuarioAtivo()
        {
            return Mapper.Map<List<AreaViewModel>>(repository.ObterAreasAtivasQueContenhamPessoaAreaValidaComUsuarioAtivo());
        }

        public void Cancelar(int areaID, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Cancelar(areaID, usuarioLogado);
        }

        public List<AreaViewModel> ObterAreasAtivas()
        {
            return Mapper.Map<List<AreaViewModel>>(repository.ObterAreasAtivas());
        }

        public List<SelectListItem> ObterAreasAtivasSelectList()
        {
            return repository.ObterAreasAtivas().ToList().Select(t => new SelectListItem { Text = t.DescricaoComSigla, Value = t.AreaID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public EditarOuInserirAreaViewModel Inserir(EditarOuInserirAreaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Inserir(Mapper.Map<area.Area>(viewModel), usuarioLogado: usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EditarOuInserirAreaViewModel ObterParaEditar(int areaID)
        {
            Entidade = service.ObterParaEditar(areaID);

            var viewModel = Mapper.Map<EditarOuInserirAreaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EditarOuInserirAreaViewModel Editar(EditarOuInserirAreaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Editar(Mapper.Map<area.Area>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public List<AreaViewModel> ObterAreasPaiAtivas()
        {
            return Mapper.Map<List<AreaViewModel>>(repository.ObterAreasPaiAtivas());
        }

        public List<AreaViewModel> ObterLotacoesColaboradores()
        {
            return Mapper.Map<List<AreaViewModel>>(repository.ObterLotacoesColaboradores());
        }

      
    }
}