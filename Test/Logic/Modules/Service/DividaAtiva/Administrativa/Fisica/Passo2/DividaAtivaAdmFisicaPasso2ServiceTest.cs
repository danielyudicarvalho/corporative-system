namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Fisica.Passo2
{
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaAdmFisicaPasso2ServiceTest : BaseDividaAtivaAdmFisicaTest
    {
        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            _repository.Setup(_ =>_.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>()));

            var dividaAtiva = _service.SalvarDadosPasso2(DividaAtivaAnuidadePasso2(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Em_Que_A_Situação_Não_Seja_PréCadastro_Não_Deve_Permitir_Salvar_Dados_Do_Passo2()
        {
            var dividaAtiva = DividaAtivaAnuidade();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.GERADO;
            _repository.Setup(_ =>_.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso2(DividaAtivaAnuidadePasso2(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo2_Realizado_O_UltimoPasso_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Último_Passo_Da_Lista()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            _repository.Setup(_ =>_.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracaoAlterar);

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.UltimoPasso != null);
            Assert.AreEqual(dividaAtiva.UltimoPasso, dividaAtiva.Passos.LastOrDefault());
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo2_Realizado_O_UltimoPasso_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Passo2()
        {
            var dividaAtivaAutoInfracao = DividaAtivaAutoInfracaoPasso2();
            _repository.Setup(_ =>_.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtivaAutoInfracaoAlterar);

            var dividaAtiva = _service.SalvarDadosPasso2(dividaAtivaAutoInfracao, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.UltimoPasso != null);
            Assert.AreEqual(EPassoDividaAtiva.Passo_2________Informações_sobre_o_Processo, dividaAtiva.UltimoPasso.PassoValorID);
        }

        private ProcessoAdministrativo ProcessoAdministrativo()
        {
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(20)
                .ComSituacao(ESituacao.ATIVO)
                .ComNome("Interessado")
                .ComCpfCnpj("68987725383")
                .Criar();
            return ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(10)
                .ComNumeroProtocolo($"{Today.Year}123456789")
                .AdicionarInteressado(interessado)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
        }
    }
}