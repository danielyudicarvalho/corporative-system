namespace Application.Logic.Fiscalizacao.Ficha
{
    using Domain.Logic.ConstantTypes;
    using Architecture;
    using Commons.Util;
    using Commons.Util.ConstantTypes;
    using Commons.Util.PDF;
    using Domain.Architecture;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Ficha;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Ficha;
    using global::AutoMapper;
    using Interfaces.Modules.Fiscalizacao.Ficha;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Fiscalizacao.FichaVisita;
    using ViewModel.Fiscalizacao.FichaVisita.Visualizar;
    using static System.DateTime;
    using Application.ViewModel.Fiscalizacao.FichaVisita.Auto;
    using Application.ViewModel.Fiscalizacao.Assinatura;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Application.ViewModel.Fiscalizacao.FichaVisita.Analise;

    public class FichaVisitaApplication : BaseApplication<FichaVisita>, IFichaVisitaApplication
    {
        private readonly IFichaVisitaMobileService fichaVisitaMobileService;
        private readonly IFichaVisitaRepository _repository;
        private readonly IAnexoService _anexoService;
        private readonly IFichaVisitaService fichaService;
        public string UrlRelatorio => "Fiscalizacao/FichaVisita/FichaVisita";

        public FichaVisitaApplication(IFichaVisitaMobileService fichaVisitaMobileService, IFichaVisitaRepository repository, IAnexoService anexoService, IFichaVisitaService fichaService)
        {
            this.fichaVisitaMobileService = fichaVisitaMobileService;
            _repository = repository;
            _anexoService = anexoService;
            this.fichaService = fichaService;
        }

        public bool ExisteRelatorioPorFichaID(int fichaID)
        {
            return _repository.Existe(x => x.FichaVisitaID == fichaID);
        }


        public EmissorDeRelatorio EmitirRelatorio(int fichaID)
        {
            var relatorio = MontarEmissorDeRelatorio(fichaID);
            return relatorio;
        }


        public bool ExisteRelatorioAssinadoPorResponsavel(int fichaID, string cpfCnpj)
        {
            cpfCnpj = cpfCnpj.RemoveMascara();
            return _repository.Existe(x => x.FichaVisitaID == fichaID && x.Responsaveis.Any(r => r.CpfCnpj == cpfCnpj && r.SumarioAnexoPdfAssinadoID.HasValue));
        }

        public bool ExisteRelatorioPorResponsavel(int fichaID, string cpfCnpj)
        {
            cpfCnpj = cpfCnpj.RemoveMascara();
            return _repository.Existe(x => x.FichaVisitaID == fichaID && x.Responsaveis.Any(r => r.CpfCnpj == cpfCnpj));
        }

        public EmissorDeRelatorio EmitirRelatorioPorResponsavel(int fichaID, string cpfCnpj)
        {
            var relatorio = MontarEmissorDeRelatorio(fichaID,cpfCnpj);
            return relatorio;
        }

        public EmissorDeRelatorio EmitirRelatorioPorResponsavel(int fichaID, int responsavelFichaVisitaID)
        {
            var relatorio = MontarEmissorDeRelatorio(fichaID,null,responsavelFichaVisitaID);
            return relatorio;
        }

        public bool InserirFichaMobile(VisualizarFichaVisitaViewModel fichaVisitaViewModel)
        {
            var ficha = Mapper.Map<FichaVisita>(fichaVisitaViewModel);

            if (fichaVisitaViewModel != null && fichaVisitaViewModel.EnderecosObraServico.Any(a => a.Coordenada != null))
                foreach (var endereco in ficha.EnderecosObraServico)
                    endereco.AdicionarCoordenadaDD(fichaVisitaViewModel.EnderecosObraServico.First().Coordenada.LatitudeDecimal, fichaVisitaViewModel.EnderecosObraServico.First().Coordenada.LongitudeDecimal);

            return fichaVisitaMobileService.InserirFicha(ficha);
        }

        public FichaVisitaViewModel EmitirRelatorioComAnexos(byte[] relatorioFicha, int id)
        {
            var viewModel = new FichaVisitaViewModel();
            var anexos = new List<DocumentoPdf>();
            anexos.Add(new DocumentoPdf
            {
                Arquivo = relatorioFicha,
                Data = Now,
                DocumentoID = id,
                TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF
            });
            anexos.AddRange(_anexoService.ObterAtivosPorChaveENomeTabela(id, typeof(FichaVisita).FullName).AsEnumerable().Select(x => new DocumentoPdf
            {
                Arquivo = x.Arquivo,
                Data = Now,
                DocumentoID = x.AnexoID,
                TipoExtensaoDocumento = (ETipoExtensaoDocumentoMergePdf)x.ObterTipoExtensaoDocumento()
            }));

            viewModel.RelatorioFichaComAnexos = new DocumentoPdf { Arquivo = PdfHelper.MergePdfs(anexos), Data = Now, TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF };
            return viewModel;
        }

        public List<ResultadoFichaParaGerarAutoViewModel> ObterFichasDeVisitaConcluidasQuePodemGerarAutoInfracao(int? fiscalPessoaID)
        {
            return Mapper.Map<List<ResultadoFichaParaGerarAutoViewModel>>(_repository.ObterFichasDeVisitaConcluidasQuePodemGerarAutoInfracao(fiscalPessoaID));
        }

        public IList<ResultadoFichaParaAssinaturaViewModel> ObterFichasAguardandoAssinaturaPorFiscalID(int fiscalPessoaID)
        {
            return Mapper.Map<List<ResultadoFichaParaAssinaturaViewModel>>(_repository.ObterFichasAguardandoAssinaturaPorFiscalID(fiscalPessoaID));
        }

        public ResultadoFichaParaAssinaturaViewModel ObterParaAssinaturaPorResponsavelID(int responsavelFichaVisitaID)
        {
            return Mapper.Map<ResultadoFichaParaAssinaturaViewModel>(_repository.ObterPorResponsavelFichaVisitaID(responsavelFichaVisitaID));
        }

        public AssinaturaFichaVisitaViewModel Assinar(AssinaturaFichaVisitaViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = fichaService.Assinar(viewModel.ResponsavelFichaVisitaID, Mapper.Map<Anexo>(viewModel.Anexo), viewModel.Firmas, nomeBanco, usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public VisualizarFichaVisitaViewModel ObterParaVisualizar(int fichaID)
        {
            return Mapper.Map<VisualizarFichaVisitaViewModel>(_repository.ObterPorID(fichaID));
        }

        private EmissorDeRelatorio MontarEmissorDeRelatorio(int fichaID, string cpfCnpjResponsavel = null, int? responsavelFichaVisitaID = null)
        {
            var relatorio = new EmissorDeRelatorio
            {
                Formato = EFormatoImpressao.PDF,
                Arquivo = UrlRelatorio
            };
            relatorio.AdicionarParametro("FichaVisitaID", fichaID.ToString());
            relatorio.AdicionarParametro("CpfCnpjResponsavel", cpfCnpjResponsavel);
            relatorio.AdicionarParametro("ResponsavelFichaVisitaID", responsavelFichaVisitaID.HasValue ? responsavelFichaVisitaID.ToString() : null);
            return relatorio;
        }

        public AnalisarConclusaoFichaVisitaViewModel AnalisarConclusao(AnalisarConclusaoFichaVisitaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = fichaService.AnalisarConclusao(viewModel.FichaVisitaID, viewModel.Decisao ?? 0, viewModel.MotivosIds, viewModel.Justificativa, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
            
        }
    }
}