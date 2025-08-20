namespace Test.Logic.Modules.Service.Receituario.Credenciamento
{
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Receituario.Credenciamento;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Receituario.Credenciamento;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class CancelarReceitaAgroCredenciamentoTest : BaseReceitaAgroCredenciamentoTest
    {
        [Test]
        public void Dado_Um_Credenciado_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Cancelar()
        {
            Repository.Setup(_ => _.ObterPorID(It.IsAny<object>()));

            var receitaAgroCredenciamento = Service.Cancelar(1, UsuarioLogado);

            Assert.False(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Credenciado_Em_Que_A_Situação_Não_Seja_Ativo_Não_Deve_Permitir_Cancelar()
        {
            var receitaAgroCredenciamento = ReceitaAgroCredenciamentoValida();
            receitaAgroCredenciamento.SituacaoValorID = ESituacaoReceitaAgroCredenciamento.CANCELADO;
            Repository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(receitaAgroCredenciamento);

            receitaAgroCredenciamento = Service.Cancelar(1, UsuarioLogado);

            Assert.False(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Um_Credenciado_Em_Que_O_Usuário_Logado_Não_Seja_Do_Crea_Não_Deve_Permitir_Cancelar()
        {
            var receitaAgroCredenciamento = ReceitaAgroCredenciamentoValida();
            var usuarioLogado = new UsuarioLogado { CPF = "33256190537", Email = "teste@teste.com.br", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.EXTERNO, PerfilID = (int)EPerfil.EMPRESA_DO_SISTEMA, UsuarioID = 10, PessoaID = 10 };
            Repository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(receitaAgroCredenciamento);

            receitaAgroCredenciamento = Service.Cancelar(1, usuarioLogado);

            Assert.False(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Cancelamento_Realizado_O_Campo_SituaçãoValorID_Deve_Ser_Cancelado()
        {
            var receitaAgroCredenciamento = ReceitaAgroCredenciamentoValida();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(receitaAgroCredenciamento);

            receitaAgroCredenciamento = Service.Cancelar(1, UsuarioLogado);

            Assert.True(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReceitaAgroCredenciamento.CANCELADO, receitaAgroCredenciamento.SituacaoValorID);
        }

        [Test]
        public void Dado_Um_Cancelamento_Realizado_O_Campo_DataAtualizacao_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var receitaAgroCredenciamento = ReceitaAgroCredenciamentoValida();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(receitaAgroCredenciamento);

            receitaAgroCredenciamento = Service.Cancelar(1, UsuarioLogado);

            Assert.True(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
            Assert.True(receitaAgroCredenciamento.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, receitaAgroCredenciamento.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Um_Cancelamento_Realizado_O_Campo_UsuarioAtualizacaoID_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var receitaAgroCredenciamento = ReceitaAgroCredenciamentoValida();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(receitaAgroCredenciamento);

            receitaAgroCredenciamento = Service.Cancelar(1, UsuarioLogado);

            Assert.True(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
            Assert.True(receitaAgroCredenciamento.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(UsuarioLogado.UsuarioID, receitaAgroCredenciamento.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Um_Cancelamento_Realizado_Em_Que_O_Credenciado_Possua_Profissionais_Ativos_Ou_Aguardando_Aprovação_Os_Mesmos_Devem_Ficar_Cancelados()
        {
            var receitaAgroCredenciamento = ReceitaAgroCredenciamentoValida();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(50)
                .ComNome("Profissional Sistema")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .Criar();
            var receitaAgroCredenciamentoProfissional = ReceitaAgroCredenciamentoProfissionalBuilder
                .CriarUmaNovaReceitaAgroCredenciamentoProfissional()
                .ComReceitaAgroCredenciamentoID(10)
                .ComReceitaAgroCredenciamentoProfissionalID(10)
                .ComProfissionalSistema(profissional)
                .ComSituacao(ESituacaoReceitaAgroCredenciamentoProfissional.ATIVO)
                .Criar();
            var profissionalAguardandoAprovacao = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(55)
                .ComNome("Profissional Sistema")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .Criar();
            var receitaAgroCredenciamentoProfissionalAguardandoAprovacao = ReceitaAgroCredenciamentoProfissionalBuilder
                .CriarUmaNovaReceitaAgroCredenciamentoProfissional()
                .ComReceitaAgroCredenciamentoID(10)
                .ComReceitaAgroCredenciamentoProfissionalID(11)
                .ComProfissionalSistema(profissionalAguardandoAprovacao)
                .ComSituacao(ESituacaoReceitaAgroCredenciamentoProfissional.AGUARDANDO_APROVAÇÃO)
                .Criar();
            receitaAgroCredenciamento.Profissionais.Add(receitaAgroCredenciamentoProfissional);
            receitaAgroCredenciamento.Profissionais.Add(receitaAgroCredenciamentoProfissionalAguardandoAprovacao);
            Repository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(receitaAgroCredenciamento);

            receitaAgroCredenciamento = Service.Cancelar(1, UsuarioLogado);

            Assert.True(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
            Assert.True(receitaAgroCredenciamento.Profissionais.Any());
            Assert.False(receitaAgroCredenciamento.ProfissionaisAtivos.Any());
            Assert.False(receitaAgroCredenciamento.ProfissionaisAguardandoAprovacao.Any());
        }

        [Test]
        public void Dado_Um_Cancelamento_Realizado_As_Urls_Devem_Estar_Canceladas()
        {
            var receitaAgroCredenciamento = ReceitaAgroCredenciamentoValida();
            Repository.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(receitaAgroCredenciamento);

            receitaAgroCredenciamento = Service.Cancelar(1, UsuarioLogado);

            Assert.True(receitaAgroCredenciamento.EhValido, receitaAgroCredenciamento.ObterMensagensPorExtenso());
            Assert.False(receitaAgroCredenciamento.UsuarioWbs.PossuiUrlAtiva(ReceitaAgroCredenciamento.UrlWbsTransmitirReceitaAgronomica) && receitaAgroCredenciamento.UsuarioWbs.PossuiUrlAtiva(ReceitaAgroCredenciamento.UrlWbsConsultarReceitaAgronomica));
        }

        private ReceitaAgroCredenciamento ReceitaAgroCredenciamentoValida()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(15)
                .ComNome("Pessoa")
                .ComCpfCnpj("42125645211")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var usuarioWbsUrlTransmitir = UsuarioWbsUrlBuilder
                .CriarUmNovoUsuarioWbsUrl()
                .ComUsuarioWbsUrlID(20)
                .ComSituacao(ESituacao.ATIVO)
                .ComUrl(ReceitaAgroCredenciamento.UrlWbsTransmitirReceitaAgronomica)
                .Criar();
            var usuarioWbsUrlConsulta = UsuarioWbsUrlBuilder
                .CriarUmNovoUsuarioWbsUrl()
                .ComUsuarioWbsUrlID(30)
                .ComSituacao(ESituacao.ATIVO)
                .ComUrl(ReceitaAgroCredenciamento.UrlWbsConsultarReceitaAgronomica)
                .Criar();
            var usuarioWbs = UsuarioWbsBuilder
                .CriarUmNovoUsuarioWbs()
                .ComPessoa(pessoa)
                .ComUsuarioWbsID(20)
                .ComSituacao(ESituacao.ATIVO)
                .AdicionarUrl(usuarioWbsUrlTransmitir)
                .AdicionarUrl(usuarioWbsUrlConsulta)
                .Criar();
            return ReceitaAgroCredenciamentoBuilder
                .CriarUmaNovaReceitaAgroCredenciamento()
                .ComSituacao(ESituacaoReceitaAgroCredenciamento.ATIVO)
                .ComUsuarioWbs(usuarioWbs)
                .ComReceitaAgroCredenciamentoID(10)
                .Criar();
        }
    }
}