namespace Domain.Logic.Services.DividaAtiva.Administrativa.Cobranca.CDA
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro.Arquivo;
    using ConstantTypes.DividaAtiva;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.DividaAtiva;
    using Entities.Processo.Administrativo.Documento;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Service.Modules.Cadastro;
    using Interfaces.Service.Modules.Cadastro.Arquivo;
    using Interfaces.Service.Modules.DividaAtiva;
    using Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using System.Linq;
    using System.Transactions;

    public class CertidaoDividaAtivaAdmService : BaseDividaAtivaService, ICertidaoDividaAtivaAdmService
    {
        private readonly IDocumentoProcessoAdministrativoService _documentoProcessoAdministrativoService;
        private readonly IDocumentoService _documentoService;
        private readonly IProtocoloService _protocoloService;

        public CertidaoDividaAtivaAdmService(IDividaAtivaRepository repository, IDividaAtivaMemoriaCalculoService dividaAtivaMemoriaCalculoService,
            IDocumentoProcessoAdministrativoService documentoProcessoAdministrativoService, IDocumentoService documentoService, IProtocoloService protocoloService)
            : base(repository, dividaAtivaMemoriaCalculoService)
        {
            _documentoProcessoAdministrativoService = documentoProcessoAdministrativoService;
            _documentoService = documentoService;
            _protocoloService = protocoloService;
        }

        public DividaAtiva CarregarMemoriaDeCalculoGeracao(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterDividaAtivaPorIDParaCarregarMemoriaDeCalculo(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.DividaAtivaCobrancaValida = new DividaAtivaCobranca();
            GerarEAdicionaMemoriaDeCalculoNaCobranca(usuarioLogado, dividaAtiva, dividaAtiva.DividaAtivaCobrancaValida);
            if (dividaAtiva.DividaAtivaCobrancaValida.EhValido) return dividaAtiva;

            dividaAtiva.AdicionarMensagens(dividaAtiva.DividaAtivaCobrancaValida.ObterMensagens());
            dividaAtiva.EhValido = false;
            return dividaAtiva;
        }

        public DividaAtiva Gerar(int dividaAtivaID, int usuarioAssinaturaID, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            using (var transacao = new TransactionScope())
            {
                var protocolo = _protocoloService.GerarProtocolo(ETipoProtocolo.CDA);
                if (!protocolo.EhValido)
                {
                    dividaAtiva.EhValido = false;
                    dividaAtiva.AdicionarMensagens(protocolo.ObterMensagens());
                    return dividaAtiva;
                }

                var processoAdmDocumento = _documentoProcessoAdministrativoService.NovoDocumento(
                    new ProcessoAdmDocumento(dividaAtiva.ProcessoAdministrativoID,
                        ETipoCobrancaDividaAtiva.CDA.Descricao(),
                        "Documento provisório da CDA!"), usuarioLogado);
                if (!processoAdmDocumento.EhValido)
                {
                    dividaAtiva.AdicionarQuebrasDeRegra(processoAdmDocumento.ObterMensagens());
                    return dividaAtiva;
                }

                var cobrancaCDA = new DividaAtivaCobranca(ETipoCobrancaDividaAtiva.CDA, dividaAtiva.FaseValorID, new DividaAtivaCertidao(processoAdmDocumento.ProcessoAdmDocumentoID, dividaAtiva.DividaAtivaCobrancaValida?.TermoInscricao?.DividaAtivaTermoInscricaoID ?? 0, protocolo, usuarioLogado.UsuarioID), dividaAtiva.ObterProximaOrdemParaGerarCobranca(), usuarioLogado.UsuarioID);
                GerarEAdicionaMemoriaDeCalculoNaCobranca(usuarioLogado, dividaAtiva, cobrancaCDA);
                dividaAtiva.GerarCertidaoDividaAtiva(cobrancaCDA, usuarioLogado.UsuarioID);
                if (!dividaAtiva.EhValido) return dividaAtiva;

                if (Repository.Atualizar(dividaAtiva))
                {
                    dividaAtiva.AdicionarMensagemDeSucesso("CDA gerada com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    dividaAtiva.AdicionarQuebraDeRegra("Não foi possível gerar a CDA!");
                    transacao.Dispose();
                }
            }
            return dividaAtiva;
        }

        public DividaAtiva InformarAnexo(int dividaAtivaID, Anexo anexo, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            var documento = ObterAtivoAutomaticoPorServicoIDTipoDocumentoParaInformarAnexo(dividaAtiva);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.VerificaSePodeInformarAnexoCDA();
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva = AnexarDocumento(dividaAtiva, documento, anexo, nomeDoBancoArquivoAtivo, usuarioLogado);
            
            if(dividaAtiva.EhValido)
                dividaAtiva.AdicionarMensagemDeSucesso("PDF da CDA gerado com sucesso!");

            return dividaAtiva;
        }

        public DividaAtiva PodeInformarAnexo(int dividaAtivaID)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.PodeInformarAnexoCDA();
            return dividaAtiva;
        }

        public DividaAtiva Cancelar(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            using (var transacao = new TransactionScope())
            {
                dividaAtiva.CancelarCDA(usuarioLogado.UsuarioID);
                if (!dividaAtiva.EhValido) return dividaAtiva;

                if (dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.ProcessoAdmDocumentoID.HasValue)
                {
                    dividaAtiva = ExcluirDocumento(dividaAtiva, usuarioLogado);
                    if (!dividaAtiva.EhValido) return dividaAtiva;
                }

                dividaAtiva.AtribuirUltimaCobrancaValida(dividaAtiva.CobrancasAtivas.LastOrDefault());

                var novaSituacao = dividaAtiva.DividaAtivaCobrancaValida != null && dividaAtiva.DividaAtivaCobrancaValida.TipoCobrancaValorID == ETipoCobrancaDividaAtiva.Termo_de_Inscrição ? ESituacaoDividaAtiva.TERMO_DE_INSCRIÇÃO_GERADO : ESituacaoDividaAtiva.GERADO;
                dividaAtiva.AtualizarSituacaoGerandoHistorico(novaSituacao, EAcaoDividaAtiva.CDA_Cancelada, usuarioLogado.UsuarioID);
                if (!dividaAtiva.EhValido) return dividaAtiva;

                dividaAtiva.EhValido = Repository.Atualizar(dividaAtiva);
                if (dividaAtiva.EhValido) transacao.Complete();
            }

            dividaAtiva.AdicionarMensagem(dividaAtiva.EhValido ? "CDA cancelada com sucesso!" : "Não foi possível cancelar a CDA!", dividaAtiva.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return dividaAtiva;
        }

        private DividaAtiva ObterDividaAtivaPorIDParaCarregarMemoriaDeCalculo(int dividaAtivaID)
        {
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.VerificaSePodeGerarCDA();
            return dividaAtiva;
        }
        //private Usuario ObterUsuarioParaAssinar(int usuarioAssinaturaID, DividaAtiva dividaAtiva)
        //{
        //    var usuarioAssinatura = _usuarioRepository.ObterPorID(usuarioAssinaturaID);
        //    if (usuarioAssinatura == null)
        //    {
        //        usuarioAssinatura = new Usuario();
        //        usuarioAssinatura.AdicionarQuebraDeRegra("Usuário não encontrado!");
        //        return usuarioAssinatura;
        //    }

        //    usuarioAssinatura.VerificaSeEstaVinculadoEmAlgumaAreaDoCREA();
        //    if (usuarioAssinatura.EhValido) return usuarioAssinatura;

        //    dividaAtiva.EhValido = false;
        //    dividaAtiva.AdicionarMensagens(usuarioAssinatura.ObterMensagens());
        //    return usuarioAssinatura;
        //}
        private Documento ObterAtivoAutomaticoPorServicoIDTipoDocumentoParaInformarAnexo(DividaAtiva dividaAtiva)
        {
            var documento = _documentoService.ObterAtivoAutomaticoPorServicoIDTipoDocumento(dividaAtiva.ProcessoAdministrativo.ServicoID, ETipoDocumentoAutomatico.Processo_Administrativo);
            if (documento.EhValido) return documento;

            dividaAtiva.AdicionarMensagens(documento.ObterMensagens());
            dividaAtiva.EhValido = false;
            return documento;
        }
        private DividaAtiva AnexarDocumento(DividaAtiva dividaAtiva, Documento documento, Anexo anexo, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var documentoADM = dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.ProcessoAdmDocumento;

            documentoADM.Anexo = anexo;
            documentoADM.DocumentoID = documento.DocumentoID;

            var processoAdministrativo = _documentoProcessoAdministrativoService.AnexarEmDocumentoPendente(documentoADM, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (!processoAdministrativo.EhValido)
                dividaAtiva.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());

            return dividaAtiva;
        }
        private ProcessoAdmDocumento ConfigurarParametrosAnexo(int processoAdministrativoID, int documentoID, Anexo anexo, string numeroCDA)
        {
            return new ProcessoAdmDocumento
            (
                 processoAdministrativoID,
                 $"Certidão de Dívida Ativa Nº {numeroCDA}",
                 documentoID,
                 anexo
            );
        }
        private DividaAtiva ExcluirDocumento(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado)
        {
            dividaAtiva.ProcessoAdministrativo = _documentoProcessoAdministrativoService.ExcluirDocumento(dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.ProcessoAdmDocumento, usuarioLogado);
            if (dividaAtiva.ProcessoAdministrativo.EhValido) return dividaAtiva;

            dividaAtiva.EhValido = false;
            dividaAtiva.AdicionarMensagens(dividaAtiva.ProcessoAdministrativo.ObterMensagens());
            return dividaAtiva;
        }
    }
}