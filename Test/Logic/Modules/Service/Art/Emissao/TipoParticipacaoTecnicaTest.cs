namespace Test.Logic.Modules.Service.Art.Emissao
{
    using Builders.Art;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.Entities.Art;
    using Moq;
    using NUnit.Framework;

    public partial class EmissaoArtTest
    {
        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Em_Que_A_ART_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var art = service.InformarTipoParticipacaoTecnicaObraServico(ArtObraServicoTipoParticipacaoTecnicaTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Realizado_As_Informações_Devem_Corresponder_As_Informadas_Pelo_Profissional()
        {
            var art = ArtValidaParaContinuarEmissao();
            var artTela = ArtObraServicoTipoParticipacaoTecnicaTela();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = service.InformarTipoParticipacaoTecnicaObraServico(artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(artTela.TipoParticipacaoTecnicaValorID, art.TipoParticipacaoTecnicaValorID);
            Assert.AreEqual(artTela.NumeroArtVinculada, art.NumeroArtVinculada);
            Assert.AreEqual(artTela.TipoVinculoParticipacaoTecnicaValorID, art.TipoVinculoParticipacaoTecnicaValorID);
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Realizado_O_Passo_Atual_Deve_Ser_Passo_1_Tipo_Participação_Técnica()
        {
            var art = ArtValidaParaContinuarEmissao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = service.InformarTipoParticipacaoTecnicaObraServico(ArtObraServicoTipoParticipacaoTecnicaTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.PassoAtual.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.PassoAtualDescricao));
            Assert.AreEqual(EPassoArtObraServico.Passo_1________Tipo_Participação_Técnica, (EPassoArtObraServico)art.PassoAtual);
            Assert.AreEqual(EPassoArtObraServico.Passo_1________Tipo_Participação_Técnica.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Realizado_O_Maior_Passo_Deve_Ser_Passo_1_Tipo_Participação_Técnica()
        {
            var art = ArtValidaParaContinuarEmissao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = service.InformarTipoParticipacaoTecnicaObraServico(ArtObraServicoTipoParticipacaoTecnicaTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(EPassoArtObraServico.Passo_1________Tipo_Participação_Técnica, (EPassoArtObraServico)art.MaiorPasso);
            Assert.AreEqual(EPassoArtObraServico.Passo_1________Tipo_Participação_Técnica.Descricao(), art.MaiorPassoDescricao);
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Realizado_O_Maior_Passo_Seja_Maior_Que_O_Passo_1_Tipo_Participação_Técnica_O_Maior_Passo_Não_Deve_Ser_Alterado()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.MaiorPasso = (int)EPassoArtObraServico.Passo_2________Empresa_Contratada;
            art.MaiorPassoDescricao = EPassoArtObraServico.Passo_2________Empresa_Contratada.Descricao();
            var maiorPasso = art.MaiorPasso;
            var maiorPassoDescricao = art.MaiorPassoDescricao;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(art);

            art = service.InformarTipoParticipacaoTecnicaObraServico(ArtObraServicoTipoParticipacaoTecnicaTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.MaiorPasso.HasValue);
            Assert.False(string.IsNullOrWhiteSpace(art.MaiorPassoDescricao));
            Assert.AreEqual(maiorPasso, art.MaiorPasso);
            Assert.AreEqual(maiorPassoDescricao, art.MaiorPassoDescricao);
        }

        private Art ArtObraServicoTipoParticipacaoTecnicaTela()
        {
            return ArtBuilder
                .CriarUmaNovaArt()
                .ComTipoParticipacaoTecnica(ETipoParticipacaoTecnica.COAUTOR)
                .Criar();
        }
    }
}