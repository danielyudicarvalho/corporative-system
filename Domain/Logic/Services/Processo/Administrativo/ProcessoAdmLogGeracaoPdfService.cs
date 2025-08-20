namespace Domain.Logic.Services.Processo.Administrativo
{
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.Processo.Administrativo.Documento;
    using Interfaces.Infra.Architecture;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Repository.Modules.Processo.Administrativo;
    using Interfaces.Service.Modules.Administracao;
    using Interfaces.Service.Modules.Cadastro;
    using Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class ProcessoAdmLogGeracaoPdfService : BaseProcessoAdministrativoService, IProcessoAdmLogGeracaoPdfService
    {
        private new readonly IProcessoAdmLogGeracaoPdfRepository _repository;
        private readonly IAnexoService _anexoService;

        public ProcessoAdmLogGeracaoPdfService(IProcessoAdmLogGeracaoPdfRepository repository, IProcessoAdministrativoRepository processoAdministrativoRepository, IUsuarioRepository usuarioRepository,
            IEnviarEmail enviarEmail, IAnexoService anexoService, INotificacaoService notificacaoService, IMensagemPadraoService mensagemPadraoService, IConfiguracaoSistemaService configuracaoSistemaService)
            : base(processoAdministrativoRepository, usuarioRepository, enviarEmail, notificacaoService, mensagemPadraoService,configuracaoSistemaService)
        {
            _repository = repository;
            _anexoService = anexoService;
        }

        public ProcessoAdmLogGeracaoPdf GerarLog(int processoAdministrativoID, List<int> documentos, UsuarioLogado usuarioLogado)
        {
            var processoAdmLogGeracaoPdf = new ProcessoAdmLogGeracaoPdf
            {
                UsuarioID = usuarioLogado.UsuarioID,
                Data = Now,
                SituacaoValorID = ESituacao.ATIVO,
                Documentos = documentos.Select(x => new ProcessoAdmLogGeracaoPdfDocumento { ProcessoAdmDocumentoID = x }).ToList()
            };

            processoAdmLogGeracaoPdf = ValidarGeracaoDeLog(processoAdministrativoID, processoAdmLogGeracaoPdf, usuarioLogado);
            if (!processoAdmLogGeracaoPdf.EhValido) return processoAdmLogGeracaoPdf;

            processoAdmLogGeracaoPdf.EhValido = _repository.Inserir(processoAdmLogGeracaoPdf);
            if (!processoAdmLogGeracaoPdf.EhValido)
                processoAdmLogGeracaoPdf.AdicionarQuebraDeRegra("Não foi possível gerar o PDF do processo!");

            return processoAdmLogGeracaoPdf;
        }

        private ProcessoAdmLogGeracaoPdf ValidarGeracaoDeLog(int processoAdministrativoID, ProcessoAdmLogGeracaoPdf processoAdmLogGeracaoPdf, UsuarioLogado usuarioLogado)
        {
            var processoAdministrativo = ObterPorId(processoAdministrativoID);
            if (!processoAdministrativo.EhValido)
            {
                processoAdmLogGeracaoPdf.EhValido = false;
                processoAdmLogGeracaoPdf.AdicionarMensagens(processoAdministrativo.ObterMensagens());
                return processoAdmLogGeracaoPdf;
            }

            processoAdministrativo.VerificaSePodeGerarPdfDoProcesso(usuarioLogado);
            if (!processoAdministrativo.EhValido)
            {
                processoAdmLogGeracaoPdf.EhValido = false;
                processoAdmLogGeracaoPdf.AdicionarMensagens(processoAdministrativo.ObterMensagens());
                return processoAdmLogGeracaoPdf;
            }

            processoAdmLogGeracaoPdf.EstadoValido();
            if (!processoAdmLogGeracaoPdf.EhValido) return processoAdmLogGeracaoPdf;

            foreach (var documento in processoAdministrativo.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Where(d => d.EhAnexo && processoAdmLogGeracaoPdf.Documentos.Any(p=>p.ProcessoAdmDocumentoID == d.ProcessoAdmDocumentoID)))
            {
                documento.Anexo = _anexoService.ObterPorArquivoID(documento.SumarioAnexo.ArquivoID);
            }
            processoAdmLogGeracaoPdf.VerificaSeDocumentosSelecionadosEstaoValidosParaGerarPDF(processoAdministrativo.Documentos.ToList());
            if (!processoAdmLogGeracaoPdf.EhValido)
            {
                processoAdmLogGeracaoPdf.EhValido = false;
                processoAdmLogGeracaoPdf.AdicionarMensagens(processoAdministrativo.ObterMensagens());
                return processoAdmLogGeracaoPdf;
            }

            processoAdmLogGeracaoPdf.Documentos.ToList().ForEach(d =>
            {
                d.ProcessoAdmDocumento = processoAdministrativo.Documentos.First(doc => doc.ProcessoAdmDocumentoID == d.ProcessoAdmDocumentoID);

                if (!d.ProcessoAdmDocumento.EhAnexo)
                {
                    d.ProcessoAdmDocumento.Anexo = new Anexo { NomeArquivo = $"{d.ProcessoAdmDocumento.Titulo}.txt", Arquivo = new byte[0], DataCadastro = d.ProcessoAdmDocumento.DataCadastro };
                }
            });
            return processoAdmLogGeracaoPdf;
        }
    }
}