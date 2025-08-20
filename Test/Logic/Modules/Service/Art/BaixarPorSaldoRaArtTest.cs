namespace Test.Logic.Modules.Service.Art
{
    using Builders.Art;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Art;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ArtTest
    {
        [Test]
        public void Dado_Baixar_Por_Saldo_RA_Em_Que_A_ART_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repositorio.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var art = _service.BaixarPorSaldoVencidoRA(1, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Baixar_Por_Saldo_RA_Em_Que_A_Situação_Da_ART_Não_Seja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaBaixarPorSaldoRA();
            art.SituacaoValorID = ESituacaoART.CANCELADA;
            _repositorio.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(art);

            art = _service.BaixarPorSaldoVencidoRA(art.ArtID, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Baixar_Por_Saldo_RA_Em_Que_O_Saldo_De_RA_Não_Tenha_Sido_Zerado_E_A_Data_De_Validade_Do_Saldo_Não_Esteja_Vencida_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaBaixarPorSaldoRA();
            art.SaldoRA = 1;
            art.DataValidadeSaldoRA = Today.AddDays(1);
            _repositorio.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(art);

            art = _service.BaixarPorSaldoVencidoRA(art.ArtID, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Baixar_Por_Saldo_RA_Realizado_A_Situação_Da_ART_Deve_Ser_Baixada()
        {
            _repositorio.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ArtValidaParaBaixarPorSaldoRA());

            var art = _service.BaixarPorSaldoVencidoRA(1, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoART.BAIXADA, art.SituacaoValorID);
        }

        [Test]
        public void Dado_Baixar_Por_Saldo_RA_Realizado_Os_Campos_Da_Baixa_Por_Saldo_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            _repositorio.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ArtValidaParaBaixarPorSaldoRA());

            var art = _service.BaixarPorSaldoVencidoRA(1, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.UsuarioBaixaSaldoRAID.HasValue);
            Assert.True(art.DataBaixaSaldoRA.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, art.UsuarioBaixaSaldoRAID);
            Assert.AreEqual(Today, art.DataBaixaSaldoRA.Value.Date);
        }

        [Test]
        public void Dado_Baixar_Por_Saldo_RA_Realizado_Em_Que_A_ART_Possua_Saldo_E_Seja_Baixada_Por_Data_De_Validade_De_Saldo_RA_Vencida_O_Saldo_Na_ART_Deve_Ser_Zerado()
        {
            var art = ArtValidaParaBaixarPorSaldoRA();
            art.SaldoRA = art.QtdMaximaRA;
            _repositorio.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(art);

            art = _service.BaixarPorSaldoVencidoRA(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(0, art.SaldoRA);
        }

        [Test]
        public void Dado_Baixar_Por_Saldo_RA_Realizado_Em_Que_A_ART_Possua_Saldo_E_Seja_Baixada_Por_Data_De_Validade_De_Saldo_RA_Vencida_O_Profissional_Deve_Possuir_Movimento_De_Saldo_De_RA_Valido()
        {
            var art = ArtValidaParaBaixarPorSaldoRA();
            art.SaldoRA = art.QtdMaximaRA;
            var quantidade = art.SaldoRA * -1;
            _repositorio.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(art);

            art = _service.BaixarPorSaldoVencidoRA(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.ArtID, art.Profissional.MovimentosReceitasAgronomicas.Last().ArtID);
            Assert.AreEqual(quantidade, art.Profissional.MovimentosReceitasAgronomicas.Last().Quantidade);
            Assert.AreEqual(0, art.Profissional.MovimentosReceitasAgronomicas.Last().QuantidadeAtual);
            Assert.True(art.Profissional.MovimentosReceitasAgronomicas.Last().ExpiracaoSaldoArt);
        }

        private Art ArtValidaParaBaixarPorSaldoRA()
        {
            const int qtdMaxima = 50;
            var movimentoRA = ProfissionalSistemaMovimentoRABuilder
                .CriarUmNovoMovimentoRA()
                .ComQuantidade(qtdMaxima)
                .ComQuantidadeAtual(qtdMaxima)
                .ComArtID(10)
                .Criar();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarMovimentoRA(movimentoRA)
                .Criar();
            return ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(movimentoRA.ArtID)
                .ComSituacao(ESituacaoART.ATIVA)
                .ComProfissional(profissional)
                .ComSaldoRA(0)
                .ComQtdMaximaRA(qtdMaxima)
                .ComDataValidadeSaldoRA(Today.AddDays(-1))
                .Criar();
        }
    }
}