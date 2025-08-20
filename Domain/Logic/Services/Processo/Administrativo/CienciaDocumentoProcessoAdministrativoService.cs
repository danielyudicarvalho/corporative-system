namespace Domain.Logic.Services.Processo.Administrativo
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Processo.Administrativo;
    using Entities.Autenticacao;
    using Entities.Poco.Processo.Administrativo;
    using Entities.Processo.Administrativo.Documento;
    using Interfaces.Infra.Architecture;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Repository.Modules.Processo.Administrativo;
    using Interfaces.Service.Modules.Administracao;
    using Interfaces.Service.Modules.Cadastro;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class CienciaDocumentoProcessoAdministrativoService : BaseProcessoAdministrativoService, ICienciaDocumentoProcessoAdministrativoService
    {
        private new readonly IProcessoAdmDocumentoCienciaRepository _repository;
        private readonly IProcessoAdmDocumentoRepository _processoAdmDocumentoRepository;
        private readonly IAreaRepository _areaRepository;

        public CienciaDocumentoProcessoAdministrativoService(IProcessoAdmDocumentoCienciaRepository repository, IProcessoAdministrativoRepository processoAdministrativoRepository,
            IUsuarioRepository usuarioRepository, IEnviarEmail enviarEmail, IProcessoAdmDocumentoRepository processoAdmDocumentoRepository, IAreaRepository areaRepository, INotificacaoService notificacaoService,
            IMensagemPadraoService mensagemPadraoService, IConfiguracaoSistemaService configuracaoSistemaService) : base(processoAdministrativoRepository, usuarioRepository, enviarEmail, notificacaoService, mensagemPadraoService,configuracaoSistemaService)
        {
            _repository = repository;
            _processoAdmDocumentoRepository = processoAdmDocumentoRepository;
            _areaRepository = areaRepository;
        }

        public ProcessoAdmDocumento ValidarParaSolicitarCiencia(int processoAdmDocumentoID, UsuarioLogado usuarioLogado)
        {
            var processoAdmDocumento = ObterDocumento(processoAdmDocumentoID);
            if (!processoAdmDocumento.EhValido) return processoAdmDocumento;

            processoAdmDocumento.VerificaSeCienciaPodeSerSolicitada(usuarioLogado);
            return processoAdmDocumento;
        }

        public ProcessoAdmDocumento SolicitarCiencia(SolicitarCienciaDocumentoProcessoAdmPoco solicitarCiencia, UsuarioLogado usuarioLogado)
        {
            var processoAdmDocumento = EstadoValidoSolicitarCiencia(solicitarCiencia, usuarioLogado);
            if (!processoAdmDocumento.EhValido) return processoAdmDocumento;

            if (solicitarCiencia.TodasAsAreas)
            {
                processoAdmDocumento = AdicionarTodasAsAreas(processoAdmDocumento, usuarioLogado);
                if (!processoAdmDocumento.EhValido) return processoAdmDocumento;
            }
            else if (solicitarCiencia.AreasSolicitarCiencia.Any())
            {
                processoAdmDocumento = AdicionarPorAreas(processoAdmDocumento, usuarioLogado, solicitarCiencia.AreasSolicitarCiencia);
                if (!processoAdmDocumento.EhValido) return processoAdmDocumento;
            }

            if (solicitarCiencia.TodosOsUsuarios)
            {
                processoAdmDocumento = AdicionarTodosOsUsuarios(processoAdmDocumento, usuarioLogado);
                if (!processoAdmDocumento.EhValido) return processoAdmDocumento;
            }
            else if (solicitarCiencia.UsuariosSolicitarCiencia.Any())
            {
                processoAdmDocumento = AdicionarPorUsuarios(processoAdmDocumento, usuarioLogado, solicitarCiencia.UsuariosSolicitarCiencia);
                if (!processoAdmDocumento.EhValido) return processoAdmDocumento;
            }

            processoAdmDocumento.DataVisto = null;
            processoAdmDocumento.EhValido = _processoAdmDocumentoRepository.Atualizar(processoAdmDocumento);
            if (processoAdmDocumento.EhValido)
            {
                processoAdmDocumento.AdicionarMensagem($"A ciência ao documento {processoAdmDocumento.Titulo} foi solicitada com sucesso!", ETipoMensagem.SUCESSO);
                EnviarEmailComNotificacaoAposSolicitarCiencia(processoAdmDocumento, usuarioLogado);
            }
            else
                processoAdmDocumento.AdicionarMensagem($"Não foi possível solicitar a ciência do documento {processoAdmDocumento.Titulo}!", ETipoMensagem.ERRO);

            return processoAdmDocumento;
        }

        public ProcessoAdmDocumentoCiencia DarCiencia(ProcessoAdmDocumentoCiencia processoAdmDocumentoCiencia, string senha, UsuarioLogado usuarioLogado)
        {
            Usuario usuario = null;
            processoAdmDocumentoCiencia = EstadoValidoCiencia(processoAdmDocumentoCiencia, senha, usuarioLogado, ref usuario);
            if (!processoAdmDocumentoCiencia.EhValido) return processoAdmDocumentoCiencia;

            processoAdmDocumentoCiencia.DarCiencia(usuario);
            processoAdmDocumentoCiencia.EhValido = _repository.Atualizar(processoAdmDocumentoCiencia);
            if (processoAdmDocumentoCiencia.EhValido)
            {
                EnviarEmailComNotificacaoAposDarCiencia(processoAdmDocumentoCiencia, usuarioLogado);
                processoAdmDocumentoCiencia.AdicionarMensagem($"A ciência ao documento {processoAdmDocumentoCiencia.ProcessoAdmDocumento.Titulo} foi realizada com sucesso!", ETipoMensagem.SUCESSO);
            }
            else
                processoAdmDocumentoCiencia.AdicionarMensagem($"Não foi possível realizar a ciência do documento {processoAdmDocumentoCiencia.ProcessoAdmDocumento.Titulo}!", ETipoMensagem.ERRO);

            return processoAdmDocumentoCiencia;
        }

        public ProcessoAdmDocumentoCiencia ExcluirCiencia(int processoAdmDocumentoCienciaID, UsuarioLogado usuarioLogado)
        {
            var processoAdmDocumentoCiencia = ObterPorID(processoAdmDocumentoCienciaID);
            if (!processoAdmDocumentoCiencia.EhValido) return processoAdmDocumentoCiencia;

            processoAdmDocumentoCiencia.Excluir(usuarioLogado);
            if (!processoAdmDocumentoCiencia.EhValido) return processoAdmDocumentoCiencia;

            processoAdmDocumentoCiencia.EhValido = _repository.Atualizar(processoAdmDocumentoCiencia);
            if (processoAdmDocumentoCiencia.EhValido)
                processoAdmDocumentoCiencia.AdicionarMensagem($"Ciência do documento {processoAdmDocumentoCiencia.ProcessoAdmDocumento.Titulo} {(processoAdmDocumentoCiencia.AreaNotificadaID.HasValue ? "da área" : "do usuário")} {processoAdmDocumentoCiencia.AreaNotificada?.Descricao ?? processoAdmDocumentoCiencia.UsuarioNotificado.Nome} foi excluída com sucesso!", ETipoMensagem.SUCESSO);
            else
                processoAdmDocumentoCiencia.AdicionarMensagem($"Não foi possível excluir a ciência documento {processoAdmDocumentoCiencia.ProcessoAdmDocumento.Titulo} para {(processoAdmDocumentoCiencia.AreaNotificadaID.HasValue ? "da área" : "do usuário")} {processoAdmDocumentoCiencia.AreaNotificada?.Descricao ?? processoAdmDocumentoCiencia.UsuarioNotificado.Nome}!", ETipoMensagem.ERRO);

            return processoAdmDocumentoCiencia;
        }

        private ProcessoAdmDocumento ObterDocumento(int processoAdmDocumentoID)
        {
            var processoAdmDocumento = _processoAdmDocumentoRepository.ObterPorID(processoAdmDocumentoID);
            if (processoAdmDocumento == null)
            {
                processoAdmDocumento = new ProcessoAdmDocumento();
                processoAdmDocumento.AdicionarQuebraDeRegra("Documento não encontrado!");
            }
            return processoAdmDocumento;
        }
        private ProcessoAdmDocumento EstadoValidoSolicitarCiencia(SolicitarCienciaDocumentoProcessoAdmPoco solicitarCiencia, UsuarioLogado usuarioLogado)
        {
            var processoAdmDocumento = ValidarParaSolicitarCiencia(solicitarCiencia.ProcessoAdmDocumentoID, usuarioLogado);
            if (!processoAdmDocumento.EhValido) return processoAdmDocumento;

            if (!solicitarCiencia.EstadoValido())
            {
                processoAdmDocumento.EhValido = false;
                processoAdmDocumento.AdicionarMensagens(solicitarCiencia.ObterMensagens());
            }

            return processoAdmDocumento;
        }
        private ProcessoAdmDocumento AdicionarTodasAsAreas(ProcessoAdmDocumento processoAdmDocumento, UsuarioLogado usuarioLogado)
        {
            var areas = _areaRepository.ObterAreasAtivasQueContenhamPessoaAreaValidaComUsuarioAtivo();
            if (!areas.Any())
            {
                processoAdmDocumento.AdicionarQuebraDeRegra("Não existem áreas válidas!");
                return processoAdmDocumento;
            }

            foreach (var area in areas)
            {
                if (processoAdmDocumento.Ciencias.Any(c => c.SituacaoValorID == ESituacaoProcessoAdmDocumentoCiencia.ATIVO && c.AreaNotificadaID == area.AreaID)) continue;

                processoAdmDocumento.AdicionarSolicitacaoCiencia(new ProcessoAdmDocumentoCiencia(usuarioLogado.UsuarioID, processoAdmDocumento.Processo.AreaAtualID, area));
            }

            return processoAdmDocumento;
        }
        private ProcessoAdmDocumento AdicionarTodosOsUsuarios(ProcessoAdmDocumento processoAdmDocumento, UsuarioLogado usuarioLogado)
        {
            var usuarios = _usuarioRepository.ObterUsuariosLotadosEmAreasAtivas();
            if (!usuarios.Any())
            {
                processoAdmDocumento.AdicionarQuebraDeRegra("Não existem usuários válidos!");
                return processoAdmDocumento;
            }

            if (processoAdmDocumento.Processo.NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Restrito)
            {
                if (usuarios.Count() != processoAdmDocumento.Processo.NivelAcessosAtivos.Count() || processoAdmDocumento.Processo.NivelAcessosAtivos.Any(x => usuarios.All(u => u.UsuarioID != x.UsuarioID)))
                {
                    processoAdmDocumento.AdicionarQuebraDeRegra($"Para processo de nível {processoAdmDocumento.Processo.NivelAcessoValorID.Descricao()} todos os usuários devem estar cadastrados no nível de acesso para poder informar a opção Todos os Usuários?!");
                    return processoAdmDocumento;
                }
            }

            foreach (var usuario in usuarios)
            {
                if (processoAdmDocumento.Ciencias.Any(c => c.SituacaoValorID == ESituacaoProcessoAdmDocumentoCiencia.ATIVO && c.UsuarioNotificadoID == usuario.UsuarioID)) continue;

                processoAdmDocumento.AdicionarSolicitacaoCiencia(new ProcessoAdmDocumentoCiencia(usuarioLogado.UsuarioID, processoAdmDocumento.Processo.AreaAtualID, usuario));
            }

            return processoAdmDocumento;
        }
        private ProcessoAdmDocumento AdicionarPorAreas(ProcessoAdmDocumento processoAdmDocumento, UsuarioLogado usuarioLogado, List<int> areas)
        {
            areas.ForEach(areaID => processoAdmDocumento.AdicionarSolicitacaoCiencia(new ProcessoAdmDocumentoCiencia(usuarioLogado.UsuarioID, processoAdmDocumento.Processo.AreaAtualID, _areaRepository.ObterPorID(areaID))));
            return processoAdmDocumento;
        }
        private ProcessoAdmDocumento AdicionarPorUsuarios(ProcessoAdmDocumento processoAdmDocumento, UsuarioLogado usuarioLogado, List<int> usuarios)
        {
            usuarios.ForEach(usuarioID => processoAdmDocumento.AdicionarSolicitacaoCiencia(new ProcessoAdmDocumentoCiencia(usuarioLogado.UsuarioID, processoAdmDocumento.Processo.AreaAtualID, _usuarioRepository.ObterPorID(usuarioID))));
            return processoAdmDocumento;
        }
        private ProcessoAdmDocumentoCiencia EstadoValidoCiencia(ProcessoAdmDocumentoCiencia processoAdmDocumentoCiencia, string senha, UsuarioLogado usuarioLogado, ref Usuario usuario)
        {
            processoAdmDocumentoCiencia = ObterPorID(processoAdmDocumentoCiencia.ProcessoAdmDocumentoCienciaID);
            if (!processoAdmDocumentoCiencia.EhValido) return processoAdmDocumentoCiencia;

            usuario = _usuarioRepository.ObterPorID(usuarioLogado.UsuarioID);
            processoAdmDocumentoCiencia.VerificaSePodeDarCiencia(usuario, senha);
            return processoAdmDocumentoCiencia;
        }
        private void EnviarEmailComNotificacaoAposDarCiencia(ProcessoAdmDocumentoCiencia processoAdmDocumentoCiencia, UsuarioLogado usuarioLogado)
        {
            var usuarios = new List<Usuario>();

            var argumentosEmail = new object[]
            {
                processoAdmDocumentoCiencia.ProcessoAdmDocumento.Processo.NumeroProtocoloFormatado,
                $"O documento {processoAdmDocumentoCiencia.ProcessoAdmDocumento.Titulo}(Id:{processoAdmDocumentoCiencia.ProcessoAdmDocumentoID}) foi vistado!"+ObterLinkParaAcessarProcessoAdm(processoAdmDocumentoCiencia.ProcessoAdmDocumento.ProcessoAdministrativoID),
                processoAdmDocumentoCiencia.UsuarioVisto.Nome,
                processoAdmDocumentoCiencia.DataVisto.Value.ToString("F")
            };
            var tipoMensagemPadrao = ETipoMensagemPadrao.Email_Processo_Administrativo;

            foreach (var monitor in processoAdmDocumentoCiencia.ProcessoAdmDocumento.Processo.MonitoresAtivos)
            {
                var usuario = _usuarioRepository.ObterPorID(monitor.UsuarioID);
                if (usuario == null) continue;

                if (usuario.PodeReceberNotificacaoEmail(ETipoConfiguracaoNotificacao.Processo_Administrativo))
                    _enviarEmail.EnviarEmailNotificador(usuario.Email, tipoMensagemPadrao, argumentosEmail, "Processo Administrativo");

                usuarios.Add(usuario);
            }

            GerarNotificacao(processoAdmDocumentoCiencia.ProcessoAdmDocumento.Processo.NumeroProtocoloFormatado, usuarios, tipoMensagemPadrao, argumentosEmail, usuarioLogado);
        }
        private void EnviarEmailComNotificacaoAposSolicitarCiencia(ProcessoAdmDocumento processoAdmDocumento, UsuarioLogado usuarioLogado)
        {

            var configuracaoSistema = configuracaoSistemaService.ObterConfiguracaoAtiva();

            var argumentosEmail = new object[]
            {
                processoAdmDocumento.Processo.NumeroProtocoloFormatado,
                $"Sua ciência foi requisitada para o documento {processoAdmDocumento.Titulo}(Id:{processoAdmDocumento.ProcessoAdmDocumentoID})!"+processoAdmDocumento.Processo?.ObterAssuntoEInteressadosParaNotificacao()+$"<br><a href=\"{configuracaoSistema?.EnderecoDaAplicacao}/ProcessoAdministrativo/DarCiencia\">Clique aqui para dar ciência</a>",
                usuarioLogado.Nome,
                Now.ToString("F")
            };
            var tipoMensagemPadrao = ETipoMensagemPadrao.Email_Processo_Administrativo;
            var usuarios = new List<Usuario>();

            foreach (var processoAdmDocumentoCiencia in processoAdmDocumento.CienciasComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO).Where(x => x.EnviarEmail))
            {
                if (processoAdmDocumentoCiencia.UsuarioNotificadoID.HasValue)
                {
                    if (processoAdmDocumentoCiencia.UsuarioNotificado.PodeReceberNotificacaoEmail(ETipoConfiguracaoNotificacao.Processo_Administrativo))
                        _enviarEmail.EnviarEmailNotificador(processoAdmDocumentoCiencia.UsuarioNotificado.Email, tipoMensagemPadrao, argumentosEmail, "Processo Administrativo");

                    usuarios.Add(processoAdmDocumentoCiencia.UsuarioNotificado);
                }
                else
                {
                    var usuariosPorArea = _usuarioRepository.ObterUsuariosLotadosNaArea(processoAdmDocumentoCiencia.AreaNotificadaID ?? 0);
                    foreach (var usuario in usuariosPorArea)
                    {
                        if (usuario.PodeReceberNotificacaoEmail(ETipoConfiguracaoNotificacao.Processo_Administrativo))
                            _enviarEmail.EnviarEmailNotificador(usuario.Email, tipoMensagemPadrao, argumentosEmail, "Processo Administrativo");

                        usuarios.Add(usuario);
                    }
                }
            }

            GerarNotificacao(processoAdmDocumento.Processo.NumeroProtocoloFormatado, usuarios, tipoMensagemPadrao, argumentosEmail, usuarioLogado);
        }
        private ProcessoAdmDocumentoCiencia ObterPorID(int processoAdmDocumentoCienciaID)
        {
            var processoAdmDocumentoCiencia = _repository.ObterPorID(processoAdmDocumentoCienciaID);
            if (processoAdmDocumentoCiencia == null)
            {
                processoAdmDocumentoCiencia = new ProcessoAdmDocumentoCiencia();
                processoAdmDocumentoCiencia.AdicionarQuebraDeRegra("Solicitação de ciência não encontrada!");
            }
            return processoAdmDocumentoCiencia;
        }
    }
}