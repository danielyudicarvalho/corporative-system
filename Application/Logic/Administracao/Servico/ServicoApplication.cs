namespace Application.Logic.Administracao.Servico
{
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Architecture;
    using Application.Interfaces.Modules.Administracao.Servico;
    using Application.ViewModel.Administracao.Servico;
    using global::AutoMapper;
    using Commons.Util;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using Domain.Logic.Interfaces.Service.Modules.Administracao;
    using Domain.Logic.Entities.Administracao;
    public class ServicoApplication : BaseApplication<Servico>, IServicoApplication
    {

        private readonly IServicoService service;
        private readonly IServicoRepository repository;

        public ServicoApplication(IServicoRepository repository, IServicoService service)
        {
            this.repository = repository;
            this.service = service;
        }

        public ServicoViewModel Inserir(ServicoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Inserir(Mapper.Map<Servico>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            viewModel.ServicoID = Entidade.ServicoID;

            return viewModel;
        }

        public ServicoViewModel Editar(ServicoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Editar(Mapper.Map<Servico>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public ServicoViewModel Cancelar(int servicoID, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Cancelar(servicoID, usuarioLogado);

            var viewModel = Mapper.Map<ServicoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());

            return viewModel;
        }

        public ServicoViewModel ObterPorID(int servicoID)
        {
            return Mapper.Map<ServicoViewModel>(repository.ObterPorID(servicoID));
        }

        public InserirServicoAprovadorViewModel ObterParaInformarAprovadorPorID(int servicoID)
        {
            return Mapper.Map<InserirServicoAprovadorViewModel>(repository.ObterPorID(servicoID));
        }

        public InserirServicoAprovadorViewModel InserirAprovador(InserirServicoAprovadorViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.AdicionarAprovador(Mapper.Map<ServicoAprovador>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public InserirServicoAprovadorViewModel CancelarAprovador(int servicoID, int servicoAprovadorID, UsuarioLogado usuarioLogado)
        {
            Entidade = service.CancelarAprovador(servicoID,servicoAprovadorID, usuarioLogado);

            var viewModel = Mapper.Map<InserirServicoAprovadorViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());

            return viewModel;
        }

        public VisualizarServicoViewModel ObterParVisualizar(int servicoID)
        {
            return Mapper.Map<VisualizarServicoViewModel>(repository.ObterPorID(servicoID));
        }

        public List<SelectListItem> ObterServicosNoProcessoAdministrativo()
        {
            return repository.ObterServicosNoProcessoAdministrativo().Select(s => new SelectListItem { Text = $"{s.Descricao}/{s.Area.Descricao}", Value = s.ServicoID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public List<SelectListItem> ObterServicosNoDocumento()
        {
            return repository.ObterServicosNoDocumento().Select(s => new SelectListItem { Text = $"{s.Descricao}/{s.Area.Descricao}", Value = s.ServicoID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public List<SelectListItem> ObterServicosUtilizadosNoGeDoc()
        {
            return repository.ObterServicosUtilizadosNoGeDoc().Select(s => new SelectListItem { Text = $"{s.Descricao}/{s.Area.Descricao}", Value = s.ServicoID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public IList<SelectListItem> ObterServicosUtilizadosNoGeDocPermitidoNaConsultaPublica()
        {
            return repository.ObterServicosUtilizadosNoGeDocPermitidoNaConsultaPublica().ToList().Select(s => new SelectListItem { Text = $"{s.Descricao}/{s.Area.Descricao}", Value = s.ServicoID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public List<SelectListItem> ObterAreasDeServicosNoDocumento()
        {
            return repository.ObterServicosNoDocumento().Select(s => new SelectListItem { Text = s.Area.ToString(), Value = s.AreaID.ToString() }).OrderBy(x => x.Text).GroupBy(a => a.Value).Select(a => a.First()).ToList();
        }

        public List<SelectListItem> ObterServicosAtivosPFPJ()
        {
            return repository.ObterServicosAtivosPFPJ().ToList().Select(s => new SelectListItem
                {Text = s.Descricao.ToUpper(), Value = s.ServicoID.ToString()}).ToList();
        }

        public IEnumerable<Select2> ObterServicosAtivosPorDescricaoSelect2(Select2Query param)
        {
            return repository.ObterTodos().Where(s => s.SituacaoValorID == ESituacao.ATIVO
                                                                           && s.Descricao.ToLower().Contains(param.q.ToLower())).OrderBy(s => s.Descricao).Select(s => new Select2
            {
                id = s.ServicoID,
                text = s.Descricao
            });
        }

        public IEnumerable<Select2> ObterServicosAtivosPorAreaSelect2(Select2Query param, UsuarioLogado usuarioLogado)
        {
            var servicos = Enumerable.Empty<Select2>();
            if (usuarioLogado.UsuarioID == 0 || param == null || string.IsNullOrWhiteSpace(param.q.RemoveMascara()) || string.IsNullOrWhiteSpace(param.campoFiltro)) return servicos;

            param.q = param.q.RemoveMascara();
            var lista = repository.ObterServicosAtivosPorArea(param.campoFiltro.StrToInt32()).ToList().Where(x => x.Descricao.ToLower().Contains(param.q.ToLower())).OrderBy(s => s.DescricaoTarefaOuProcessoAdmOuSolicitacao).ThenBy(s => s.Descricao);

            return lista.Select(s => new Select2
            {
                id = s.ServicoID,
                text = $"{(string.IsNullOrWhiteSpace(s.DescricaoTarefaOuProcessoAdmOuSolicitacao) ? string.Empty : $"{s.DescricaoTarefaOuProcessoAdmOuSolicitacao} - ")}{s.Descricao}"
            });
        }

        public IEnumerable<Select2> ObterServicosAtivosDeProcessoAdministrativoPorAreaSelect2(Select2Query param, UsuarioLogado usuarioLogado)
        {
            var servicos = Enumerable.Empty<Select2>();
            if (usuarioLogado.UsuarioID == 0 || param == null || string.IsNullOrWhiteSpace(param.q.RemoveMascara()) || string.IsNullOrWhiteSpace(param.campoFiltro)) return servicos;

            param.q = param.q.RemoveMascara();
            return repository.ObterServicosAtivosDeProcessoAdministrativoPorArea(param.campoFiltro.StrToInt32()).ToList().Where(x => x.Descricao.ToLower().Contains(param.q.ToLower())).OrderBy(s => s.Descricao).Select(s => new Select2
            {
                id = s.ServicoID,
                text = s.Descricao
            });
        }

        public IEnumerable<Select2> ObterServicosAtivosPorAreaIDSelect2(int areaID, UsuarioLogado usuarioLogado)
        {
            var servicos = Enumerable.Empty<Select2>();
            if (usuarioLogado.UsuarioID == 0 || areaID == 0) return servicos;

            var lista = repository.ObterServicosAtivosPorArea(areaID).ToList().OrderBy(s => s.DescricaoTarefaOuProcessoAdmOuSolicitacao).ThenBy(s => s.Descricao);
            return lista.Select(s => new Select2
            {
                id = s.ServicoID,
                text = $"{(string.IsNullOrWhiteSpace(s.DescricaoTarefaOuProcessoAdmOuSolicitacao) ? string.Empty : $"{s.DescricaoTarefaOuProcessoAdmOuSolicitacao} - ")}{s.Descricao}"
            });
        }

        public List<SelectListItem> ObterServicosAtivosPorAreaIDSelectList(int areaID)
        {
            var lista = repository.ObterServicosAtivosPorArea(areaID).ToList().OrderBy(s => s.DescricaoTarefaOuProcessoAdmOuSolicitacao).ThenBy(s => s.Descricao);
            return lista.Select(s => new SelectListItem
            {
                Value = s.ServicoID.ToString(),
                Text = $"{(string.IsNullOrWhiteSpace(s.DescricaoTarefaOuProcessoAdmOuSolicitacao) ? string.Empty : $"{s.DescricaoTarefaOuProcessoAdmOuSolicitacao} - ")}{s.Descricao}"
            }).ToList();
        }

        public List<Select2> ObterServicosPorArea(int areaID, bool ehServicoExterno, int areaOrigemID, int usuarioID)
        {
            return repository.ObterServicosPorAreaTarefa(areaID, ehServicoExterno, areaOrigemID, usuarioID).ToList().Select(x => new Select2(x.ServicoID, x.Descricao)).ToList();
        }

        public IEnumerable<Select2> ObterServicosAtivosDeProcessoAdministrativoPorAreaSelect2(int areaID, UsuarioLogado usuarioLogado)
        {
            var servicos = Enumerable.Empty<Select2>();
            if (usuarioLogado.UsuarioID == 0 || areaID == 0) return servicos;

            return repository.ObterServicosAtivosDeProcessoAdministrativoPorArea(areaID).ToList().OrderBy(s => s.Descricao).Select(s => new Select2
            {
                id = s.ServicoID,
                text = s.Descricao
            });
        }

        public List<SelectListItem> ObterServicosQueGeraramBoleto()
        {
            return repository.ObterServicosQueGeraramBoleto().Select(s => new SelectListItem { Text = s.Descricao, Value = s.ServicoID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public List<SelectListItem> ObterServicosQueGeraramBoletoPorInteressado(int pessoaID)
        {
            return repository.ObterServicosQueGeraramBoletoPorInteressado(pessoaID).Select(s => new SelectListItem { Text = s.Descricao, Value = s.ServicoID.ToString() }).OrderBy(x => x.Text).ToList();
        }
    }
}