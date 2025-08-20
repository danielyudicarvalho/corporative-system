using Commons.Util;

namespace Domain.Logic.Services.Processo.Administrativo
{
    using ConstantTypes.Administracao;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Processo.Administrativo;
    using Domain.Logic.ConstantTypes.Art;
    using Entities.Autenticacao;
    using Entities.Processo.Administrativo;
    using Entities.Processo.Administrativo.Documento;
    using Interfaces.Infra.Architecture;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Repository.Modules.Cadastro.Arquivo.Anexo;
    using Interfaces.Repository.Modules.Cadastro.Arquivo.Documento;
    using Interfaces.Repository.Modules.Processo.Administrativo;
    using Interfaces.Service.Modules.Administracao;
    using Interfaces.Service.Modules.Cadastro;
    using Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;

    public partial class DocumentoProcessoAdministrativoService : BaseProcessoAdministrativoService, IDocumentoProcessoAdministrativoService
    {
        private readonly IDocumentoRepository documentoRepository;
        private readonly IAnexoService anexoService;
        private readonly ICargoRepository cargoRepository;
        private readonly IProcessoAdmDocumentoRepository repository;
        private readonly ISumarioAnexoRepository sumarioAnexoRepository;


        public DocumentoProcessoAdministrativoService(IProcessoAdministrativoRepository processoAdministrativoRepository, IUsuarioRepository usuarioRepository, IEnviarEmail enviarEmail,
            IDocumentoRepository documentoRepository, IAnexoService anexoService, ICargoRepository cargoRepository, IProcessoAdmDocumentoRepository repository, INotificacaoService notificacaoService,
            IMensagemPadraoService mensagemPadraoService, ISumarioAnexoRepository sumarioAnexoRepository, IConfiguracaoSistemaService configuracaoSistemaService) : base(processoAdministrativoRepository, usuarioRepository, enviarEmail, notificacaoService, mensagemPadraoService, configuracaoSistemaService)
        {
            this.documentoRepository = documentoRepository;
            this.anexoService = anexoService;
            this.cargoRepository = cargoRepository;
            this.repository = repository;
            this.sumarioAnexoRepository = sumarioAnexoRepository;
        }

        public ProcessoAdmDocumento NovoDocumento(ProcessoAdmDocumento documento, UsuarioLogado usuarioLogado)
        {
            var processoAdministrativo = ObterPorId(documento.ProcessoAdministrativoID);
            if (!processoAdministrativo.EhValido)
            {
                documento.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());
                return documento;
            }

            processoAdministrativo.AdicionarDocumento(documento, usuarioLogado);
            if (!processoAdministrativo.EhValido)
            {
                documento.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());
                return documento;
            }

            if (Repository.Atualizar(processoAdministrativo))
                documento.AdicionarMensagemDeSucesso("Documento cadastrado com sucesso!");
            else
                documento.AdicionarQuebraDeRegra("Não foi possível cadastrar o documento!");

