namespace Domain.Logic.Services.DividaAtiva.TermoConfissao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro.Arquivo;
    using ConstantTypes.Processo.Administrativo;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.DividaAtiva.TermoConfissao;
    using Entities.Poco.DividaAtiva.TermoConfissao;
    using Entities.Processo.Administrativo;
    using Entities.Processo.Administrativo.Documento;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Repository.Modules.GestaoPessoal;
    using Interfaces.Service.Modules.Cadastro.Arquivo;
    using Interfaces.Service.Modules.DividaAtiva.TermoConfissao;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using System.Linq;
    using System.Transactions;

    public class SolicitarAssinaturaDividaAtivaTermoConfissaoService : BaseDividaAtivaTermoConfissaoService, ISolicitarAssinaturaDividaAtivaTermoConfissaoService
    {
        private readonly IUsuarioRepository usuarioRepository;
        private readonly IColaboradorRepository colaboradorRepository;
        private readonly IDocumentoService documentoService;
        private readonly IDocumentoProcessoAdministrativoService documentoProcessoAdministrativoService;

        public SolicitarAssinaturaDividaAtivaTermoConfissaoService(IDividaAtivaTermoConfissaoRepository repository, IUsuarioRepository usuarioRepository,
            IColaboradorRepository colaboradorRepository, IDocumentoService documentoService, IDocumentoProcessoAdministrativoService documentoProcessoAdministrativoService) : base(repository)
        {
            this.usuarioRepository = usuarioRepository;
            this.colaboradorRepository = colaboradorRepository;
            this.documentoService = documentoService;
            this.documentoProcessoAdministrativoService = documentoProcessoAdministrativoService;
        }

        public DividaAtivaTermoConfissao ObterParaSolicitarAssinatura(int dividaAtivaTermoConfissaoID)
        {
            var termoConfissao = ObterPorID(dividaAtivaTermoConfissaoID);
            if (!termoConfissao.EhValido) return termoConfissao;

            termoConfissao.VerificaSePodeSolicitarAssinatura();
            return termoConfissao;
        }

        public DividaAtivaTermoConfissao InformarAssinadores(SolicitarAssinaturaDividaAtivaTermoConfissaoPoco solicitarAssinaturaTermoConfissaoPoco, UsuarioLogado usuarioLogado)
        {
            var termoConfissao = ObterPorID(solicitarAssinaturaTermoConfissaoPoco.DividaAtivaTermoConfissaoID);
            if (!termoConfissao.EhValido) return termoConfissao;

            solicitarAssinaturaTermoConfissaoPoco = ObterColaboradorEUsuarios(solicitarAssinaturaTermoConfissaoPoco);

            using (var transacao = new TransactionScope())
            {
                termoConfissao.InformarAssinadores(solicitarAssinaturaTermoConfissaoPoco, usuarioLogado.UsuarioID);
                if (!termoConfissao.EhValido) return termoConfissao;

                if (termoConfissao.ProcessoAdministrativo.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Any())
                {
                    termoConfissao = ExcluirDocumentos(termoConfissao, usuarioLogado);
                    if (!termoConfissao.EhValido) return termoConfissao;
                }

                if (!repository.Atualizar(termoConfissao))
                    termoConfissao.AdicionarQuebraDeRegra("Não foi possível informar os assinadores do termo de confissão!");
                else
                {
                    termoConfissao.AdicionarMensagem("Assinadores do termo de confissão informados com sucesso!", ETipoMensagem.SUCESSO);
                    termoConfissao.LimparMensagem(ETipoMensagem.INFORMATIVO);
                    transacao.Complete();
                }
            }

            return termoConfissao;
        }

        public DividaAtivaTermoConfissao AnexarTermo(SolicitarAssinaturaDividaAtivaTermoConfissaoPoco solicitarAssinaturaTermoConfissaoPoco, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var termoConfissao = ObterPorID(solicitarAssinaturaTermoConfissaoPoco.DividaAtivaTermoConfissaoID);
            if (!termoConfissao.EhValido) return termoConfissao;

            termoConfissao = EstadoValidoSolicitarAssinaturaTermoConfissao(termoConfissao, solicitarAssinaturaTermoConfissaoPoco);
            if (!termoConfissao.EhValido) return termoConfissao;

            using (var transacao = new TransactionScope())
            {
                termoConfissao.FinalizarSolicitacaoAssinatura(usuarioLogado.UsuarioID);
                if (!termoConfissao.EhValido) return termoConfissao;

                termoConfissao = AnexarDocumentoSolicitandoAssinatura(termoConfissao, solicitarAssinaturaTermoConfissaoPoco, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!termoConfissao.EhValido) return termoConfissao;

                termoConfissao.LimparMensagem(ETipoMensagem.INFORMATIVO);

                if (repository.Atualizar(termoConfissao))
                {
                    termoConfissao.AdicionarMensagem("Solicitação de assinatura gerada com sucesso!", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                {
                    termoConfissao.AdicionarMensagem("Não foi possível gerar a solicitação de assinatura!", ETipoMensagem.ERRO);
                    termoConfissao.LimparMensagem(ETipoMensagem.SUCESSO);
                }
            }

            return termoConfissao;
        }

        private DividaAtivaTermoConfissao EstadoValidoSolicitarAssinaturaTermoConfissao(DividaAtivaTermoConfissao termoConfissao, SolicitarAssinaturaDividaAtivaTermoConfissaoPoco solicitarAssinaturaTermoConfissaoPoco)
        {
            
            if (solicitarAssinaturaTermoConfissaoPoco.EstadoValido()) return termoConfissao;

            termoConfissao.AdicionarQuebrasDeRegra(solicitarAssinaturaTermoConfissaoPoco.ObterMensagens());
            return termoConfissao;
        }
        private SolicitarAssinaturaDividaAtivaTermoConfissaoPoco ObterColaboradorEUsuarios(SolicitarAssinaturaDividaAtivaTermoConfissaoPoco solicitarAssinaturaTermoConfissaoPoco)
        {
            solicitarAssinaturaTermoConfissaoPoco.Colaborador = colaboradorRepository.ObterPorID(solicitarAssinaturaTermoConfissaoPoco.ColaboradorID);
            solicitarAssinaturaTermoConfissaoPoco.PrimeiraTestemunha = usuarioRepository.ObterPorID(solicitarAssinaturaTermoConfissaoPoco.UsuarioPrimeiraTestemunhaID);
            solicitarAssinaturaTermoConfissaoPoco.SegundaTestemunha = usuarioRepository.ObterPorID(solicitarAssinaturaTermoConfissaoPoco.UsuarioSegundaTestemunhaID);
            if (solicitarAssinaturaTermoConfissaoPoco.UsuarioRepresentanteLegalID.HasValue)
                solicitarAssinaturaTermoConfissaoPoco.RepresentanteLegal = usuarioRepository.ObterPorID(solicitarAssinaturaTermoConfissaoPoco.UsuarioRepresentanteLegalID);

            return solicitarAssinaturaTermoConfissaoPoco;
        }
        private DividaAtivaTermoConfissao AnexarDocumentoSolicitandoAssinatura(DividaAtivaTermoConfissao termoConfissao, SolicitarAssinaturaDividaAtivaTermoConfissaoPoco solicitarAssinaturaTermoConfissaoPoco, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var documento = ObterDocumentoAtivoAutomaticoParaInformarAnexo(termoConfissao.ProcessoAdministrativo.ServicoID, termoConfissao);
            if (!termoConfissao.EhValido) return termoConfissao;

            termoConfissao = AnexarDocumento(termoConfissao, documento, solicitarAssinaturaTermoConfissaoPoco.Anexo, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (!termoConfissao.EhValido) return termoConfissao;

            termoConfissao = SolicitarAssinaturaDocumento(termoConfissao, usuarioLogado);
            if (!termoConfissao.EhValido) return termoConfissao;

            termoConfissao.DocumentoTermoConfissao = termoConfissao.ProcessoAdministrativo.ObterUltimoDocumentoAtivo();
            return termoConfissao;
        }
        private Documento ObterDocumentoAtivoAutomaticoParaInformarAnexo(int servicoID, DividaAtivaTermoConfissao termoConfissao)
        {
            var documento = documentoService.ObterAtivoAutomaticoPorServicoIDTipoDocumento(servicoID, ETipoDocumentoAutomatico.Processo_Administrativo);
            if (documento.EhValido) return documento;

            termoConfissao.AdicionarQuebrasDeRegra(documento.ObterMensagens());
            termoConfissao.LimparMensagem(ETipoMensagem.INFORMATIVO);
            termoConfissao.LimparMensagem(ETipoMensagem.SUCESSO);
            return documento;
        }
        private DividaAtivaTermoConfissao AnexarDocumento(DividaAtivaTermoConfissao termoConfissao,  Documento documento, Anexo anexo, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            anexo.NomeArquivo = $"Termo de Confissão Nº {termoConfissao.Numero}.pdf";
            var processoAdmDocumento = new ProcessoAdmDocumento
            (
                 termoConfissao.ProcessoAdministrativoID,
                 $"Termo de Confissão Nº {termoConfissao.Numero}",
                 documento.DocumentoID,
                 anexo
            );

            var processoAdministrativo = documentoProcessoAdministrativoService.AnexarDocumento(processoAdmDocumento, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (processoAdministrativo.EhValido) return termoConfissao;

            termoConfissao.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());
            termoConfissao.LimparMensagem(ETipoMensagem.INFORMATIVO);
            termoConfissao.LimparMensagem(ETipoMensagem.SUCESSO);
            return termoConfissao;
        }
        private DividaAtivaTermoConfissao SolicitarAssinaturaDocumento(DividaAtivaTermoConfissao termoConfissao,  UsuarioLogado usuarioLogado)
        {
            var controleAssinatura = new ProcessoAdmControleAssinatura
            {
                ProcessoAdmDocumentoID = termoConfissao.ProcessoAdministrativo.ObterUltimoDocumentoAtivo().ProcessoAdmDocumentoID,
                TipoAssinaturaValorID = ETipoAssinaturaDocumento.LOGIN__SENHA
            };

            var usuariosAssinatura = termoConfissao.ObterUsuarioAssinadoresIDs();

            var  processoAdministrativo = documentoProcessoAdministrativoService.SolicitarAssinaturaDocumento(termoConfissao.ProcessoAdministrativoID, usuariosAssinatura, controleAssinatura, usuarioLogado);
            if (processoAdministrativo.EhValido) return termoConfissao;

            termoConfissao.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());
            termoConfissao.LimparMensagem(ETipoMensagem.INFORMATIVO);
            termoConfissao.LimparMensagem(ETipoMensagem.SUCESSO);
            return termoConfissao;
        }
        private DividaAtivaTermoConfissao ExcluirDocumentos(DividaAtivaTermoConfissao termoConfissao, UsuarioLogado usuarioLogado)
        {
            foreach (var processoAdmDocumento in termoConfissao.ProcessoAdministrativo.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO))
            {
                var processoAdministrativo = documentoProcessoAdministrativoService.ExcluirDocumento(processoAdmDocumento, usuarioLogado);
                if (processoAdministrativo.EhValido) continue;

                termoConfissao.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());
                termoConfissao.LimparMensagem(ETipoMensagem.INFORMATIVO);
                termoConfissao.LimparMensagem(ETipoMensagem.SUCESSO);
                return termoConfissao;
            }

            return termoConfissao;
        }
    }
}