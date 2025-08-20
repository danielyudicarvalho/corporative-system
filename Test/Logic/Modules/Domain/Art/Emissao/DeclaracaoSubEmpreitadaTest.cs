namespace Test.Logic.Modules.Domain.Art.Emissao
{
    using Builders.Art;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.Entities.Art;
    using NUnit.Framework;

    [TestFixture]
    public partial class EmissaoArtTest
    {
        [Test]
        public void Dado_Informar_Declaração_Existência_Subempreitada_Em_Que_A_Situação_Da_ART_Não_Seja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.SituacaoValorID = ESituacaoART.ATIVA;

            art.InformarDeclaracaoSubEmpreitada(DeclaracaoSubEmpreitadaTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Declaração_Existência_Subempreitada_Em_Que_A_ART_Esteja_Excluída_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.Excluido = true;

            art.InformarDeclaracaoSubEmpreitada(DeclaracaoSubEmpreitadaTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Declaração_Existência_Subempreitada_Em_Que_O_Profissional_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.Profissional.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;

            art.InformarDeclaracaoSubEmpreitada(DeclaracaoSubEmpreitadaTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Declaração_Existência_Subempreitada_Em_Que_O_Profissional_Não_Possua_RNP_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.Profissional.RegistroNacionalProfissional = null;

            art.InformarDeclaracaoSubEmpreitada(DeclaracaoSubEmpreitadaTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Declaração_Existência_Subempreitada_Em_Que_A_ART_Não_Pertença_Ao_Profissional_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.ProfissionalID++;

            art.InformarDeclaracaoSubEmpreitada(DeclaracaoSubEmpreitadaTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Declaração_Existência_Subempreitada_Em_Que_A_ART_Não_Seja_De_Obra_Serviço_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;

            art.InformarDeclaracaoSubEmpreitada(DeclaracaoSubEmpreitadaTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Declaração_Existência_Subempreitada_Em_Que_A_Existência_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            var declaracaoSubEmpreitadaTela = DeclaracaoSubEmpreitadaTela();
            declaracaoSubEmpreitadaTela.PossuiContratosSubEmpreitada = null;

            art.InformarDeclaracaoSubEmpreitada(declaracaoSubEmpreitadaTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Declaração_Existência_Subempreitada_Realizado_As_Informações_Devem_Corresponder_As_Informadas_Pelo_Profissional()
        {
            var art = ArtValidaParaContinuarEmissao();
            var declaracaoSubEmpreitadaTela = DeclaracaoSubEmpreitadaTela();

            art.InformarDeclaracaoSubEmpreitada(declaracaoSubEmpreitadaTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(declaracaoSubEmpreitadaTela.PossuiContratosSubEmpreitada, art.PossuiContratosSubEmpreitada);
        }

        [Test]
        public void Dado_Informar_Declaração_Existência_Subempreitada_Realizado_De_Obra_Serviço_O_Passo_Atual_Deve_Ser_Passo_7_Declaração_de_Existência_ou_não_de_SUBEMPREITADA()
        {
            var art = ArtValidaParaContinuarEmissao();

            art.InformarDeclaracaoSubEmpreitada(DeclaracaoSubEmpreitadaTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.PassoAtual.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.PassoAtualDescricao));
            Assert.AreEqual(EPassoArtObraServico.Passo_7________Declaração_de_Existência_ou_não_de_SUBEMPREITADA, (EPassoArtObraServico)art.PassoAtual);
            Assert.AreEqual(EPassoArtObraServico.Passo_7________Declaração_de_Existência_ou_não_de_SUBEMPREITADA.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Dado_Informar_Declaração_Existência_Subempreitada_Realizado_De_Obra_Serviço_O_Maior_Passo_Deve_Ser_Passo_7_Declaração_de_Existência_ou_não_de_SUBEMPREITADA()
        {
            var art = ArtValidaParaContinuarEmissao();

            art.InformarDeclaracaoSubEmpreitada(DeclaracaoSubEmpreitadaTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(EPassoArtObraServico.Passo_7________Declaração_de_Existência_ou_não_de_SUBEMPREITADA, (EPassoArtObraServico)art.MaiorPasso);
            Assert.AreEqual(EPassoArtObraServico.Passo_7________Declaração_de_Existência_ou_não_de_SUBEMPREITADA.Descricao(), art.MaiorPassoDescricao);
        }

        [Test]
        public void Dado_Informar_Declaração_Existência_Subempreitada_Realizado_De_Obra_Serviço_Em_Que_O_Maior_Passo_Seja_Maior_Que_O_Passo_7_Declaração_de_Existência_ou_não_de_SUBEMPREITADA_O_Maior_Passo_Não_Deve_Ser_Alterado()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.MaiorPasso = (int)EPassoArtObraServico.Passo_8________Confirmação_Emissão;
            art.MaiorPassoDescricao = EPassoArtObraServico.Passo_8________Confirmação_Emissão.Descricao();
            var maiorPasso = art.MaiorPasso;
            var maiorPassoDescricao = art.MaiorPassoDescricao;

            art.InformarDeclaracaoSubEmpreitada(DeclaracaoSubEmpreitadaTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(maiorPasso, art.MaiorPasso);
            Assert.AreEqual(maiorPassoDescricao, art.MaiorPassoDescricao);
        }

        private Art DeclaracaoSubEmpreitadaTela()
        {
            return ArtBuilder
                .CriarUmaNovaArt()
                .ComContratosSubEmpreitada()
                .Criar();
        }
    }
}