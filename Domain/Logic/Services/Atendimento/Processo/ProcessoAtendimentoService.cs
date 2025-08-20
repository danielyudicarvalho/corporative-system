namespace Domain.Logic.Services.Atendimento.Processo
{
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Anexo;
    using Entities.Atendimento;
    using Architecture;
    using Interfaces.Repository.Modules.Atendimento.Processo;
    using Interfaces.Service.Modules.Atendimento.Processo;
    using Entities.Poco.Atendimento.Processo;
    using Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Commons.Util.ConstantTypes;
    using Commons.Util.PDF;
    using Entities.Autenticacao;
    using System.Linq;
    using Entities.DepartamentoAssessoriaTecnica;
    using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;

    public partial class ProcessoAtendimentoService : BaseService<Processo>, IProcessoAtendimentoService
    {
        private readonly IProcessoAtendimentoRepository repository;
        private readonly IAnexoService anexoService;
        private readonly INovoProcessoAdministrativoService processoAdmService;
        private readonly IDocumentoProcessoAdministrativoService documentoProcessoAdmService;
        private readonly IDocumentoService documentoService;
        private readonly ISumarioAnexoRepository sumarioAnexoRepository;
        

        public ProcessoAtendimentoService(IProcessoAtendimentoRepository repository, IAnexoService anexoService, INovoProcessoAdministrativoService processoAdmService, IDocumentoProcessoAdministrativoService documentoProcessoAdmService, IDocumentoService documentoService, ISumarioAnexoRepository sumarioAnexoRepository) : base(repository)
        {
            this.repository = repository;
            this.anexoService = anexoService;
            this.processoAdmService = processoAdmService;
            this.documentoProcessoAdmService = documentoProcessoAdmService;
            this.documentoService = documentoService;
            this.sumarioAnexoRepository = sumarioAnexoRepository;
        }

        public Processo ObterDocumentosParaMergeDoPDF(int processoID)
        {
            var processoAtendimento = repository.ObterPorID(processoID);
            if (processoAtendimento != null) return processoAtendimento;

            processoAtendimento = new Processo();
            processoAtendimento.AdicionarQuebraDeRegra("Processo não localizado!");
            return processoAtendimento;
        }

        public GerarPdfProcessoAtendimentoPoco GerarPdf(GerarPdfProcessoAtendimentoPoco gerarPdfProcessoAtendimentoPoco, UsuarioLogado usuarioLogado)
        {
            gerarPdfProcessoAtendimentoPoco.EstadoValido();
            if (!gerarPdfProcessoAtendimentoPoco.EhValido) return gerarPdfProcessoAtendimentoPoco;

            var processo = ObterDocumentosParaMergeDoPDF(gerarPdfProcessoAtendimentoPoco.ProcessoID);
            if (!processo.EhValido)
            {
                gerarPdfProcessoAtendimentoPoco.EhValido = false;
                gerarPdfProcessoAtendimentoPoco.AdicionarMensagens(processo.ObterMensagens());
                return gerarPdfProcessoAtendimentoPoco;
            }

            foreach (var anexoProcessoID in gerarPdfProcessoAtendimentoPoco.AnexosProcessoSelecionados)
            {
                gerarPdfProcessoAtendimentoPoco = ObterAnexoDocumento(gerarPdfProcessoAtendimentoPoco, anexoProcessoID, typeof(AnexoProcesso).FullName);
                if (!gerarPdfProcessoAtendimentoPoco.EhValido) return gerarPdfProcessoAtendimentoPoco;
            }

            foreach (var solicitacaoItemID in gerarPdfProcessoAtendimentoPoco.SolicitacoesItensSelecionadas)
            {
                gerarPdfProcessoAtendimentoPoco = ObterAnexoDocumento(gerarPdfProcessoAtendimentoPoco, solicitacaoItemID, typeof(SolicitacaoItem).FullName);
                if (!gerarPdfProcessoAtendimentoPoco.EhValido) return gerarPdfProcessoAtendimentoPoco;
            }

            foreach (var historicoRelatoID in gerarPdfProcessoAtendimentoPoco.DiligenciasSelecionadas)
            {
                var diligencia = processo.ObterDiligenciasParaMergePdf().LastOrDefault(x => x.HistoricoRelatoID == historicoRelatoID);
                if (diligencia == null)
                {
                    gerarPdfProcessoAtendimentoPoco.AdicionarQuebraDeRegra("Não foi possível localizar a diligência!");
                    return gerarPdfProcessoAtendimentoPoco;
                }

                var anexos = anexoService.ObterAtivosPorChaveENomeTabela(diligencia.DiligenciaRelatoID.Value, typeof(DiligenciaRelato).FullName);
                if (!anexos.Any()) continue;

                var anexosDiligencia = anexos.Select(anexo => new DocumentoPdf
                {
                    Arquivo = anexo.Arquivo,
                    DocumentoID = historicoRelatoID,
                    TipoExtensaoDocumento = (ETipoExtensaoDocumentoMergePdf)anexo.ObterTipoExtensaoDocumento(),
                    Usuario = anexo.UsuarioCadastro,
                    Data = anexo.DataCadastro
                }).ToList();

                gerarPdfProcessoAtendimentoPoco.DocumentosPDF.Last(x => x.DocumentoID == historicoRelatoID).Complementares = anexosDiligencia;
            }

            gerarPdfProcessoAtendimentoPoco.NovoPdf = PdfHelper.MergePdfs(gerarPdfProcessoAtendimentoPoco.DocumentosPDF);
            if (gerarPdfProcessoAtendimentoPoco.NovoPdf != null) return gerarPdfProcessoAtendimentoPoco;

            gerarPdfProcessoAtendimentoPoco.AdicionarQuebraDeRegra("Não foi possível gerar o PDF!");
            return gerarPdfProcessoAtendimentoPoco;
        }

        private GerarPdfProcessoAtendimentoPoco ObterAnexoDocumento(GerarPdfProcessoAtendimentoPoco gerarPdfProcessoAtendimentoPoco, int chavePrimariaTabela, string nomeTabela)
        {
            var anexo = anexoService.ObterAtivoPorChaveENomeTabela(chavePrimariaTabela, nomeTabela);
            if (anexo == null)
            {
                gerarPdfProcessoAtendimentoPoco.AdicionarQuebraDeRegra("Não foi possível localizar o anexo do processo!");
                return gerarPdfProcessoAtendimentoPoco;
            }

            var documentoPDf = new DocumentoPdf
            {
                Arquivo = anexo.Arquivo,
                DocumentoID = chavePrimariaTabela,
                TipoExtensaoDocumento = (ETipoExtensaoDocumentoMergePdf)anexo.ObterTipoExtensaoDocumento(),
                Usuario = anexo.UsuarioCadastro,
                Data = anexo.DataCadastro
            };
            gerarPdfProcessoAtendimentoPoco.DocumentosPDF.Add(documentoPDf);
            return gerarPdfProcessoAtendimentoPoco;
        }

        private Processo ObterPorID(int processoID)
        {
            var processo = repository.ObterPorID(processoID);

            if (processo != null) return processo;

            processo = new Processo();
            processo.AdicionarQuebraDeRegra("Processo não encontrado!");
            return processo;
        }

       
    }
}