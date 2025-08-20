namespace Application.Logic.SistemaLegado.Art
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes.Galera;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Galera;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Art;
    using Domain.Logic.Interfaces.Service.Modules.SistemaLegado.Art;
    using global::AutoMapper;
    using Interfaces.Modules.SistemaLegado.Art;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Atendimento.Certidao.PF;
    using ViewModel.SistemaLegado.Art;
    using ViewModel.SistemaLegado.Art.Visualizar;

    public class ArtSistemaLegadoApplication : BaseApplication<ArtSistemaLegado>, IArtSistemaLegadoApplication
    {
        private readonly IArtSistemaLegadoService _service;
        private readonly IAtividadeArtSistemaLegadoRepository _atividadeArtSistemaLegadoRepository;
        private readonly IClassificacaoArtSistemaLegadoRepository _classificacaoArtSistemaLegadoRepository;
        private readonly INivelArtSistemaLegadoRepository _nivelArtSistemaLegadoRepository;
        private readonly IUnidadeMedidaArtSistemaLegadoRepository _unidadeMedidaArtSistemaLegadoRepository;
        private readonly IArtSistemaLegadoRepository _repository;

        public ArtSistemaLegadoApplication(IArtSistemaLegadoService service, IAtividadeArtSistemaLegadoRepository atividadeArtSistemaLegadoRepository, IClassificacaoArtSistemaLegadoRepository classificacaoArtSistemaLegadoRepository, INivelArtSistemaLegadoRepository nivelArtSistemaLegadoRepository,
            IUnidadeMedidaArtSistemaLegadoRepository unidadeMedidaArtSistemaLegadoRepository, IArtSistemaLegadoRepository repository)
        {
            _service = service;
            _atividadeArtSistemaLegadoRepository = atividadeArtSistemaLegadoRepository;
            _classificacaoArtSistemaLegadoRepository = classificacaoArtSistemaLegadoRepository;
            _nivelArtSistemaLegadoRepository = nivelArtSistemaLegadoRepository;
            _unidadeMedidaArtSistemaLegadoRepository = unidadeMedidaArtSistemaLegadoRepository;
            _repository = repository;
        }

        public void ObterPorNumeroECpfProfissional(string numero, string cpf)
        {
            Entidade = _service.ObterPorNumeroECpfProfissional(numero, cpf);
        }

        public void ObterPorNumero(string numero)
        {
            Entidade = _service.ObterPorNumero(numero);
        }

        public VisualizarArtSistemaLegadoViewModel ObterPorID(long artID)
        {
            Entidade = _service.ObterPorID(artID);

            var viewModel = Mapper.Map<VisualizarArtSistemaLegadoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarArtSistemaLegadoViewModel ObterParaVisualizarPorProfissional(long artID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterParaVisualizarPorProfissionalEmpresa(artID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarArtSistemaLegadoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EditarInserirArtSistemaLegadoViewModel ObterParaEditar(long artID)
        {
            Entidade = _service.ObterParaEditar(artID);

            var viewModel = Mapper.Map<EditarInserirArtSistemaLegadoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EditarInserirArtSistemaLegadoViewModel Alterar(EditarInserirArtSistemaLegadoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Alterar(Mapper.Map<ArtSistemaLegado>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return Entidade.EhValido ? viewModel : ConfigurarViewModelAposErroAoInserirOuEditar(viewModel);
        }

        public EditarInserirArtSistemaLegadoViewModel Inserir(EditarInserirArtSistemaLegadoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Inserir(Mapper.Map<ArtSistemaLegado>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return Entidade.EhValido ? viewModel : ConfigurarViewModelAposErroAoInserirOuEditar(viewModel);
        }

        public List<NovaCertidaoCatArtViewModel> ObterArtsBaixadasParaEmissaoCatPorCpfDoProfissional(string cpf)
        {
            return Mapper.Map<List<NovaCertidaoCatArtViewModel>>(_repository.ObterArtsPorSituacaoECpfDoProfissional(ESituacaoArtGalera.BAIXADA, cpf));
        }

        public List<SelectListItem> ObterUnidadeMedidasSelectListItem()
        {
            return _unidadeMedidaArtSistemaLegadoRepository.ObterTodos().OrderBy(u => u.Codigo).ToList().Select(u => new SelectListItem
            {
                Value = u.Codigo.ToString(),
                Text = $"{u.Codigo} - {u.Descricao}"
            }).ToList();
        }

        public List<SelectListItem> ObterNiveisSelectListItem()
        {
            return _nivelArtSistemaLegadoRepository.ObterTodos().OrderBy(n => n.Codigo).ToList().Select(n => new SelectListItem
            {
                Value = n.Codigo.ToString(),
                Text = $"{n.Codigo} - {n.Nivel}"
            }).ToList();
        }

        public List<SelectListItem> ObterClassificacoesSelectListItem()
        {
            return _classificacaoArtSistemaLegadoRepository.ObterTodos().OrderBy(ca => ca.Codigo).ToList().Select(c => new SelectListItem
            {
                Value = c.Codigo.ToString(),
                Text = $"{c.Codigo} - {c.Descricao}"
            }).ToList();
        }

        public List<SelectListItem> ObterAtividadesSelectListItem()
        {
            return _atividadeArtSistemaLegadoRepository.ObterTodos().OrderBy(a => a.Codigo).ToList().Select(c => new SelectListItem
            {
                Value = c.Codigo.ToString(),
                Text = $"{c.Codigo} - {c.Descricao}"
            }).ToList();
        }

        public EmissorDeRelatorio EmitirRelatorio(int artID, string urlConsultaPublica)
        {
            var relatorio = new EmissorDeRelatorio("ART/ArtSistemaLegado") { CodigoQrCode = $"{urlConsultaPublica}?codigoVerificacao={ObterPorID(artID)?.CodigoVerificacao}" };
            relatorio.AdicionarParametro("ArtID", artID.ToString());
            relatorio.AdicionarParametro("urlConsultaPublica", urlConsultaPublica);
            return relatorio;
        }

        private EditarInserirArtSistemaLegadoViewModel ConfigurarViewModelAposErroAoInserirOuEditar(EditarInserirArtSistemaLegadoViewModel viewModel)
        {
            viewModel.Titulos = Entidade.Profissional?.Titulos?.OrderBy(t => t.Titulo.Descricao)?.ToList()?.Select(t => new SelectListItem { Value = t.Titulo.Codigo.ToString(), Text = $"{t.Titulo.Codigo} - {t.Titulo.Descricao}" })?.ToList() ?? new List<SelectListItem>();
            viewModel.NomeProfissionalSistema = Entidade.Profissional != null ? $"{Entidade.Profissional.NumeroRegistro ?? Entidade.Profissional.NumeroVisto}{Entidade.Profissional.TipoProfissional} - {Entidade.Profissional.Nome}" : string.Empty;
            viewModel.NomeRazaoSocialEmpresaSistema = Entidade.EmpresaContratada != null ? $"{Entidade.EmpresaContratada.NumeroRegistro ?? Entidade.EmpresaContratada.NumeroVisto} - {Entidade.EmpresaContratada.RazaoSocial ?? Entidade.EmpresaContratada.NomeFantasia}" : string.Empty;
            return viewModel;
        }
    }
}