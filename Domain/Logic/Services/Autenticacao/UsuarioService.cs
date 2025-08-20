namespace Domain.Logic.Services.Autenticacao
{
    using System.Transactions;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using System;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Architecture;
    using Commons.Util;
    using ConstantTypes.Administracao;
    using ConstantTypes.Autenticacao;
    using Entities.Autenticacao;
    using Interfaces.Infra.Architecture;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using Interfaces.Service.Modules.Autenticacao;
    using System.Collections.Generic;
    using System.Linq;
    using Domain.Logic.ConstantTypes.Autenticacao.GovBr;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using static System.DateTime;

    public partial class UsuarioService : BaseService<Usuario>, IUsuarioService
    {
        private readonly IUsuarioRepository repository;
        private readonly IPessoaFisicaRepository pessoaFisicaRepository;
        private readonly IGrupoAcessoPerfilRepository grupoAcessoPerfilRepository;
        private readonly IEnviarEmail enviarEmail;
        private readonly IConfiguracaoSistemaRepository configuracaoSistemaRepository;
        private readonly IAnexoService anexoService;
        private readonly IExpedienteRepository expedienteRepository;
        private readonly IFeriadoRepository feriadoRepository;

        public UsuarioService(IUsuarioRepository repository, IPessoaFisicaRepository pessoaFisicaRepository, IGrupoAcessoPerfilRepository grupoAcessoPerfilRepository, IEnviarEmail enviarEmail, IConfiguracaoSistemaRepository configuracaoSistemaRepository, IAnexoService anexoService, IExpedienteRepository expedienteRepository, IFeriadoRepository feriadoRepository) : base(repository)
        {
            this.repository = repository;
            this.pessoaFisicaRepository = pessoaFisicaRepository;
            this.grupoAcessoPerfilRepository = grupoAcessoPerfilRepository;
            this.enviarEmail = enviarEmail;
            this.configuracaoSistemaRepository = configuracaoSistemaRepository;
            this.anexoService = anexoService;
            this.expedienteRepository = expedienteRepository;
            this.feriadoRepository = feriadoRepository;
        }

        public Usuario AutenticarApp(string cpf, string senha)
        {
            var usuario = Autenticar(cpf, senha);
            if (!usuario.EhValido) return usuario;

            usuario.VerificaSeEhAgenteFiscalDaFiscalizacao();
            if (usuario.EhValido) usuario.Senha = senha;

            return usuario;
        }

        public Usuario Autenticar(string cpf, string senha)
        {
            var usuario = new Usuario();
            usuario.ValidarDadosAutenticacao(cpf, senha);
            if (!usuario.EhValido) return usuario;

            usuario = ObterPorCpf(cpf);
            if (!usuario.EhValido) return usuario;

            usuario.ValidarSenha(senha);
            if (!usuario.EhValido)
            {
                usuario.LimparMensagem();
                usuario.AdicionarQuebraDeRegra("Usuário e senha incorretos!");
                return usuario;
            }

            usuario.ValidarUsuarioAutenticacao();
            return usuario;
        }

        public Usuario NovoUsuarioLeigo(int pessoaID, EOrigemCadastro origemCadastro, UsuarioLogado usuarioLogado)
        {
            var usuario = new Usuario();
            var pessoa = pessoaFisicaRepository.ObterPorID(pessoaID);
            var grupoAcessoPerfil = grupoAcessoPerfilRepository.ObterGrupoAcessoPerfilLeigo();
            if (pessoa == null)
            {
                usuario.AdicionarQuebraDeRegra("Pessoa física informada não possui cadastro no sistema!");
                return usuario;
            }

            if (grupoAcessoPerfil == null)
            {
                usuario.AdicionarQuebraDeRegra("Não foi possível obter o Grupo acesso perfil!");
                return usuario;
            }

            if (pessoa.Usuarios.Any()) return AssociarGrupoAcessoPerfilAoUsuarioExistente(pessoa.Usuarios.First(), grupoAcessoPerfil, usuarioLogado);

            return InserirUsuario(usuario, pessoa, grupoAcessoPerfil, origemCadastro, usuarioLogado);
        }

        public Usuario NovoUsuarioPorPerfil(int pessoaID, EPerfil perfil, UsuarioLogado usuarioLogado)
        {
            var usuario = new Usuario();
            var pessoa = pessoaFisicaRepository.ObterPorID(pessoaID);
            var grupoAcessoPerfil = grupoAcessoPerfilRepository.ObterGrupoAcessoPerfiPorPerfilEGrupoAcesso(perfil,EGrupoAcesso.CREA);
            if (pessoa == null)
            {
                usuario.AdicionarQuebraDeRegra("Pessoa física informada não possui cadastro no sistema!");
                return usuario;
            }
            if (grupoAcessoPerfil == null)
            {
                usuario.AdicionarQuebraDeRegra("Não foi possível obter o Grupo acesso perfil!");
                return usuario;
            }

            if (pessoa.Usuarios.Any()) return AssociarGrupoAcessoPerfilAoUsuarioExistente(pessoa.Usuarios.First(), grupoAcessoPerfil, usuarioLogado);

            return InserirUsuario(usuario, pessoa, grupoAcessoPerfil, EOrigemCadastro.ECrea, usuarioLogado);
        }

        private Usuario InserirUsuario(Usuario usuario,PessoaFisica pessoa, GrupoAcessoPerfil grupoAcessoPerfil, EOrigemCadastro origemCadastro, UsuarioLogado usuarioLogado)
        {
            if (repository.ExisteUsuarioComEmailInformado(pessoa.Email))
            {
                usuario.AdicionarQuebraDeRegra($"Já existe usuário cadastrado pare este e-mail: {pessoa.Email}.");
                return usuario;
            }

            usuario.Novo(pessoa, origemCadastro, usuarioLogado.UsuarioID);
            usuario.ConfigurarValidadeSenha(configuracaoSistemaRepository.ObterConfiguracaoAtiva());

            var senha = usuario.NovaSenhaAleatoria();
            usuario.AdicionarSenhaNoHistorico(usuarioLogado.UsuarioID);
            if (!usuario.EstadoValido()) return usuario;

            usuario.AdicionarUsuarioGrupoAcessoPerfil(grupoAcessoPerfil.GrupoAcessoPerfilID, usuarioLogado.UsuarioID);
            if (usuario.EhValido && _repository.Inserir(usuario))
            {
                usuario.AdicionarMensagem("Usuário cadastrado com sucesso!", ETipoMensagem.SUCESSO);
                
                if (origemCadastro == EOrigemCadastro.ECrea) enviarEmail.EnviarEmailSenha(usuario, true);
            }
            else
                usuario.AdicionarQuebraDeRegra("Não foi possível cadastrar o usuário!");

            return usuario;
        }

        public Usuario ObterParaVisualizar(UsuarioLogado usuarioLogado)
        {
            return ObterPorID(usuarioLogado.UsuarioID);
        }
        public Usuario InserirConfiguracaoNotificacao(List<UsuarioConfiguracaoNotificacao> configuracoes, UsuarioLogado usuarioLogado)
        {
            var usuario = ObterPorID(usuarioLogado.UsuarioID);
            if (!usuario.EhValido) return usuario;

            usuario.AdicionarConfiguracaoNotificacao(configuracoes);
            if (!usuario.EhValido) return usuario;

            usuario.EhValido = repository.Atualizar(usuario);
            usuario.AdicionarMensagem(usuario.EhValido ? "Configurações de notificação cadastrada com sucesso!" : "Não foi possível cadastrar as configurações de notificação!", usuario.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return usuario;
        }
        public Usuario AdicionarHistoricoLogin(UsuarioHistoricoLogin historicoLogin)
        {
            var usuario = ObterPorID(historicoLogin.UsuarioID);
            if (!usuario.EhValido) return usuario;

            usuario.AdicionarHistoricoLogin(historicoLogin);
            if (!usuario.EhValido) return usuario;

            usuario.EhValido = repository.Atualizar(usuario);
            usuario.AdicionarMensagem(usuario.EhValido ? "Histórico adicionado com sucesso!" : "Não foi possível adicionar o histórico!", usuario.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return usuario;
        }
        public Usuario SolicitarRedefinicaoSenha(string cpf, string ip)
        {
            var usuario = ObterPorCpf(cpf);

            if (!usuario.EhValido) return usuario;

            usuario.SolicitarRedefinicaoSenha(ip);

            if (!usuario.EhValido) return usuario;

            var configuracaoSistema = configuracaoSistemaRepository.ObterConfiguracaoAtiva();
            if (configuracaoSistema == null)
            {
                usuario.AdicionarQuebraDeRegra("Erro ao obter a configuração do sistema!");
                return usuario;
            }

            var argumentosEmail = new object[]
            {
                $"{configuracaoSistema.EnderecoDaAplicacao}/Usuario/AlterarSenhaExterno/{usuario.UltimaSolicitacaoRedefinicaoDeSenha.Codigo}",
                configuracaoSistema.TelefoneDeSuporte,
                configuracaoSistema.EmailDeSuporte
            };

            if (repository.Atualizar(usuario))
            {
                enviarEmail.EnviarEmailNotificador(usuario.Email, ETipoMensagemPadrao.Email_Recuperação_de_Senha, argumentosEmail, "Recuperação de Senha");
                usuario.AdicionarMensagem($"As instruções para alterar a senha foram enviadas ao e-mail (****{usuario.Email.Substring(4)})!", ETipoMensagem.INFORMATIVO);
            }
            else
                usuario.AdicionarQuebraDeRegra("O sistema não pode recuperar a senha, tente novamente mais tarde se o erro persistir contacte o atendimento.");

            return usuario;
        }

        public Usuario AlterarSenha(string senhaAtual, string novoaSenha, UsuarioLogado usuarioLogado)
        {
            return AlterarSenha(senhaAtual, novoaSenha, usuarioLogado.UsuarioID);
        }

        public Usuario AlterarSenha(string senhaAtual, string novoaSenha, int usuarioID)
        {
            var usuario = ObterPorID(usuarioID);

            if (!usuario.EhValido) return usuario;

            usuario.AlterarSenha(senhaAtual, novoaSenha, configuracaoSistemaRepository.ObterConfiguracaoAtiva(), usuarioID);

            if (!usuario.EhValido) return usuario;

            if (repository.Atualizar(usuario))
                usuario.AdicionarMensagemDeSucesso("Senha alterada com sucesso!");
            else
                usuario.AdicionarQuebraDeRegra("Não foi possivel alterar a senha!");

            return usuario;
        }
        public Usuario AlterarSenhaExterno(Guid codigo, string novoaSenha)
        {
            var usuario = repository.ObterPorCodigoDaSolicitacaoRedefinicaoDeSenha(codigo);

            if (usuario == null)
            {
                usuario = new Usuario();
                usuario.AdicionarQuebraDeRegra("Código inválido!");
                return usuario;
            }

            usuario.AlterarSenha(codigo, novoaSenha, configuracaoSistemaRepository.ObterConfiguracaoAtiva(), usuario.UsuarioID);

            if (!usuario.EhValido) return usuario;

            if (repository.Atualizar(usuario))
                usuario.AdicionarMensagemDeSucesso("Senha alterada com sucesso!");
            else
                usuario.AdicionarQuebraDeRegra("Não foi possivel alterar a senha!");

            return usuario;
        }
        public Usuario SalvarAvatar(Anexo anexo, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var usuario = ObterPorID(usuarioLogado.UsuarioID);
            if (!usuario.EhValido) return usuario;


            using (var scopeAvatar = new TransactionScope())
            {

                if (usuario.SumarioAnexoID.HasValue)
                {
                    var avatarAnterior = anexoService.Cancelar(usuario.SumarioAnexo.ArquivoID, usuarioLogado);
                    if (!avatarAnterior.EhValido)
                    {
                        usuario.AdicionarQuebrasDeRegra(avatarAnterior.ObterMensagens());
                        return usuario;
                    }
                }

                anexo.PreencherCamposNomeChavePrimariaTabela(typeof(Usuario).FullName, usuario.UsuarioID);
                anexoService.Inserir(anexo, nomeBanco, usuarioLogado);
                if (!anexo.EhValido)
                {
                    usuario.AdicionarQuebrasDeRegra(anexo.ObterMensagens());
                    return usuario;
                }

                usuario.InformarSumarioAnexo(anexo.SumarioAnexo, usuarioLogado.UsuarioID);

                if (repository.Atualizar(usuario))
                {
                    usuario.AdicionarMensagemDeSucesso("Avatar salvo com sucesso!");
                    scopeAvatar.Complete();
                }
                else
                    usuario.AdicionarQuebraDeRegra("Não foi possível salvar o avatar!");

                return usuario;
            }
        }
        private Usuario AssociarGrupoAcessoPerfilAoUsuarioExistente(Usuario usuario, GrupoAcessoPerfil grupoAcessoPerfil, UsuarioLogado usuarioLogado)
        {
            if (usuario.PossuiPerfilAtivo(grupoAcessoPerfil.GrupoAcessoID, grupoAcessoPerfil.PerfilID)) return usuario;

            usuario.AdicionarUsuarioGrupoAcessoPerfil(grupoAcessoPerfil.GrupoAcessoPerfilID, usuarioLogado.UsuarioID);

            if (usuario.EhValido && repository.Atualizar(usuario))
                usuario.AdicionarMensagem($"Perfil {grupoAcessoPerfil.Perfil?.Nome} atribuido com sucesso!", ETipoMensagem.SUCESSO);
            else
                usuario.AdicionarQuebraDeRegra($"Não foi possível atribuir o perfil {grupoAcessoPerfil.Perfil?.Nome} para o usuário!");

            return usuario;
        }
        private Usuario ObterPorID(int usuarioID)
        {
            var usuario = repository.ObterPorID(usuarioID);
            if (usuario != null) return usuario;

            usuario = new Usuario();
            usuario.AdicionarQuebraDeRegra("Não foi possível obter o usuário!");
            return usuario;
        }
        private Usuario ObterPorCpf(string cpf)
        {
            var usuario = repository.ObterPorCpf(cpf);

            if (usuario != null) return usuario;

            usuario = new Usuario();
            usuario.AdicionarQuebraDeRegra($"Não foi possível obter o usuário para este CPF {cpf.FormatarCPF()}!");
            return usuario;
        }        
    }
}