namespace Application.Logic.Art
{
    using Architecture;
    using Commons.Util;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Art.SincronizacaoMobile;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using Domain.Logic.Interfaces.Service.Modules.Art;
    using global::AutoMapper;
    using Interfaces.Modules.Art;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Art;
    using ViewModel.Art.Visualizar;
    using ViewModel.Atendimento.Certidao.PF;

    public class ArtApplication : BaseApplication<Art>, IArtApplication
    {
        private readonly IArtService _service;
        private readonly IArtRepository _repository;

        public ArtApplication(IArtService artService, IArtRepository repository)
        {
            _service = artService;
            _repository = repository;
        }

        public void ObterPorNumeroEProfissionalID(string numero, int profissionalID)
        {
            Entidade = _service.ObterPorNumeroEProfissionalID(numero, profissionalID);
        }

        public void ObterPorNumeroECpfProfissional(string numero, string cpf)
        {
            Entidade = _service.ObterPorNumeroECpfProfissional(numero, cpf);
        }

        public void ObterPorNumero(string numero)
        {
            Entidade = _service.ObterPorNumero(numero);
        }

        public void Obter(int id)
        {
            Entidade = _service.Obter(id);
        }

        public VisualizarArtViewModel ObterVisualizacao(int id, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Obter(id);

            if (Entidade.EhValido && !Entidade.UsuarioPodeVisualizarArt(usuarioLogado))
            {
                Entidade.AdicionarMensagem("Acesso Negado!", ETipoMensagem.ERRO);
                Entidade.EhValido = false;
            }

            var vw = Mapper.Map<VisualizarArtViewModel>(Entidade);
            vw.UsuarioLogado = usuarioLogado;
            return vw;
        }

        public VisualizarArtViewModel ObterParaGerarNovaFichaVisita(string numero)
        {
            Entidade = _service.ObterPorNumero(numero);
            if (Entidade != null)
                Entidade.VerificaSePodeGerarNovaFichaVisita();
            else
            {
                Entidade = new Art();
                Entidade.AdicionarQuebraDeRegra("Art não encontrada!");
            }

            var viewModel = Mapper.Map<VisualizarArtViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = viewModel.EhValido;
            return viewModel;
        }

        public CancelarArtViewModel Cancelar(CancelarArtViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = Mapper.Map<Art>(viewModel);
            var art = _service.Cancelar(Entidade, usuarioLogado);

            viewModel.EhValido = art.EhValido;
            viewModel.AdicionarMensagens(art.ObterMensagens());
            return viewModel;
        }

        public List<NovaCertidaoCatArtViewModel> ObterArtsBaixadasParaEmissaoCat(int profissionalSistemaID)
        {
            return Mapper.Map<List<NovaCertidaoCatArtViewModel>>(_repository.ObterBaixadasPorProfssional(profissionalSistemaID));
        }

        public VisualizarArtViewModel Excluir(int artID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Excluir(artID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarArtViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ImpressaoDocumentacaoViewModel ValidarImpressaoBoleto(int artID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ValidarImpressaoBoleto(artID, usuarioLogado);

            var viewModel = Mapper.Map<ImpressaoDocumentacaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ImpressaoDocumentacaoViewModel ValidarImpressaoArt(int artID, UsuarioLogado usuarioLogado, IList<int> contratantes = null)
        {
            Entidade = _service.ValidarImpressaoArt(artID, usuarioLogado, contratantes);

            var viewModel = Mapper.Map<ImpressaoDocumentacaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EmissorDeRelatorio EmitirRelatorioArt(int artID, string enderecoAplicacao, IList<int> contratantes = null)
        {
            Entidade = _repository.ObterPorID(artID);

            var relatorio = new EmissorDeRelatorio
            {
                Formato = EFormatoImpressao.PDF,
                Arquivo = "ART/ART",
                CodigoQrCode = $"{enderecoAplicacao}/ConsultaPublica/Art?Numero={Entidade?.Numero}&CpfCnpjContratante={(Entidade?.Contratantes?.Count == 1 ? Entidade.Contratantes.First().CpfCnpjContratante : string.Empty)}"
            };

            relatorio.AdicionarParametro("ArtID", artID.ToString());

            if (contratantes == null)
                relatorio.AdicionarParametro("ContratanteArtID", "0");
            else
            {
                contratantes.ToList().ForEach(contratanteArtID => relatorio.AdicionarParametro("ContratanteArtID", contratanteArtID.ToString()));
                if (contratantes.Count == 1)
                {
                    var contratante = Entidade?.Contratantes?.FirstOrDefault(c => c.ContratanteArtID == contratantes.First());
                    if (contratante != null) relatorio.CodigoQrCode = $"{enderecoAplicacao}/ConsultaPublica/Art?Numero={Entidade.Numero}&CpfCnpjContratante={contratante.CpfCnpjContratante}";
                }
            }

            return relatorio;
        }

        public EmissorDeRelatorio EmitirRelatorioListaContratantesMultiplaMensal(int artID)
        {
            var relatorio = new EmissorDeRelatorio
            {
                Formato = EFormatoImpressao.PDF,
                Arquivo = "ART/ArtMultiplaMensalContratantes"
            };

            relatorio.AdicionarParametro("ArtID", artID.ToString());
            return relatorio;
        }

        public List<VisualizarArtViewModel> ObterTodasCargoFuncaoPagas(string cpfCnpjContratante = null, string cpfProfissional = null, string param = null)
        {
            return Mapper.Map<List<VisualizarArtViewModel>>(_repository.ObterTodasCargoFuncaoPagas(cpfCnpjContratante, cpfProfissional, param));
        }

        public PesquisaArtViewModel ObterArtsCargoFuncaoInclusaoResponsavelTecnico(PesquisaArtViewModel viewModel)
        {
            viewModel.Pesquisa = Mapper.Map<List<VisualizarArtViewModel>>(_service.ObterArtsCargoFuncaoInclusaoResponsavelTecnico(viewModel.ContratanteID, viewModel.ProfissionalID, viewModel.ServicoID, viewModel.Numero));

            return viewModel;
        }

        public void BaixarArtPorSaldoRA(int artID, UsuarioLogado usuarioLogado)
        {
            _service.BaixarPorSaldoVencidoRA(artID, usuarioLogado);
        }

        public List<int> ObterArtsComSaldoRaZeradoOuComSaldoVencido()
        {
            return _repository.ObterArtsComSaldoRaZeradoOuComSaldoVencido();
        }

        public IList<Select2> ObterPorNumeroOuNomeOuCpfProfissionalSelect2(Select2Query param)
        {
            if (string.IsNullOrWhiteSpace(param?.q)) return Enumerable.Empty<Select2>().ToList();

            return _repository.ObterValidasPorNumeroOuNomeOuCpfProfissional(param.q).ToList().Select(x => new Select2(x.ArtID,x.ToString())).Take(25).ToList();
        }

        public List<ArtJsonSincronizacaoMobile> ObterArtsParaGerarJsonSincronizaoMobile(int quantidadeDeRegistros, int tipoArtValorID)
        {
            var arts = _repository.ObterArtsParaGerarJsonSincronizaoMobile(quantidadeDeRegistros, tipoArtValorID);
            if (!arts.Any()) return new List<ArtJsonSincronizacaoMobile>();

            return arts.Select(a => new ArtJsonSincronizacaoMobile(a)).ToList();
        }
    }
}