            return documento;
        }

        public ProcessoAdmDocumento AlterarDocumento(ProcessoAdmDocumento documento, UsuarioLogado usuarioLogado)
        {
            var processoAdministrativo = ObterPorId(documento.ProcessoAdministrativoID);
            if (!processoAdministrativo.EhValido)
            {
                documento.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());
                return documento;
            }

            processoAdministrativo.AlterarDocumento(documento, usuarioLogado);
            if (!processoAdministrativo.EhValido)
            {
                documento.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());
                return documento;
            }

            if (Repository.Atualizar(processoAdministrativo))
                documento.AdicionarMensagemDeSucesso("Documento alterado com sucesso!");
            else
                documento.AdicionarQuebraDeRegra("Não foi possível alterar o documento!");

            return documento;
        }

        public ProcessoAdministrativo ExcluirDocumento(ProcessoAdmDocumento processoAdmDocumento, UsuarioLogado usuarioLogado)
        {
            var processo = ObterPorId(processoAdmDocumento.ProcessoAdministrativoID);
            if (!processo.EhValido) return processo;

            processo.ExcluirDocumento(processoAdmDocumento.ProcessoAdmDocumentoID, usuarioLogado);

            if (processo.EhValido && Repository.Atualizar(processo))
                processo.AdicionarMensagemDeSucesso("Documento excluído com sucesso!");
            else
                processo.AdicionarQuebraDeRegra("Não foi possível excluir o documento!");

            return processo;
        }

        public ProcessoAdmDocumento Finalizar(ProcessoAdmDocumento documento, UsuarioLogado usuarioLogado)
        {
            var processoAdministrativo = ObterPorId(documento.ProcessoAdministrativoID);
            if (!processoAdministrativo.EhValido)
            {
                documento.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());
                return documento;
            }

            processoAdministrativo.FinalizarDocumento(documento.ProcessoAdmDocumentoID, usuarioLogado);
            if (!processoAdministrativo.EhValido)
            {
                documento.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());
                return documento;
            }

            documento.EhValido = Repository.Atualizar(processoAdministrativo);
            if (documento.EhValido)
                documento.AdicionarMensagemDeSucesso("Documento finalizado com sucesso!");
            else
                documento.AdicionarQuebraDeRegra("Não foi possível finalizar o documento!");

            return documento;
        }

        public ProcessoAdministrativo ObterParaSolicitarAssinatura(int processoAdministrativoID, UsuarioLogado usuarioLogado)
        {
            var processoAdministrativo = ObterPorId(processoAdministrativoID);
            if (!processoAdministrativo.EhValido) return processoAdministrativo;

            processoAdministrativo.VerificaSePodeSolicitarAssinatura(usuarioLogado);
            return processoAdministrativo;
        }

        public ProcessoAdmDocumento ValidarParaIncluirOuEditarDocumento(int processoAdministrativoID, UsuarioLogado usuarioLogado, int? processoAdmDocumentoID)
        {
            var processoAdmDocumento = new ProcessoAdmDocumento();

            var processoAdministrativo = ObterPorId(processoAdministrativoID);
            if (!processoAdministrativo.EhValido)
            {
                processoAdmDocumento.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());
                return processoAdmDocumento;
            }

            processoAdministrativo.VerificaSePodeAdicionarAlterarDocumento(usuarioLogado);
            if (!processoAdministrativo.EhValido)
            {
                processoAdmDocumento.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());
                return processoAdmDocumento;
            }

            if (!processoAdmDocumentoID.HasValue) return processoAdmDocumento;

            processoAdmDocumento = processoAdministrativo.Documentos.FirstOrDefault(d => d.ProcessoAdmDocumentoID == processoAdmDocumentoID);
            if (processoAdmDocumento == null)
            {
                processoAdmDocumento = new ProcessoAdmDocumento();
                processoAdmDocumento.AdicionarQuebraDeRegra("Documento não encontrado!");
                return processoAdmDocumento;
            }

            processoAdmDocumento.VerificaSeDocumentoPodeSerAlteradoOuFinalizado();
            if (processoAdmDocumento.EhValido) return processoAdmDocumento;

            processoAdmDocumento.AdicionarQuebrasDeRegra(processoAdmDocumento.ObterMensagens());
            return processoAdmDocumento;
        }

        public ProcessoAdministrativo ValidarParaGerarPdfDoProcesso(int processoAdministrativoID, UsuarioLogado usuarioLogado)
        {
            var processoAdministrativo = ObterPorId(processoAdministrativoID);
            if (!processoAdministrativo.EhValido) return processoAdministrativo;

            processoAdministrativo.VerificaSePodeGerarPdfDoProcesso(usuarioLogado);
            if (!processoAdministrativo.EhValido) return processoAdministrativo;

            processoAdministrativo.VerificaSePossuiDocumentosParaGerarPdf();
            return processoAdministrativo;
        }

        public ProcessoAdmDocumento ObterDocumentoPorCodigoVerificador(string codigoVerificador)
        {
            var documento = repository.ObterDocumentoPorCodigoVerificador(codigoVerificador);
            if (documento != null) return documento;

            documento = new ProcessoAdmDocumento();
            documento.AdicionarQuebraDeRegra($"O documento com o código verificador {codigoVerificador} não foi encontrado!");
            return documento;
        }

        public ProcessoAdmDocumento ObterParaVisualizar(int processoAdmDocumentoID, UsuarioLogado usuarioLogado)
        {
            var processoAdmDocumento = repository.ObterPorID(processoAdmDocumentoID);
            if (processoAdmDocumento == null)
            {
                processoAdmDocumento = new ProcessoAdmDocumento();
                processoAdmDocumento.AdicionarQuebraDeRegra("Documento não encontrado!");
                return processoAdmDocumento;
            }

            processoAdmDocumento.VerificaSePodeSerVisualizado(usuarioLogado);
            return processoAdmDocumento;
        }

        public ProcessoAdministrativo SolicitarAssinaturaDocumento(int processoAdministrativoID, IList<int> usuariosIDs, ProcessoAdmControleAssinatura processoAdmControleAssinatura, UsuarioLogado usuarioLogado)
        {
            var processo = ObterPorId(processoAdministrativoID);
            if (!processo.EhValido) return processo;

            ValidarUsuariosComNivelDeAcesso(processo, usuariosIDs);
            if (!processo.EhValido) return processo;

            processo.SolicitarAssinaturaDocumento(usuariosIDs, processoAdmControleAssinatura, usuarioLogado);
            if (!processo.EhValido) return processo;

            if (Repository.Atualizar(processo))
            {
                processo.AdicionarMensagemDeSucesso($"Solicitação de assinatura para o documento (id {processoAdmControleAssinatura.ProcessoAdmDocumentoID}) realizada com sucesso!");
                EnviarEmailSolicitarAssinaturaComNotificacao(processo, processoAdmControleAssinatura.ProcessoAdmDocumentoID, usuarioLogado);
            }
            else
                processo.AdicionarQuebraDeRegra($"Não foi possível solicitar assinatura do documento (id {processoAdmControleAssinatura.ProcessoAdmDocumentoID})!");

            return processo;
        }

        public ProcessoAdministrativo SolicitarAssinaturaEmLote(int processoAdministrativoID, IList<int> usuariosIDs, IList<int> documentosProcessoAdmIDs, ETipoAssinaturaDocumento tipoAssinatura, UsuarioLogado usuarioLogado)
        {
            ProcessoAdministrativo processoAdm = new ProcessoAdministrativo();

            processoAdm.ValidarQuantidadeDeDocumentosSolicitacaoAssinaturaEmLote(documentosProcessoAdmIDs);
            
            if (!processoAdm.EhValido) return processoAdm;

            foreach (var documentoID in documentosProcessoAdmIDs)
            {
                processoAdm = SolicitarAssinaturaDocumento(processoAdministrativoID, usuariosIDs, new ProcessoAdmControleAssinatura(tipoAssinatura, documentoID), usuarioLogado);
                if(!processoAdm.EhValido) break;
            }

            if (processoAdm.EhValido)
            {
                var totalmsg = processoAdm.ContarMensagens();
                processoAdm.LimparMensagem(ETipoMensagem.SUCESSO);
                processoAdm.AdicionarMensagemDeSucesso($"Foi solicitada {totalmsg} assinatura(s) no processo {processoAdm.NumeroProtocoloFormatado}!");
            }

            return processoAdm;
        }

        public ProcessoAdministrativo CancelarSolicitacaoAssinaturaDocumento(int processoAdministrativoID, ProcessoAdmControleAssinatura processoAdmControleAssinatura, UsuarioLogado usuarioLogado)
        {
            var processo = ObterPorId(processoAdministrativoID);
            if (!processo.EhValido) return processo;

            processo.CancelarSolicitacaoAssinaturaDocumento(processoAdmControleAssinatura, usuarioLogado);
            if (!processo.EhValido) return processo;

            if (Repository.Atualizar(processo))
                processo.AdicionarMensagemDeSucesso("Solicitação de assinatura cancelada com sucesso!");
            else
                processo.AdicionarQuebraDeRegra("Não foi possível cancelar a solicitar assinatura do documento!");

            return processo;
        }

        public ProcessoAdministrativo AtribuirInformacaoParaAssinaturaDeDocumento(int processoAdministrativoID, ProcessoAdmControleAssinatura processoAdmControleAssinatura, UsuarioLogado usuarioLogado)
        {
            var processo = ObterPorId(processoAdministrativoID);
            if (!processo.EhValido) return processo;

            processo.AtribuirInformacaoParaAssinatura(processoAdmControleAssinatura, usuarioLogado);
            if (!processo.EhValido) return processo;

            if (Repository.Atualizar(processo))
                processo.AdicionarMensagemDeSucesso("Informação para assinatura de documento atribuída com sucesso!");
            else
                processo.AdicionarQuebraDeRegra("Não foi possível atribuir a informação para assinatura do documento!");

            return processo;
        }

        public ProcessoAdministrativo AssinarDocumento(List<ProcessoAdmControleAssinatura> controleAssinaturas, UsuarioLogado usuarioLogado, int? cargoID, string senha, string nomeBanco)
        {
            var processo = new ProcessoAdministrativo();
            var usuario = _usuarioRepository.ObterPorID(usuarioLogado?.UsuarioID);

            if (controleAssinaturas == null || !controleAssinaturas.Any())
            {
                processo.AdicionarQuebraDeRegra("Documento não informado!");
                return processo;
            }

            if (usuario == null)
            {
                processo.AdicionarQuebraDeRegra("Usuário não encontrado!");
                return processo;
            }

            var cargo = cargoRepository.ObterPorID(cargoID);
            using (var transacao = new TransactionScope())
            {
                foreach (var controle in controleAssinaturas)
                {
                    if (new[] { ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL, ETipoAssinaturaDocumento.CERTIFICADO_GOVBR }.Contains(controle.TipoAssinaturaValorID)
                                && controle.Documento?.Anexo == null)
                    {
                        processo.AdicionarQuebraDeRegra("Documento assinado não informado!");
                        break;
                    }

                    processo = ObterPorId(controle.Documento?.ProcessoAdministrativoID ?? 0);
                    
                    if (!processo.EhValido) break;

                    if (new[] { ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL, ETipoAssinaturaDocumento.CERTIFICADO_GOVBR }.Contains(controle.TipoAssinaturaValorID))
                    {
                        controle.Documento.ConfiguraCadastroAnexo();
                        anexoService.Inserir(controle.Documento.Anexo, nomeBanco, usuarioLogado);
                        processo.EhValido = controle.Documento.Anexo.EhValido;
                    }
                    else
                    {
                        usuario.ValidarSenha(senha);
                        if (!usuario.EhValido) processo.AdicionarQuebrasDeRegra(usuario.ObterMensagens());
                    }

                    if (processo.EhValido) processo.AssinarDocumento(controle, usuario, cargo, usuarioLogado);
                    if (!processo.EhValido) break;

                    if (!Repository.Atualizar(processo))
                    {
                        processo.AdicionarQuebraDeRegra("Não foi possível assinar o(s) documento(s)!");
                        break;
                    }

                    EnviarEmailAssinatura(processo, controle.ProcessoAdmDocumentoID, usuarioLogado);
                }

                if (processo.EhValido)
                {
                    processo.AdicionarMensagemDeSucesso("Documento(s) assinado(s) com sucesso!");
                    transacao.Complete();
                }
                else
                    transacao.Dispose();
            }

            return processo;
        }

        public ProcessoAdministrativo BloquearDocumentoParaAssinatura(int processoAdministrativoID, int processoAdmDocumentoID, UsuarioLogado usuarioLogado)
        {
            var processo = ObterPorId(processoAdministrativoID);
            if (!processo.EhValido) return processo;

            processo.BloquearDocumentoParaAssinatura(processoAdmDocumentoID, usuarioLogado.UsuarioID);
            if (processo.EhValido && !Repository.Atualizar(processo)) processo.AdicionarQuebraDeRegra("Não foi possível alocar o documento para sua assinatura. Tente mais tarde!");

            return processo;
        }

        public void DesbloquearDocumentoParaAssinatura(UsuarioLogado usuarioLogado)
        {
            var documentos = repository.ObterDocumentosParaDesbloquearAssinatura(usuarioLogado.UsuarioID);
            if (!documentos.Any()) return;

            foreach (var processoAdmDocumento in documentos)
            {
                processoAdmDocumento.DesbloquearAssinatura();
            }

            repository.AtualizarTodos(documentos.ToList());
        }

        private void EnviarEmailSolicitarAssinaturaComNotificacao(ProcessoAdministrativo processo, int processoAdmDocumentoID, UsuarioLogado usuarioLogado)
        {
            var configuracaoSistema = configuracaoSistemaService.ObterConfiguracaoAtiva();
            var documento = processo.Documentos.First(x => x.ProcessoAdmDocumentoID == processoAdmDocumentoID);
            var argumentosEmail = new object[]
            {
                processo.NumeroProtocoloFormatado,
                $"Sua assinatura foi requisitada para o documento {documento.Titulo}(Id:{documento.ProcessoAdmDocumentoID})!" +processo.ObterAssuntoEInteressadosParaNotificacao()+$"<br><a href=\"{configuracaoSistema?.EnderecoDaAplicacao}/ProcessoAdministrativo/Assinar\">Clique aqui para assinar</a>",
                processo.UsuarioAtualizacao?.Nome ?? usuarioLogado.Nome,
                processo.DataAtualizacao?.ToString("F")
            };
            var tipoMensagemPadrao = ETipoMensagemPadrao.Email_Processo_Administrativo;
            var usuarios = new List<Usuario>();

            foreach (var assinador in documento.AssinaturasAtivasNaoAssinadas)
            {
                var usuario = _usuarioRepository.ObterPorID(assinador.UsuarioDeveAssinarID);
                if (usuario == null) continue;

                //if (usuario.PodeReceberNotificacaoEmail(ETipoConfiguracaoNotificacao.Processo_Administrativo))
                //    _enviarEmail.EnviarEmailNotificador(usuario.Email, tipoMensagemPadrao, argumentosEmail, "Processo Administrativo");

                usuarios.Add(usuario);
            }

            GerarNotificacao(processo.NumeroProtocoloFormatado, usuarios, tipoMensagemPadrao, argumentosEmail, usuarioLogado);
        }
        private void EnviarEmailAssinatura(ProcessoAdministrativo processo, int processoAdmDocumentoID, UsuarioLogado usuarioLogado)
        {
            if (!processo.MonitoresAtivos.Any()) return;
            var documento = processo.Documentos.First(x => x.ProcessoAdmDocumentoID == processoAdmDocumentoID);
            var argumentosEmail = new object[]
            {
                processo.NumeroProtocoloFormatado,
                $"O documento {documento.Titulo}(Id:{documento.ProcessoAdmDocumentoID}) foi assinado!" + processo.ObterAssuntoEInteressadosParaNotificacao()+ObterLinkParaAcessarProcessoAdm(processo.ProcessoAdministrativoID),
                processo.UsuarioAtualizacao.Nome,
                processo.DataAtualizacao?.ToString("F")
            };
            var tipoMensagemPadrao = ETipoMensagemPadrao.Email_Processo_Administrativo;
            var usuarios = new List<Usuario>();

            foreach (var monitor in processo.MonitoresAtivos)
            {
                var usuario = _usuarioRepository.ObterPorID(monitor.UsuarioID);
                if (usuario == null) continue;

                if (usuario.PodeReceberNotificacaoEmail(ETipoConfiguracaoNotificacao.Processo_Administrativo))
                    _enviarEmail.EnviarEmailNotificador(usuario.Email, tipoMensagemPadrao, argumentosEmail, "Processo Administrativo");

                usuarios.Add(usuario);
            }

            GerarNotificacao(processo.NumeroProtocoloFormatado, usuarios, tipoMensagemPadrao, argumentosEmail, usuarioLogado);
        }
    }
}