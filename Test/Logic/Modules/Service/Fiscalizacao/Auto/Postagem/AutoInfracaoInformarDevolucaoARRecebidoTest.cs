namespace Test.Logic.Modules.Service.Fiscalizacao.Auto
{
    using Builders.Cadastro.Postagem;
    using Builders.Fiscalizacao.Auto;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Cadastro.Postagem;
    using global::Domain.Logic.Entities.Fiscalizacao.Auto;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class AutoInfracaoServiceTest
    {
        [Test]
        public void Dado_Informar_Devolução_De_AR_Recebido_Em_Que_O_Processo_Adm_Postagem_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAdmPostagem = _service.InformarDevolucaoARRecebido(0, NomeBancoArquivo, ReceberTeste(), _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Devolução_De_AR_Recebido_Em_Que_A_Situação_Da_Postagem_Do_Auto_De_Infração_Não_Seja_Recebido_AR_Deve_Retornar_Quebra_De_Regra()
        {
            var autoInfracao = AutoInfracaoInformarDevolucaoARRecebido();
            autoInfracao.SituacaoPostagemValorID = ESituacaoPostagem.ENVIADO_AOS_CORREIOS;
            _controlePostagemService.Setup(_ => _.InformarDevolucaoARRecebido(It.IsAny<ReceberAR>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(autoInfracao.UltimoControlePostagem);
            autoInfracao = _service.InformarDevolucaoARRecebido(autoInfracao.AutoInfracaoID, NomeBancoArquivo, ReceberTeste(), _usuarioLogado);

            Assert.False(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Devolução_De_AR_Recebido_Realizada_A_Situação_De_Postagem_Do_Auto_De_Infração_Deve_Ser_Devolvido_Após_Entrega()
        {
            var autoInfracao = AutoInfracaoInformarDevolucaoARRecebido();
            var receber = ReceberTeste();
            receber.DataDevolucao = Today;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(autoInfracao);
            _controlePostagemService.Setup(_ => _.InformarDevolucaoARRecebido(It.IsAny<ReceberAR>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(autoInfracao.UltimoControlePostagem);

            autoInfracao = _service.InformarDevolucaoARRecebido(autoInfracao.AutoInfracaoID, NomeBancoArquivo, receber, _usuarioLogado);

            Assert.True(autoInfracao.EhValido, autoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoPostagem.DEVOLVIDO_APÓS_ENTREGA, autoInfracao.SituacaoPostagemValorID);
        }

        private AutoInfracao AutoInfracaoInformarDevolucaoARRecebido()
        {
            var controlePostagem = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComDataCadastroAR(Now.AddDays(-1))
                .ComDataRecebimento(Now.AddDays(-1))
                .ComUsuarioCadastroID(5)
                .ComCep("79037100")
                .ComBairro("Bairro")
                .ComNome("Nome")
                .ComNumero("150")
                .ComMunicipioID(150)
                .ComLogradouro("Logradouro")
                .ComNumeroAR("JT158504897BR")
                .ComBairro("Bairro")
                .ComUsuarioCadastroID(15)
                .ComComplemento("Complemento")
                .ComDataPostagem(Today.AddDays(-10))
                .Criar();
            return AutoInfracaoBuilder
                .CriarUmNovoAutoInfracao()
                .ComSituacaoValorID(ESituacaoAutoInfracao.GERADO)
                .ComSituacaoPostagemValorID(ESituacaoPostagem.RECEBIDO_AR)
                .AdicionarControlePostagem(controlePostagem)
                .ComUltimoControlePostagem(controlePostagem)
                .Criar();
        }
        private ReceberAR ReceberTeste()
        {
            return new ReceberAR
            {
                ControlePostagemID = 2,
                Anexo = new Anexo
                {
                    Arquivo = new byte[5],
                    NomeArquivo = "Ar.pdf"
                },
                DataRecebimento = Today
            };
        }
    }
}