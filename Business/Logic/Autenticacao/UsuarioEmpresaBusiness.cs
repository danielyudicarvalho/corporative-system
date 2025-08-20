namespace Business.Logic.Autenticacao
{
    using Cadastro;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.ConstantTypes;
    using System;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.ConstantTypes.Administracao;

    public class UsuarioEmpresaBusiness : UsuarioBusiness
    {
        public Usuario UsuarioNovoParaEnviarSenhaPorEmail;
        public void InsereUsuarioEGrupo(int pessoaIDEmpresa, string usuarioCpf, string usuarioNome, string usuarioEmail)
        {
            UsuarioNovoParaEnviarSenhaPorEmail = null; // só preenche se for usuário novo

            if (pessoaIDEmpresa == 0)
            {
                AdicionarQuebraDeRegra("Informe a Pessoa Jurídica!");
                return;
            }
            usuarioCpf = usuarioCpf.RemoveMascara();
            var pessoaJuridicaBusiness = new PessoaJuridicaBusiness();
            var pessoaJuridica = pessoaJuridicaBusiness.Obter(pessoaIDEmpresa);

            if (!ValidarParametrosInsereUsuarioEGrupo(pessoaJuridica, usuarioCpf)) return;

            Entidade = ObterPorCpf(usuarioCpf);

            // prepara o usuário caso não exista
            if (Entidade == null)
            {
                Entidade = new Usuario();
                var pf = pessoaFisicaBusiness.Obter(usuarioCpf);

                if (!ValidarUsuarioEmail(usuarioEmail)) return;

                if (pf != null)                
                    Entidade.PessoaID = pf.PessoaID;                
                else
                {
                    if (string.IsNullOrEmpty(usuarioNome))
                    {
                        AdicionarQuebraDeRegra("Informe o Nome do Usuário!");
                        return;
                    }

                    Entidade.PessoaFisica = new PessoaFisica(usuarioCpf.RemoveMascara(), usuarioNome, usuarioEmail, UsuarioSistemaID);
                }

                Entidade.Email = usuarioEmail;
            }

            // cria grupo da empresa // cada empresa terá o seu grupo            

            var perfilBusiness = new PerfilBusiness();            
            var grupoAcessoPerfil = new GrupoAcessoPerfil(EPerfil.EMPRESA_DO_SISTEMA.ToInt16(), new GrupoAcesso(pessoaJuridica.PessoaID, pessoaJuridica.Nome, UsuarioSistemaID));            
            var usuarioGrupoAcessoPerfil = new UsuarioGrupoAcessoPerfil(grupoAcessoPerfil,UsuarioSistemaID);            

            Entidade.UsuarioGrupoAcessoPerfils.Add(usuarioGrupoAcessoPerfil);

            if (Entidade.UsuarioID == 0)            
                InserirUsuario();            
            else
                AtualizarUsuario();
        }

        private void AtualizarUsuario() 
        {
            if (repository.Atualizar(Entidade))            
                AdicionarMensagem("Usuário atualizado com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarQuebraDeRegra("Não foi possível atualizar o usuário!");
        }

        private void InserirUsuario() 
        {
            ConfigurarValidadeSenha(Entidade);

            if (!EhValido) return;

            // adiciona o perfil leigo para poder solicitar registro pf
            var grupoLeigo = new GrupoAcessoPerfilBusiness().ObterGrupoAcessoPerfilLeigo();
            if (grupoLeigo != null)
                Entidade.AdicionarUsuarioGrupoAcessoPerfil(grupoLeigo.GrupoAcessoPerfilID, UsuarioSistemaID);

            Entidade.DataCadastro = DateTime.Now;
            Entidade.SituacaoSenhaID = ESituacao.PENDENTE;
            Entidade.SituacaoUsuarioID = ESituacao.ATIVO;
            Entidade.UsuarioCadastroID = UsuarioSistemaID;
            var senha = Entidade.NovaSenhaAleatoria();
            Entidade.AdicionarSenhaNoHistorico(UsuarioSistemaID);

            if (repository.Inserir(Entidade))
            {
                UsuarioNovoParaEnviarSenhaPorEmail = Entidade;
                UsuarioNovoParaEnviarSenhaPorEmail.Senha = senha; // coloca a senha nao codificada para poder ser enviada por email 
                AdicionarMensagem("Usuário cadastrado com sucesso!", ETipoMensagem.SUCESSO);
                EhValido = true;
            }
            else
            {
                AdicionarMensagem("Não foi possível cadastrar o usuário!", ETipoMensagem.ERRO);
                EhValido = false;
            }

        }

        private bool ValidarParametrosInsereUsuarioEGrupo(PessoaJuridica pessoaJuridica, string usuarioCpf)
        {
            if (pessoaJuridica == null)
            {
                AdicionarQuebraDeRegra("Pessoa Jurídica não encontrada!");
                return false;
            }            
            if (string.IsNullOrEmpty(usuarioCpf))
            {
                AdicionarQuebraDeRegra("Informe o CPF do Usuário!");
                return false;
            }

            if (!Funcoes.ValidarCPF(usuarioCpf))
            {
                AdicionarQuebraDeRegra("CPF inválido!");
                return false;
            }

            return EhValido;
        }

        private bool ValidarUsuarioEmail(string usuarioEmail)
        {
            if (string.IsNullOrEmpty(usuarioEmail))
            {
                AdicionarQuebraDeRegra("Informe o Email!");
                return false;
            }

            if (!Funcoes.ValidaEmail(usuarioEmail))
            {
                AdicionarQuebraDeRegra("Email inválido!");
                return false;
            }

            if (repository.Existe(x => x.Email == usuarioEmail))            
                AdicionarQuebraDeRegra($"Já existe usuário cadadastrado para esse e-mail: {usuarioEmail}!");
            
            return EhValido;
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}