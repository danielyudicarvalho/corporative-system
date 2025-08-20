namespace Test.Logic.Modules.Service.Art
{
    using Builders.Art;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Financeiro;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Art;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class ArtTest
    {
        [Test]
        public void Dada_Exclusão_De_ART_Em_Que_A_Mesma_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var art = _service.Excluir(1, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Exclusão_De_ART_Realizada_O_Campo_Excluido_Deve_Ser_Verdadeiro()
        {
            var art = ArtValidaParaExclusao();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = _service.Excluir(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.Excluido);
        }

        [Test]
        public void Dada_Exclusão_De_ART_Realizada_O_Campo_Data_Da_Exclusão_Deve_Estar_Preenchido_E_Deve_Ser_Valido()
        {
            var art = ArtValidaParaExclusao();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = _service.Excluir(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.DataExclusao.HasValue);
            Assert.AreEqual(Today, art.DataExclusao.Value.Date);
        }
        
        [Test]
        public void Ao_Excluir_Uma_ART_Com_Movimento_De_Baixa_Automatica_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaExclusao();
            art.TituloFinanceiro = TituloBuilder
                .CriarUmTitulo()
                .ComValor(88)
                .ComPagamento(88)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = _service.Excluir(art.ArtID, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreNotEqual(ESituacaoTitulo.CANCELADO, art.TituloFinanceiro.SituacaoValorID);
        }

        [Test]
        public void Ao_Excluir_Uma_ART_Com_Saldo_Do_Titulo_Igual_A_Zero_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaExclusao();
            art.TituloFinanceiro = TituloBuilder
                .CriarUmTitulo()
                .ComValor(88)
                .ComSaldo(0)
                .AdicionarMovimento(TituloMovimentoBuilder.CriarUmNovoTituloMovimento().ComSituacao(ESituacaoTituloMovimento.BAIXADO_MANUAL).ComValor(88).Criar())
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = _service.Excluir(art.ArtID, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreNotEqual(ESituacaoTitulo.CANCELADO, art.TituloFinanceiro.SituacaoValorID);
        }

        [Test]
        public void Ao_Excluir_Uma_ART_Com_Baixa_Manual_Cancelada_Retornar_Sucesso()
        {
            var art = ArtValidaParaExclusao();
            art.TituloFinanceiro = TituloBuilder
                .CriarUmTitulo()
                .ComValor(88)
                .ComSaldo(88)
                .AdicionarMovimento(TituloMovimentoBuilder.CriarUmNovoTituloMovimento().ComSituacao(ESituacaoTituloMovimento.BAIXADO_MANUAL).ComValor(88).Criar())
                .AdicionarMovimento(TituloMovimentoBuilder.CriarUmNovoTituloMovimento().ComSituacao(ESituacaoTituloMovimento.BAIXADO_MANUAL).ComValor(-88).Criar())
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = _service.Excluir(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoTitulo.CANCELADO, art.TituloFinanceiro.SituacaoValorID);
        }

        [Test]
        public void Ao_Excluir_Uma_ART_Com_Movimento_De_Retorno_On_Line_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaExclusao();
            art.TituloFinanceiro = TituloBuilder
                .CriarUmTitulo()
                .ComValor(88)
                .ComPagamentoOnLine(88)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = _service.Excluir(art.ArtID, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreNotEqual(ESituacaoTitulo.CANCELADO, art.TituloFinanceiro.SituacaoValorID);
        }


        [Test]
        public void Dada_Exclusão_De_ART_Realizada_Em_Que_A_Mesma_Possua_Título_Financeiro_Gerado_O_Título_Deve_Ser_Cancelado()
        {
            var art = ArtValidaParaExclusao();
            art.TituloFinanceiro = TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = _service.Excluir(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoTitulo.CANCELADO, art.TituloFinanceiro.SituacaoValorID);
        }

        [Test]
        public void Dada_Exclusão_De_ART_Realizada_Em_Que_A_Mesma_Possua_ART_Substituida_A_ART_Substituida_Deve_Ser_Ativada()
        {
            var art = ArtValidaParaExclusao();
            art.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComSituacao(ESituacaoART.SUBSTITUÍDA)
                .ComArtID(159)
                .Criar();
            art.ArtSubstituidaID = art.ArtSubstituida.ArtID;
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = _service.Excluir(art.ArtID, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoART.ATIVA, art.ArtSubstituida.SituacaoValorID);
        }

        private Art ArtValidaParaExclusao()
        {
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .Criar();
            return ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComNumero($"{Today.Year}123456")
                .ComProfissional(profissionalSistema)
                .ComSituacao(ESituacaoART.CONCLUÍDA)
                .Criar();
        }
    }
}