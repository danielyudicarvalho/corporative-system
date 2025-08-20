namespace Test.Logic.Modules.Service.Receituario.Credenciamento
{
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Receituario.Credenciamento;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Entities.Receituario.Credenciamento;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class VincularProfissionalAgroCredenciamentoTest : BaseReceitaAgroCredenciamentoTest
    {
        [Test]
        public void Dado_Um_Credenciado_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Vincular_Profissional()
        {
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            ProfissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistema);

            var receitaAgroCredenciamento = Service.VincularProfissional(ReceitaAgroCredenciamentoProfissional(), UsuarioLogado);

            Assert.False(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Credenciado_Em_Que_A_Situação_Não_Seja_Ativo_Não_Deve_Permitir_Vincular_Profissional()
        {
            var receitaAgroCredenciamento = ReceitaAgroCredenciamento();
            receitaAgroCredenciamento.SituacaoValorID = ESituacaoReceitaAgroCredenciamento.CANCELADO;
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(receitaAgroCredenciamento);
            ProfissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistema);

            receitaAgroCredenciamento = Service.VincularProfissional(ReceitaAgroCredenciamentoProfissional(), UsuarioLogado);

            Assert.False(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Usuário_Que_Não_Seja_Funcionário_Do_Crea_E_O_Credenciado_Não_Seja_O_Usuário_Logado_Não_Deve_Permitir_Vincular_Profissional()
        {
            var usuarioLogado = new UsuarioLogado { CPF = "33256190537", Email = "teste@teste.com.br", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.EXTERNO, PerfilID = (int)EPerfil.EMPRESA_DO_SISTEMA, UsuarioID = 100, PessoaID = 100 };
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ReceitaAgroCredenciamento);
            ProfissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistema);

            var receitaAgroCredenciamento = Service.VincularProfissional(ReceitaAgroCredenciamentoProfissional(), usuarioLogado);

            Assert.False(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Profissional_Que_Não_Exista_Não_Deve_Permitir_Vincular_Profissional()
        {
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ReceitaAgroCredenciamento);
            ProfissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var receitaAgroCredenciamento = Service.VincularProfissional(ReceitaAgroCredenciamentoProfissional(), UsuarioLogado);

            Assert.False(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Profissional_Que_Não_Esteja_Ativo_Não_Deve_Permitir_Vincular_Profissional()
        {
            var profissionalSistema = ProfissionalSistema();
            profissionalSistema.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ReceitaAgroCredenciamento);
            ProfissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            var receitaAgroCredenciamento = Service.VincularProfissional(ReceitaAgroCredenciamentoProfissional(), UsuarioLogado);

            Assert.False(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Profissional_Que_Não_Possua_Titulos_Que_Emitam_RA_E_Não_Possua_Mandado_De_Segurança_Permite_Emissão_RA_Não_Deve_Permitir_Vincular_Profissional()
        {
            var profissionalSistema = ProfissionalSistema();
            profissionalSistema.Titulos.Clear();
            profissionalSistema.Restricoes.Clear();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ReceitaAgroCredenciamento);
            ProfissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            var receitaAgroCredenciamento = Service.VincularProfissional(ReceitaAgroCredenciamentoProfissional(), UsuarioLogado);

            Assert.False(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Profissional_Que_Não_Possua_Titulos_Válidos_Que_Emitam_RA_E_Não_Possua_Mandado_De_Segurança_Permite_Emissão_RA_Válidos_Não_Deve_Permitir_Vincular_Profissional()
        {
            var profissionalSistema = ProfissionalSistema();
            profissionalSistema.Titulos.ToList().ForEach(t => t.SituacaoValorID = ESituacaoProfissionalTitulo.INATIVO);
            profissionalSistema.Restricoes.ToList().ForEach(t => t.SituacaoValorID = ESituacaoRestricao.FINALIZADO);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ReceitaAgroCredenciamento);
            ProfissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            var receitaAgroCredenciamento = Service.VincularProfissional(ReceitaAgroCredenciamentoProfissional(), UsuarioLogado);

            Assert.False(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Profissional_Que_Não_Possua_Usuário_Não_Deve_Permitir_Vincular_Profissional()
        {
            var profissionalSistema = ProfissionalSistema();
            profissionalSistema.Usuarios.Clear();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ReceitaAgroCredenciamento);
            ProfissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            var receitaAgroCredenciamento = Service.VincularProfissional(ReceitaAgroCredenciamentoProfissional(), UsuarioLogado);

            Assert.False(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Profissional_Que_Não_Possua_Usuário_Do_Tipo_Profissional_Não_Deve_Permitir_Vincular_Profissional()
        {
            var profissionalSistema = ProfissionalSistema();
            profissionalSistema.Usuarios.ToList().ForEach(u => u.UsuarioGrupoAcessoPerfils.ToList().ForEach(ugap => ugap.GrupoAcessoPerfil.PerfilID = (int)EPerfil.LEIGO));
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ReceitaAgroCredenciamento);
            ProfissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);

            var receitaAgroCredenciamento = Service.VincularProfissional(ReceitaAgroCredenciamentoProfissional(), UsuarioLogado);

            Assert.False(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Profissional_Que_Já_Esteja_Vinculado_Com_A_Situação_Ativo_Ou_Aguardando_Aprovação_Não_Deve_Permitir_Vincular_Profissional()
        {
            var receitaAgroCredenciamento = ReceitaAgroCredenciamento();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(ReceitaAgroCredenciamentoProfissional().ProfissionalSistemaID)
                .ComNome("Profissional Sistema")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .Criar();
            var receitaAgroCredenciamentoProfissional = ReceitaAgroCredenciamentoProfissionalBuilder
                .CriarUmaNovaReceitaAgroCredenciamentoProfissional()
                .ComReceitaAgroCredenciamentoID(10)
                .ComProfissionalSistema(profissional)
                .ComSituacao(ESituacaoReceitaAgroCredenciamentoProfissional.ATIVO)
                .Criar();
            receitaAgroCredenciamento.Profissionais.Add(receitaAgroCredenciamentoProfissional);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(receitaAgroCredenciamento);
            ProfissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistema);

            receitaAgroCredenciamento = Service.VincularProfissional(ReceitaAgroCredenciamentoProfissional(), UsuarioLogado);

            Assert.False(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Vinculação_De_Profissional_Realizada_O_Campo_SituaçãoValorID_Do_Profissional_Vinculado_Deve_Ser_Aguardando_Aprovação()
        {
            var receitaAgroCredenciamentoProfissional = ReceitaAgroCredenciamentoProfissional();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ReceitaAgroCredenciamento);
            ProfissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistema);

            var receitaAgroCredenciamento = Service.VincularProfissional(receitaAgroCredenciamentoProfissional, UsuarioLogado);
            var profissionalVinculado = receitaAgroCredenciamento.Profissionais.Last();

            Assert.True(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReceitaAgroCredenciamentoProfissional.AGUARDANDO_APROVAÇÃO, profissionalVinculado.SituacaoValorID);
        }

        [Test]
        public void Dado_Uma_Vinculação_De_Profissional_Realizada_O_Campo_DataCadastro_Do_Profissional_Desvinculado_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var receitaAgroCredenciamentoProfissional = ReceitaAgroCredenciamentoProfissional();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ReceitaAgroCredenciamento);
            ProfissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistema);

            var receitaAgroCredenciamento = Service.VincularProfissional(receitaAgroCredenciamentoProfissional, UsuarioLogado);
            var profissionalVinculado = receitaAgroCredenciamento.Profissionais.Last();

            Assert.True(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, profissionalVinculado.DataCadastro.Date);
        }

        [Test]
        public void Dado_Uma_Vinculação_De_Profissional_Realizada_O_Campo_UsuarioCadastroID_Do_Profissional_Desvinculado_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var receitaAgroCredenciamentoProfissional = ReceitaAgroCredenciamentoProfissional();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ReceitaAgroCredenciamento);
            ProfissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistema);

            var receitaAgroCredenciamento = Service.VincularProfissional(receitaAgroCredenciamentoProfissional, UsuarioLogado);
            var profissionalVinculado = receitaAgroCredenciamento.Profissionais.Last();

            Assert.True(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
            Assert.AreEqual(UsuarioLogado.UsuarioID, profissionalVinculado.UsuarioCadastroID);
        }

        private ReceitaAgroCredenciamentoProfissional ReceitaAgroCredenciamentoProfissional()
        {
            return ReceitaAgroCredenciamentoProfissionalBuilder
                .CriarUmaNovaReceitaAgroCredenciamentoProfissional()
                .ComReceitaAgroCredenciamentoID(ReceitaAgroCredenciamento().ReceitaAgroCredenciamentoID)
                .ComProfissionalSistemaID(ProfissionalSistema().PessoaID)
                .Criar();
        }
        private ProfissionalSistema ProfissionalSistema()
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioGrupoAcessoPerfilProfissional()
                .ComEmail("email@gmail.com")
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComSituacaoSenha(ESituacao.ATIVO)
                .ComPessoaID(10)
                .ComUsuarioID(100)
                .Criar();
            return ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(10)
                .ComNome("Profissional Sistema")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTituloQueEmiteRA()
                .ComRestricaoValida(ETipoRestricao.Decisão_Judicial________Permite_emissão_RA)
                .AdicionarUsuario(usuario)
                .Criar();
        }
        private ReceitaAgroCredenciamento ReceitaAgroCredenciamento()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComNome("Pessoa")
                .ComCpfCnpj("42125645211")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var usuarioWbs = UsuarioWbsBuilder
                .CriarUmNovoUsuarioWbs()
                .ComPessoa(pessoa)
                .ComUsuarioWbsID(20)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var receitaAgroCredenciamento = ReceitaAgroCredenciamentoBuilder
                .CriarUmaNovaReceitaAgroCredenciamento()
                .ComSituacao(ESituacaoReceitaAgroCredenciamento.ATIVO)
                .ComUsuarioWbs(usuarioWbs)
                .ComReceitaAgroCredenciamentoID(10)
                .Criar();
            return receitaAgroCredenciamento;
        }
    }
}