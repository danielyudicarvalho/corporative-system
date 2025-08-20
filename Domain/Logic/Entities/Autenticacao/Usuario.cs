namespace Domain.Logic.Entities.Autenticacao
{
    using Cadastro.Arquivo;
    using Tarefa;
    using Administracao;
    using Architecture;
    using Cadastro.PF;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Autenticacao;
    using Fiscalizacao.FichaVisita;
    using Processo.Administrativo;
    using Processo.Administrativo.Documento;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    using Domain.Logic.ConstantTypes.Autenticacao.GovBr;
    public class Usuario : BaseEntity
    {

        public Usuario()
        {
            OrigemCadastroValorID = EOrigemCadastro.ECrea;
        }


        public int UsuarioID { get; set; }
        public int PessoaID { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }
        public DateTime? DataValidadeSenha { get; set; }
        public ESituacao SituacaoSenhaID { get; set; }
        public ESituacao SituacaoUsuarioID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public bool EmailValido { get; set; }
        public string Img { get; set; }
        public string Nome => PessoaFisica?.Nome;
        public string NomeEmail => $"{Nome} - {Email}";
        public int? SumarioAnexoID { get; set; }

        public int? UltimoUsuarioHistoricoRedefinirSenhaID { get; set; }

        public EOrigemCadastro OrigemCadastroValorID { get; set; }

        public Guid? AvatarArquivoID => SumarioAnexo?.ArquivoID;

        public virtual PessoaFisica PessoaFisica { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual SumarioAnexo SumarioAnexo { get; set; }

        public virtual UsuarioHistoricoRedefinirSenha UltimaSolicitacaoRedefinicaoDeSenha { get; set; }

        public virtual ICollection<Servico> ServicosPermitidos { get; set; } = new List<Servico>();
        public virtual ICollection<UsuarioGrupoAcessoPerfil> UsuarioGrupoAcessoPerfils { get; set; } = new List<UsuarioGrupoAcessoPerfil>();
        public virtual ICollection<FichaVisita> FichasVisitaCadastradas { get; set; } = new List<FichaVisita>();
        public virtual ICollection<ProcessoAdmControleAssinatura> ControleDeAssinaturas { get; set; } = new List<ProcessoAdmControleAssinatura>();
        public virtual ICollection<UsuarioHistoricoSenha> HistoricoSenhas { get; set; } = new List<UsuarioHistoricoSenha>();
        public virtual ICollection<UsuarioHistoricoRedefinirSenha> HistoricoRedefinicoesDeSenha { get; set; } = new List<UsuarioHistoricoRedefinirSenha>();
        public virtual ICollection<TarefaClassificacao> TerefaClassificacoes { get; set; } = new List<TarefaClassificacao>();
        public virtual ICollection<TarefaAnotacao> TerefaAnotacoes { get; set; } = new List<TarefaAnotacao>();
        public virtual ICollection<ProcessoAdmDocumento> DocumentosProcessoAdm { get; set; } = new List<ProcessoAdmDocumento>();
        public virtual ICollection<UsuarioConfiguracaoNotificacao> ConfiguracoesNotificacao { get; set; } = new List<UsuarioConfiguracaoNotificacao>();
        public virtual ICollection<UsuarioHistoricoLogin> HistoricosLogins { get; set; } = new List<UsuarioHistoricoLogin>();
        public IEnumerable<UsuarioGrupoAcessoPerfil> UsuarioGrupoAcessoPerfilsAtivos => UsuarioGrupoAcessoPerfils.Where(x => x.SituacaoID == ESituacao.ATIVO);
        public IEnumerable<UsuarioConfiguracaoNotificacao> ConfiguracoesNotificacaoAtivas => ConfiguracoesNotificacao.Where(x => x.SituacaoValorID == ESituacaoUsuarioConfiguracaoNotificacao.ATIVA);
        public IEnumerable<UsuarioConfiguracaoNotificacao> ConfiguracoesNotificacaoCanceladas => ConfiguracoesNotificacao.Where(x => x.SituacaoValorID == ESituacaoUsuarioConfiguracaoNotificacao.CANCELADA);

        //NAO MAPEADO
        public string NovaSenhaGerada { get; private set; }


        public override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Email) || !Email.ValidaEmail())
                AdicionarQuebraDeRegra("Informe um e-mail  válido.");

            if (PessoaID <= 0)
                AdicionarQuebraDeRegra("Pessoa física não informada!");

            if (SituacaoSenhaID == 0)
                AdicionarQuebraDeRegra("Situação da senha não informada!");

            if (SituacaoUsuarioID == 0)
                AdicionarQuebraDeRegra("Situação não informada!");

            return EhValido;
        }

        public void AdicionarSenhaNoHistorico(int usuarioID, int? usuarioHistoricoRedefinirSenhaID = null)
        {
            var historicoSenha = new UsuarioHistoricoSenha(Senha, usuarioID, usuarioHistoricoRedefinirSenhaID);

            if (historicoSenha.EstadoValido())
                HistoricoSenhas.Add(historicoSenha);
            else
            {
                AdicionarMensagens(historicoSenha.ObterMensagens());
                EhValido = false;
            }
        }

        public void AlterarSenha(string senhaAtual, string novaSenha, ConfiguracaoSistema configuracaoSistema, int usuarioID)
        {
            ValidarSenha(senhaAtual);
            AlterarSenha(novaSenha, configuracaoSistema, usuarioID);
        }

        public void AlterarSenha(Guid codigo, string novaSenha, ConfiguracaoSistema configuracaoSistema, int usuarioID)
        {
            ValidarCodigoRecuperacaoSenha(codigo);
            AlterarSenha(novaSenha, configuracaoSistema, usuarioID, UltimoUsuarioHistoricoRedefinirSenhaID);
        }

        internal void SolicitarRedefinicaoSenha(string ip)
        {
            var solicitacao = new UsuarioHistoricoRedefinirSenha(UsuarioID, ip, Email);

            if (solicitacao.EstadoValido())
                UltimaSolicitacaoRedefinicaoDeSenha = solicitacao;
            else
                AdicionarQuebrasDeRegra(solicitacao.ObterMensagens());
        }

        public void ValidarSenha(string senha)
        {
            if (string.IsNullOrWhiteSpace(senha) || !Util.Md5.Compare(senha, Senha))
                AdicionarQuebraDeRegra("Senha incorreta!");
        }

        public void ValidarCodigoRecuperacaoSenha(Guid codigo)
        {
            if (UltimaSolicitacaoRedefinicaoDeSenha == null)
            {
                AdicionarQuebraDeRegra("Não existe solicitação de recuperação de senha!");
                return;
            }

            UltimaSolicitacaoRedefinicaoDeSenha.ValidarRecuperacaoDeSenha(codigo);

            if (UltimaSolicitacaoRedefinicaoDeSenha.EhValido) return;

            AdicionarQuebrasDeRegra(UltimaSolicitacaoRedefinicaoDeSenha.ObterMensagens());

        }

        public void ValidarDadosAutenticacao(string cpf, string senha)
        {
            if (string.IsNullOrWhiteSpace(cpf))
                AdicionarQuebraDeRegra("Informe o CPF!");
            else if (!cpf.ValidarCPF())
                AdicionarQuebraDeRegra("CPF inválido!");

            if (string.IsNullOrWhiteSpace(senha))
                AdicionarQuebraDeRegra("Informe a senha!");
        }

        internal void Cancelar(int usuarioID)
        {
            if (SituacaoUsuarioID == ESituacao.CANCELADO) return;

            SituacaoUsuarioID = ESituacao.CANCELADO;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        public void Ativar(int usuarioID)
        {
            if (SituacaoUsuarioID == ESituacao.ATIVO) return;

            SituacaoUsuarioID = ESituacao.ATIVO;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        public void ValidarUsuarioAutenticacao()
        {
            if (SituacaoUsuarioID != ESituacao.ATIVO)
                AdicionarQuebraDeRegra($"Usuário está {SituacaoUsuarioID.Descricao()} no sistema. Para mais informações entre em contato com o atendimento.");
        }

        public void VerificaSeEhAgenteFiscalDaFiscalizacao()
        {
            if (!PessoaFisica.EhAgenteFiscalDaFiscalizacao)
                AdicionarQuebraDeRegra("O usuário não é fiscal.");
        }

        public void VerificaSePodeSolicitarCiencia()
        {
            if (SituacaoUsuarioID != ESituacao.ATIVO)
            {
                AdicionarQuebraDeRegra($"O usuário {Nome} não está ativo!");
                return;
            }

            if (!PessoaFisica.PessoasAreasValidas.Any())
                AdicionarQuebraDeRegra($"O usuário {Nome} não está associado a nenhuma área!");
        }

        public bool DeveTrocarSenha()
        {
            return SituacaoSenhaID == ESituacao.PENDENTE || DataValidadeSenha.HasValue && DataValidadeSenha < Today;
        }

        public bool PossuiPerfilAtivo(EGrupoAcesso grupoAcesso, EPerfil perfil)
        {
            return UsuarioGrupoAcessoPerfilsAtivos.Any(x => x.GrupoAcessoPerfil.GrupoAcessoID == (int)grupoAcesso && x.GrupoAcessoPerfil.PerfilID == (int)perfil);
        }

        public bool PossuiPerfilAtivo(int grupoAcessoID, int perfilID)
        {
            return UsuarioGrupoAcessoPerfilsAtivos.Any(x => x.GrupoAcessoPerfil.GrupoAcessoID == grupoAcessoID && x.GrupoAcessoPerfil.PerfilID == perfilID);
        }

        public void VerificaSeEstaVinculadoEmAlgumaAreaDoCREA()
        {
            if (!PessoaFisica.EhFuncionarioDoCrea)
                AdicionarQuebraDeRegra($"O usuário {Nome} não não está vinculado a nenhuma área do CREA-MS!");
        }

        public void AtivarUsuarioGrupoAcesso(EGrupoAcesso grupoAcesso, EPerfil perfil, int usuarioID)
        {
            var usuarioGrupoAcesso = UsuarioGrupoAcessoPerfils.FirstOrDefault(x =>
                x.GrupoAcessoPerfil?.GrupoAcessoID == (int)grupoAcesso &&
                x.GrupoAcessoPerfil.PerfilID == (int)perfil);

            usuarioGrupoAcesso?.Ativar(usuarioID);
        }

        public void CancelarUsuarioGrupoAcesso(EGrupoAcesso grupoAcesso, EPerfil perfil, int usuarioID)
        {
            UsuarioGrupoAcessoPerfils.FirstOrDefault(x => x.GrupoAcessoPerfil?.GrupoAcessoID == (int)grupoAcesso && x.GrupoAcessoPerfil.PerfilID == (int)perfil)?.Cancelar(usuarioID);
        }

        public bool PossuiGrupoAcessoPerfilAtivo(int grupoAcessoPerfilID)
        {
            return UsuarioGrupoAcessoPerfilsAtivos.Any(x => x.GrupoAcessoPerfilID == grupoAcessoPerfilID);
        }

        public void AtivarUsuarioGrupoAcessoPerfil(int grupoAcessoPerfilID, int usuarioID)
        {
            var grupoAcessoPerfil = UsuarioGrupoAcessoPerfils.FirstOrDefault(x => x.GrupoAcessoPerfilID == grupoAcessoPerfilID);
            if (grupoAcessoPerfil == null)
            {
                AdicionarQuebraDeRegra("Grupo acesso perfil não encontrado!");
                return;
            }
            grupoAcessoPerfil.Ativar(usuarioID);
        }

        public void AdicionarUsuarioGrupoAcessoPerfil(int grupoAcessoPerfilID, int usuarioID)
        {
            if (UsuarioGrupoAcessoPerfils.Any(ugp => ugp.GrupoAcessoPerfilID == grupoAcessoPerfilID))
            {
                AtivarUsuarioGrupoAcessoPerfil(grupoAcessoPerfilID, usuarioID);
                return;
            }

            var grupoAcessoPerfil = new UsuarioGrupoAcessoPerfil(grupoAcessoPerfilID, usuarioID);
            if (grupoAcessoPerfil.EstadoValido())
                UsuarioGrupoAcessoPerfils.Add(grupoAcessoPerfil);
            else
                AdicionarQuebrasDeRegra(grupoAcessoPerfil.ObterMensagens());
        }

        public void AtualizarEmailParaOInformadoNaPessoa(int usuarioID)
        {
            if (!PessoaFisica.PossuiEmailValidoPreenchido()) return;

            Email = PessoaFisica.Email;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        public void Novo(PessoaFisica pessoaFisica, EOrigemCadastro origemCadastro, int usuarioID)
        {
            if (UsuarioID != 0) return;

            Email = pessoaFisica.Email;
            PessoaID = pessoaFisica.PessoaID;
            UsuarioCadastroID = usuarioID;
            OrigemCadastroValorID = origemCadastro;
            DataCadastro = Now;
            SituacaoUsuarioID = ESituacao.ATIVO;
            SituacaoSenhaID = ESituacao.PENDENTE;
        }

        public string NovaSenhaAleatoria()
        {
            NovaSenhaGerada = Util.Senha.Aleatorizar();

            Senha = Util.Md5.Codifique(NovaSenhaGerada);

            return NovaSenhaGerada;
        }

        public void ConfigurarValidadeSenha(ConfiguracaoSistema configuracaoSistema)
        {
            if (configuracaoSistema == null)
            {
                AdicionarQuebraDeRegra("Configuração do Sistema foi informada!");
                return;
            }

            DataValidadeSenha = Today.AddDays(configuracaoSistema.QuantidadeDiasValidadeSenha);
        }

        public override string ToString()
        {
            return Nome;
        }

        public void AdicionarHistoricoLogin(UsuarioHistoricoLogin historicoLogin)
        {
            historicoLogin.DataLogin = Now;
            historicoLogin.EstadoValido();
            if (historicoLogin.EhValido)
            {
                HistoricosLogins.Add(historicoLogin);
                return;
            }

            EhValido = false;
            AdicionarMensagens(historicoLogin.ObterMensagens());
        }

        public void AdicionarConfiguracaoNotificacao(List<UsuarioConfiguracaoNotificacao> configuracoes)
        {
            foreach (var configuracaoNotificacao in ConfiguracoesNotificacaoAtivas)
            {
                configuracaoNotificacao.Cancelar();
                if (configuracaoNotificacao.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(configuracaoNotificacao.ObterMensagens());
                return;
            }

            foreach (var configuracaoNotificacao in configuracoes)
            {
                configuracaoNotificacao.ConfigurarCamposInsercao();
                configuracaoNotificacao.EstadoValido();
                if (configuracaoNotificacao.EhValido)
                {
                    ConfiguracoesNotificacao.Add(configuracaoNotificacao);
                    continue;
                }

                EhValido = false;
                AdicionarMensagens(configuracaoNotificacao.ObterMensagens());
                return;
            }
        }

        internal void InformarSumarioAnexo(SumarioAnexo sumarioAnexo, int usuarioID)
        {
            SumarioAnexo = sumarioAnexo;
            SumarioAnexoID = sumarioAnexo.SumarioAnexoID;
            Img = sumarioAnexo.NomeArquivo;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal bool PodeReceberNotificacaoSistema(ETipoConfiguracaoNotificacao tipoConfiguracaoNotificacao)
        {
            return ConfiguracoesNotificacaoAtivas.All(c => c.TipoValorID != tipoConfiguracaoNotificacao) ||
                   ConfiguracoesNotificacaoAtivas.Any(c => c.TipoValorID == tipoConfiguracaoNotificacao && c.ReceberNotificacaoSistema);
        }

        internal bool PodeReceberNotificacaoEmail(ETipoConfiguracaoNotificacao tipoConfiguracaoNotificacao)
        {
            return ConfiguracoesNotificacaoAtivas.All(c => c.TipoValorID != tipoConfiguracaoNotificacao) ||
                   ConfiguracoesNotificacaoAtivas.Any(c => c.TipoValorID == tipoConfiguracaoNotificacao && c.ReceberNotificacaoEmail);
        }

        private void AlterarSenha(string novaSenha, ConfiguracaoSistema configuracaoSistema, int usuarioID, int? usuarioHistoricoRedefinirSenhaID = null)
        {
            ValidarNovaSenha(novaSenha);

            if (!EhValido) return;

            if (DataAtualizacao == null)
                EmailValido = true;

            Senha = Util.Md5.Codifique(novaSenha);
            SituacaoSenhaID = ESituacao.ATIVO;

            AdicionarSenhaNoHistorico(usuarioID, usuarioHistoricoRedefinirSenhaID);
            InformarUsuarioDataAtualizacao(usuarioID);

            ConfigurarValidadeSenha(configuracaoSistema);
        }
        private void ValidarNovaSenha(string novaSenha)
        {
            if (string.IsNullOrEmpty(novaSenha))
            {
                AdicionarQuebraDeRegra("Informe a nova senha!");
                return;
            }

            if (Util.Md5.Compare(novaSenha, Senha))
                AdicionarQuebraDeRegra("A nova senha não pode ser igual a senha atual!");

            if (HistoricoSenhas.Any(x => x.Senha.Equals(Util.Md5.Codifique(novaSenha))))
                AdicionarQuebraDeRegra("Informe uma senha diferente pois a mesma já foi utilizada no passado!");

            if (!Util.Senha.Validar(novaSenha))
                AdicionarQuebraDeRegra("Senha não atende os requisitos mínimos de segurança do CREA-MS!");
        }
        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
    }
}