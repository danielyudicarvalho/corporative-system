namespace Test.Logic.Builders.Autenticacao.Usuario
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF;
    using System;
    using System.Collections.Generic;

    internal class UsuarioBuilder
    {
        private int _usuarioID;
        private int _pessoaID;
        private string _email;
        private string _senha;
        private string _cpf;
        private string _nome;
        private DateTime? _dataValidadeSenha;
        private ESituacao _situacaoSenhaID;
        private ESituacao _situacaoUsuarioID;
        private bool _emailValido;
        private readonly List<PessoaArea> _pessoasAreas = new List<PessoaArea>();
        private readonly List<UsuarioGrupoAcessoPerfil> _gruposAcessoPerfils = new List<UsuarioGrupoAcessoPerfil>();
        private readonly List<UsuarioConfiguracaoNotificacao> _configuracoesNotificacao = new List<UsuarioConfiguracaoNotificacao>();
        private readonly IList<UsuarioHistoricoRedefinirSenha> historicoRedefinirSenhas = new List<UsuarioHistoricoRedefinirSenha>();
        private UsuarioHistoricoRedefinirSenha ultimoHistoricoRedefinirSenha;
        private PessoaFisica pessoaFisica  = new PessoaFisica();

        internal static UsuarioBuilder CriarUmNovoUsuario()
        {
            return new UsuarioBuilder();
        }

        internal UsuarioBuilder ComUsuarioID(int usuarioID)
        {
            _usuarioID = usuarioID;
            return this;
        }

        internal UsuarioBuilder ComPessoaID(int pessoaID)
        {
            _pessoaID = pessoaID;
            pessoaFisica.PessoaID = pessoaID;
            return this;
        }

        internal UsuarioBuilder ComEmail(string email)
        {
            _email = email;
            return this;
        }

        internal UsuarioBuilder ComSenha(string senha)
        {
            _senha = senha;
            return this;
        }

        internal UsuarioBuilder ComSenhaMd5(string senha)
        {
            _senha = Util.Md5.Codifique(senha);
            return this;
        }

        internal UsuarioBuilder ComCpf(string cpf)
        {
            _cpf = cpf;
            pessoaFisica.CpfCnpj = cpf;
            return this;
        }

        internal UsuarioBuilder ComNome(string nome)
        {
            _nome = nome;
            pessoaFisica.Nome = nome;
            return this;
        }

        internal UsuarioBuilder ComDataValidadeSenha(DateTime dataValidadeSenha)
        {
            _dataValidadeSenha = dataValidadeSenha;
            return this;
        }

        internal UsuarioBuilder ComSituacaoSenha(ESituacao situacaoSenha)
        {
            _situacaoSenhaID = situacaoSenha;
            return this;
        }

        internal UsuarioBuilder ComSituacaoUsuario(ESituacao situacaoUsuario)
        {
            _situacaoUsuarioID = situacaoUsuario;
            return this;
        }

        internal UsuarioBuilder ComUltimoUsuarioHistoricoRedefinirSenha(UsuarioHistoricoRedefinirSenha historico)
        {
            ultimoHistoricoRedefinirSenha = historico;
            return this;
        }

        internal UsuarioBuilder AdicionarUsuarioHistoricoRedefinirSenha(UsuarioHistoricoRedefinirSenha historico)
        {
            historicoRedefinirSenhas.Add(historico);
            return this;
        }

        internal UsuarioBuilder ComEmailValido()
        {
            _emailValido = true;
            return this;
        }

        internal UsuarioBuilder ComCargoDeFiscal()
        {
            _pessoasAreas.Add(new PessoaArea { CargoID = (int)ECargo.AGENTE_FISCAL });
            return this;
        }

        internal UsuarioBuilder SendoFuncionarioDoCrea()
        {
            _pessoasAreas.Add(new PessoaArea());
            return this;
        }

        internal UsuarioBuilder ComPessoaFisica(PessoaFisica pessoaFisica)
        {
            this.pessoaFisica = pessoaFisica;
            return this;
        }
        internal UsuarioBuilder ComUsuarioGrupoAcessoPerfilProfissional()
        {
            var perfil = PerfilBuilder
                .CriarUmNovoPerfil()
                .ComPerfilID((int)EPerfil.PROFISSIONAL_DO_SISTEMA)
                .ComNome(EPerfil.PROFISSIONAL_DO_SISTEMA.Descricao())
                .ComPeso(10)
                .ComGrupoPerfil(EGrupoPerfil.EXTERNO)
                .ComSituacao(ESituacaoPerfil.ATIVO)
                .Criar();
            var grupoAcesso = GrupoAcessoBuilder
                .CriarUmNovoGrupoAcesso()
                .ComSituacao(ESituacao.ATIVO)
                .ComGrupoAcessoID((int)EGrupoAcesso.EXTERNO)
                .ComNome(EGrupoAcesso.EXTERNO.Descricao())
                .Criar();
            var grupoAcessoPerfil = GrupoAcessoPerfilBuilder
                .CriarUmNovoGrupoAcessoPerfil()
                .ComPerfil(perfil)
                .ComGrupoAcesso(grupoAcesso)
                .ComSituacao(ESituacao.ATIVO)
                .ComGrupoAcessoPerfilID(80)
                .Criar();
            var usuarioGrupoAcessoPerfil = UsuarioGrupoAcessoPerfilBuilder
                .CriarUmNovoUsuarioGrupoAcessoPerfil()
                .ComGrupoAcessoPerfil(grupoAcessoPerfil)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            _gruposAcessoPerfils.Add(usuarioGrupoAcessoPerfil);
            return this;
        }

        internal UsuarioBuilder ComUsuarioGrupoAcessoPerfilEmpresa()
        {
            var perfil = PerfilBuilder
                .CriarUmNovoPerfil()
                .ComPerfilID((int)EPerfil.EMPRESA_DO_SISTEMA)
                .ComNome(EPerfil.EMPRESA_DO_SISTEMA.Descricao())
                .ComPeso(10)
                .ComGrupoPerfil(EGrupoPerfil.EXTERNO)
                .ComSituacao(ESituacaoPerfil.ATIVO)
                .Criar();
            var grupoAcesso = GrupoAcessoBuilder
                .CriarUmNovoGrupoAcesso()
                .ComSituacao(ESituacao.ATIVO)
                .ComGrupoAcessoID((int)EGrupoAcesso.EXTERNO)
                .ComNome(EGrupoAcesso.EXTERNO.Descricao())
                .Criar();
            var grupoAcessoPerfil = GrupoAcessoPerfilBuilder
                .CriarUmNovoGrupoAcessoPerfil()
                .ComPerfil(perfil)
                .ComGrupoAcesso(grupoAcesso)
                .ComSituacao(ESituacao.ATIVO)
                .ComGrupoAcessoPerfilID(90)
                .Criar();

            grupoAcesso.GrupoAcessoPerfils.Add(grupoAcessoPerfil);

            var usuarioGrupoAcessoPerfil = UsuarioGrupoAcessoPerfilBuilder
                .CriarUmNovoUsuarioGrupoAcessoPerfil()
                .ComGrupoAcessoPerfil(grupoAcessoPerfil)
                .ComSituacao(ESituacao.ATIVO)
                .ComUsuarioID(_usuarioID)
                .Criar();

            grupoAcessoPerfil.UsuarioGrupoAcessoPerfils.Add(usuarioGrupoAcessoPerfil);

            _gruposAcessoPerfils.Add(usuarioGrupoAcessoPerfil);
            return this;
        }

        internal UsuarioBuilder ComUsuarioGrupoAcessoPerfilConselheiro()
        {
            var perfil = PerfilBuilder
                .CriarUmNovoPerfil()
                .ComPerfilID((int)EPerfil.CONSELHEIRO)
                .ComNome(EPerfil.CONSELHEIRO.Descricao())
                .ComPeso(10)
                .ComGrupoPerfil(EGrupoPerfil.DTC)
                .ComSituacao(ESituacaoPerfil.ATIVO)
                .Criar();
            var grupoAcesso = GrupoAcessoBuilder
                .CriarUmNovoGrupoAcesso()
                .ComSituacao(ESituacao.ATIVO)
                .ComGrupoAcessoID((int)EGrupoAcesso.CREA)
                .ComNome(EGrupoAcesso.CREA.Descricao())
                .Criar();
            var grupoAcessoPerfil = GrupoAcessoPerfilBuilder
                .CriarUmNovoGrupoAcessoPerfil()
                .ComPerfil(perfil)
                .ComGrupoAcesso(grupoAcesso)
                .ComSituacao(ESituacao.ATIVO)
                .ComGrupoAcessoPerfilID(100)
                .Criar();

            grupoAcesso.GrupoAcessoPerfils.Add(grupoAcessoPerfil);

            var usuarioGrupoAcessoPerfil = UsuarioGrupoAcessoPerfilBuilder
                .CriarUmNovoUsuarioGrupoAcessoPerfil()
                .ComGrupoAcessoPerfil(grupoAcessoPerfil)
                .ComSituacao(ESituacao.ATIVO)
                .ComUsuarioID(_usuarioID)
                .Criar();

            grupoAcessoPerfil.UsuarioGrupoAcessoPerfils.Add(usuarioGrupoAcessoPerfil);

            _gruposAcessoPerfils.Add(usuarioGrupoAcessoPerfil);
            return this;
        }

        internal UsuarioBuilder AdicionarPessoaArea(PessoaArea pessoaArea)
        {
            _pessoasAreas.Add(pessoaArea);
            return this;
        }

        internal UsuarioBuilder AdicionarGrupoAcessoPerfil(UsuarioGrupoAcessoPerfil usuarioGrupoAcessoPerfil)
        {
            _gruposAcessoPerfils.Add(usuarioGrupoAcessoPerfil);
            return this;
        }

        internal UsuarioBuilder AdicionarConfiguracaoNotificacao(UsuarioConfiguracaoNotificacao configuracaoNotificacao)
        {
            _configuracoesNotificacao.Add(configuracaoNotificacao);
            return this;
        }

        internal Usuario Criar()
        {
            pessoaFisica.PessoasAreas =_pessoasAreas;            

            return new Usuario
            {
                UsuarioID = _usuarioID,
                PessoaID = _pessoaID,
                Email = _email,
                Senha = _senha,
                //PessoaFisica = new PessoaFisica
                //{
                //    PessoaID = _pessoaID,
                //    CpfCnpj = _cpf,
                //    Nome = _nome,
                //    PessoasAreas = _pessoasAreas
                //},

                PessoaFisica = pessoaFisica ,
                DataValidadeSenha = _dataValidadeSenha,
                SituacaoSenhaID = _situacaoSenhaID,
                SituacaoUsuarioID = _situacaoUsuarioID,
                EmailValido = _emailValido,
                UltimaSolicitacaoRedefinicaoDeSenha = ultimoHistoricoRedefinirSenha,
                UsuarioGrupoAcessoPerfils = _gruposAcessoPerfils,
                ConfiguracoesNotificacao = _configuracoesNotificacao,
                HistoricoRedefinicoesDeSenha = historicoRedefinirSenhas
            };
        }
    }
}