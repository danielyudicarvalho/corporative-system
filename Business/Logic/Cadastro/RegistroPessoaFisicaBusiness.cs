namespace Business.Logic.Cadastro
{
    using Autenticacao;
    using Commons.Util;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;
    public class RegistroPessoaFisicaBusiness : PessoaFisicaBusiness
    {
        public Usuario NovoUsuario { get; set; }

        public void ValidarRegistro(string cpf)
        {
            if (cpf.RemoveMascara().Equals("99999999999") || !cpf.RemoveMascara().ValidarCPF())
            {
                AdicionarMensagem("CPF inválido", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            var pessoa = Obter(cpf);
            if (pessoa == null) return;

            //Todo: validar profissional do sistema
            EhValido = false;
            AdicionarMensagem("Profissional já possui cadastro no sistema!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);

            if (pessoa.Usuarios.Any())
            {
                AdicionarMensagem("Caso você esqueceu a senha <a href=\"/Autenticacao/RecuperarSenha\">Clique aqui!</a>", ETipoMensagem.INFORMATIVO);
                return;
            }

            AdicionarMensagem("Procure uma unidade do CREA-MS e solicite o acesso ao E-CREA para emissão de ART, CAT e atualização cadastral.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
        }

        public void Inserir()
        {
            ValidarRegistro(Entidade.CpfCnpj);
            Entidade.ConfigurarCamposParaInsercao(UsuarioSistemaID);

            if (!ValidarPessoa() || !ValidarPessoaFisica()) return;

            var usuarioBusiness = new UsuarioBusiness();
            if (usuarioBusiness.ExisteUsuarioComEmailInformado(Entidade.Email))
            {
                AdicionarMensagens(usuarioBusiness.ObterMensagens());
                EhValido = false;
                return;
            }

            using (var transacao = new TransactionScope())
            {
                Entidade.SituacaoValorID = ESituacaoPessoa.PENDENTE;
                // usuário sistema
                Salvar(new UsuarioLogado { UsuarioID = 1 });
                if (!EhValido)
                {
                    transacao.Dispose();
                    return;
                }

                usuarioBusiness.Entidade = new Usuario
                {
                    Email = Entidade.Email,
                    PessoaID = Entidade.PessoaID,
                    PessoaFisica = new PessoaFisica { CpfCnpj = Entidade.CpfCnpj, Nome = Entidade.Nome }
                };

                var grupoAcessoPerfilBusiness = new GrupoAcessoPerfilBusiness();
                var grupoAcessoPerfil = grupoAcessoPerfilBusiness.ObterGrupoAcessoPerfilLeigo();
                if (grupoAcessoPerfil == null)
                {
                    LimparMensagem();
                    AdicionarMensagem("Grupo acesso perfil não encontrado para o usuário.", ETipoMensagem.ERRO);
                    EhValido = false;
                    transacao.Dispose();
                    return;
                }

                var grupoAcesso = new UsuarioGrupoAcessoPerfil
                {
                    DataCadastro = Now,
                    SituacaoID = ESituacao.ATIVO,
                    UsuarioCadastroID = BaseEntity.UsuarioSistemaID,
                    GrupoAcessoPerfilID = grupoAcessoPerfil.GrupoAcessoPerfilID
                };

                usuarioBusiness.Entidade.UsuarioGrupoAcessoPerfils.Add(grupoAcesso);
                usuarioBusiness.Inserir(new UsuarioLogado { UsuarioID = BaseEntity.UsuarioSistemaID });
                EhValido = usuarioBusiness.EhValido;
                if (EhValido)
                {
                    transacao.Complete();
                    NovoUsuario = usuarioBusiness.Entidade;
                }
                else
                {
                    transacao.Dispose();
                    LimparMensagem();
                }

                AdicionarMensagens(usuarioBusiness.ObterMensagens());
            }
        }

        public void AtualizarMeusDados()
        {
            var pessoaBD = PessoaFisicaRepository.Obter(x => x.PessoaID == Entidade.PessoaID);
            if (pessoaBD == null)
            {
                AdicionarQuebraDeRegra("Pessoa não encontrada!");
                return;
            }

            if (pessoaBD is Domain.Logic.Entities.Cadastro.PF.Profissional.ProfissionalSistema)
            {
                AdicionarQuebraDeRegra("Não é permitido atualizar o cadastro por esta funcionalidade!");
                return;
            }
            pessoaBD.Editar((PessoaFisica)Entidade, UsuarioLogado.UsuarioID);
            
            if (!EhValido) return;

            pessoaBD.ValidarCadastroPessoaFisica();
            if (!pessoaBD.EhValido)
            {
                AdicionarMensagens(pessoaBD.ObterMensagens());
                EhValido = false;
                return;
            }

            pessoaBD.ConfigurarCamposAtualizacao(UsuarioLogado.UsuarioID);
            pessoaBD.UsuarioLogado = UsuarioLogado;
            pessoaBD.SituacaoValorID = ESituacaoPessoa.PENDENTE;
            EhValido = PessoaFisicaRepository.Atualizar(pessoaBD);

            if (EhValido)
                AdicionarMensagem("Seus dados foram atualizados com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível atualizar seus dados!", ETipoMensagem.ERRO);
                EhValido = false;

            }
        }

        public bool ValidarPessoa()
        {
            var pessoa = (PessoaFisica)Entidade;
            pessoa.ValidarCadastroPessoaFisica();
            if (!pessoa.EhValido)
            {
                AdicionarMensagens(pessoa.ObterMensagens());
                EhValido = false;
                return false;
            }

            return EhValido;
        }
    }
}