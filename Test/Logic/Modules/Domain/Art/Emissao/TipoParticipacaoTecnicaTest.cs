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
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Em_Que_A_Situação_Da_ART_Não_Seja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.SituacaoValorID = ESituacaoART.ATIVA;

            art.InformarTipoParticipacaoTecnicaObraServico(ArtObraServicoTipoParticipacaoTecnicaTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Em_Que_A_ART_Esteja_Excluída_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.Excluido = true;

            art.InformarTipoParticipacaoTecnicaObraServico(ArtObraServicoTipoParticipacaoTecnicaTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Em_Que_O_Profissional_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.Profissional.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;

            art.InformarTipoParticipacaoTecnicaObraServico(ArtObraServicoTipoParticipacaoTecnicaTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Em_Que_O_Profissional_Não_Possua_RNP_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.Profissional.RegistroNacionalProfissional = null;

            art.InformarTipoParticipacaoTecnicaObraServico(ArtObraServicoTipoParticipacaoTecnicaTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Em_Que_A_ART_Não_Pertença_Ao_Profissional_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.ProfissionalID++;

            art.InformarTipoParticipacaoTecnicaObraServico(ArtObraServicoTipoParticipacaoTecnicaTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Em_Que_A_ART_Não_Seja_De_Obra_Serviço_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;

            art.InformarTipoParticipacaoTecnicaObraServico(ArtObraServicoTipoParticipacaoTecnicaTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Em_Que_O_Tipo_Da_Participação_Técnica_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            var artTela = ArtObraServicoTipoParticipacaoTecnicaTela();
            artTela.TipoParticipacaoTecnicaValorID = null;

            art.InformarTipoParticipacaoTecnicaObraServico(artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Em_Que_O_Tipo_Da_Participação_Técnica_Seja_Coautoria_Vinculada_E_O_Número_Da_ART_Vinculada_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            var artTela = ArtObraServicoTipoParticipacaoTecnicaTela();
            artTela.TipoParticipacaoTecnicaValorID = ETipoParticipacaoTecnica.COAUTORIA_VINCULADA;
            artTela.NumeroArtVinculada = null;

            art.InformarTipoParticipacaoTecnicaObraServico(artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Em_Que_O_Tipo_Da_Participação_Técnica_Seja_Corresponsabilidade_Vinculada_E_O_Número_Da_ART_Vinculada_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            var artTela = ArtObraServicoTipoParticipacaoTecnicaTela();
            artTela.TipoParticipacaoTecnicaValorID = ETipoParticipacaoTecnica.CORRESPONSABILIDADE_VINCULADA;
            artTela.NumeroArtVinculada = null;

            art.InformarTipoParticipacaoTecnicaObraServico(artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Em_Que_O_Tipo_Da_Participação_Técnica_Seja_Equipe_Vinculada_E_O_Número_Da_ART_Vinculada_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            var artTela = ArtObraServicoTipoParticipacaoTecnicaTela();
            artTela.TipoParticipacaoTecnicaValorID = ETipoParticipacaoTecnica.EQUIPE_VINCULADA;
            artTela.NumeroArtVinculada = null;

            art.InformarTipoParticipacaoTecnicaObraServico(artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Em_Que_O_Número_Da_ART_Vinculada_Seja_O_Mesmo_Número_Da_ART_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            art.Numero = "1345546546546465";
            var artTela = ArtObraServicoTipoParticipacaoTecnicaTela();
            artTela.TipoParticipacaoTecnicaValorID = ETipoParticipacaoTecnica.EQUIPE_VINCULADA;
            artTela.NumeroArtVinculada = art.Numero;

            art.InformarTipoParticipacaoTecnicaObraServico(artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Em_Que_O_Tipo_Da_Participação_Técnica_Seja_Individual_E_O_Número_Da_ART_Vinculada_Seja_Informado_E_O_Tipo_Do_Vinculo_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            var artTela = ArtObraServicoTipoParticipacaoTecnicaTela();
            artTela.TipoParticipacaoTecnicaValorID = ETipoParticipacaoTecnica.INDIVIDUAL;
            artTela.NumeroArtVinculada = "1325741212";
            artTela.ArtVinculada = ArtVinculada();
            artTela.TipoVinculoParticipacaoTecnicaValorID = null;

            art.InformarTipoParticipacaoTecnicaObraServico(artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Em_Que_O_Número_Da_ART_Vinculada_Seja_Informado_E_A_ART_Não_Seja_Do_ECrea_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            var artTela = ArtObraServicoTipoParticipacaoTecnicaTela();
            artTela.TipoParticipacaoTecnicaValorID = ETipoParticipacaoTecnica.COAUTORIA_VINCULADA;
            artTela.NumeroArtVinculada = "1325741212";
            artTela.ArtVinculada = null;

            art.InformarTipoParticipacaoTecnicaObraServico(artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Em_Que_A_ART_Vinculada_Não_Seja_De_Obra_Serviço_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            var artTela = ArtObraServicoTipoParticipacaoTecnicaTela();
            artTela.TipoParticipacaoTecnicaValorID = ETipoParticipacaoTecnica.COAUTORIA_VINCULADA;
            artTela.NumeroArtVinculada = "1325741212";
            artTela.ArtVinculada = ArtVinculada();
            artTela.ArtVinculada.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;

            art.InformarTipoParticipacaoTecnicaObraServico(artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Em_Que_A_ART_Vinculada_Seja_Complementar_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            var artTela = ArtObraServicoTipoParticipacaoTecnicaTela();
            artTela.TipoParticipacaoTecnicaValorID = ETipoParticipacaoTecnica.COAUTORIA_VINCULADA;
            artTela.NumeroArtVinculada = "1325741212";
            artTela.ArtVinculada = ArtVinculada();
            artTela.ArtVinculada.ArtComplementarID = 10;

            art.InformarTipoParticipacaoTecnicaObraServico(artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_De_Uma_ART_Que_Não_Seja_De_Substituição_Em_Que_A_ART_Vinculada_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            var artTela = ArtObraServicoTipoParticipacaoTecnicaTela();
            artTela.TipoParticipacaoTecnicaValorID = ETipoParticipacaoTecnica.COAUTORIA_VINCULADA;
            artTela.NumeroArtVinculada = "1325741212";
            artTela.ArtVinculada = ArtVinculada();
            artTela.ArtVinculada.SituacaoValorID = ESituacaoART.BAIXADA;

            art.InformarTipoParticipacaoTecnicaObraServico(artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Em_Que_O_Tipo_Da_Participação_Técnica_Seja_Coautoria_Vinculada_Em_Que_O_Tipo_Da_Participação_Técnica_Da_ART_Vinculada_Não_Seja_Coautoria_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            var artTela = ArtObraServicoTipoParticipacaoTecnicaTela();
            artTela.TipoParticipacaoTecnicaValorID = ETipoParticipacaoTecnica.COAUTORIA_VINCULADA;
            artTela.NumeroArtVinculada = "1325741212";
            artTela.ArtVinculada = ArtVinculada();
            artTela.ArtVinculada.TipoParticipacaoTecnicaValorID = ETipoParticipacaoTecnica.CORRESPONSABILIDADE;

            art.InformarTipoParticipacaoTecnicaObraServico(artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Em_Que_O_Tipo_Da_Participação_Técnica_Seja_Corresponsabilidade_Vinculada_Em_Que_O_Tipo_Da_Participação_Técnica_Da_ART_Vinculada_Não_Seja_Corresponsabilidade_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            var artTela = ArtObraServicoTipoParticipacaoTecnicaTela();
            artTela.TipoParticipacaoTecnicaValorID = ETipoParticipacaoTecnica.CORRESPONSABILIDADE_VINCULADA;
            artTela.NumeroArtVinculada = "1325741212";
            artTela.ArtVinculada = ArtVinculada();
            artTela.ArtVinculada.TipoParticipacaoTecnicaValorID = ETipoParticipacaoTecnica.COAUTOR;

            art.InformarTipoParticipacaoTecnicaObraServico(artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Em_Que_O_Tipo_Da_Participação_Técnica_Seja_Equipe_Vinculada_Em_Que_O_Tipo_Da_Participação_Técnica_Da_ART_Vinculada_Não_Seja_Equipe_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            var artTela = ArtObraServicoTipoParticipacaoTecnicaTela();
            artTela.TipoParticipacaoTecnicaValorID = ETipoParticipacaoTecnica.EQUIPE_VINCULADA;
            artTela.NumeroArtVinculada = "1325741212";
            artTela.ArtVinculada = ArtVinculada();
            artTela.ArtVinculada.TipoParticipacaoTecnicaValorID = ETipoParticipacaoTecnica.COAUTOR;

            art.InformarTipoParticipacaoTecnicaObraServico(artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Em_Que_O_Tipo_Da_Participação_Técnica_Seja_Individual_Em_Que_O_Tipo_Da_Participação_Técnica_Da_ART_Vinculada_Não_Seja_Individual_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaContinuarEmissao();
            var artTela = ArtObraServicoTipoParticipacaoTecnicaTela();
            artTela.TipoParticipacaoTecnicaValorID = ETipoParticipacaoTecnica.EQUIPE_VINCULADA;
            artTela.NumeroArtVinculada = "1325741212";
            artTela.ArtVinculada = ArtVinculada();
            artTela.ArtVinculada.TipoParticipacaoTecnicaValorID = ETipoParticipacaoTecnica.COAUTOR;

            art.InformarTipoParticipacaoTecnicaObraServico(artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Realizado_As_Informações_Devem_Corresponder_As_Informadas_Pelo_Profissional()
        {
            var art = ArtValidaParaContinuarEmissao();
            var artTela = ArtObraServicoTipoParticipacaoTecnicaTela();

            art.InformarTipoParticipacaoTecnicaObraServico(artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(artTela.TipoParticipacaoTecnicaValorID, art.TipoParticipacaoTecnicaValorID);
            Assert.AreEqual(artTela.NumeroArtVinculada, art.NumeroArtVinculada);
            Assert.AreEqual(artTela.TipoVinculoParticipacaoTecnicaValorID, art.TipoVinculoParticipacaoTecnicaValorID);
        }

        [Test]
        public void Dado_Informar_Tipo_Participação_Técnica_Obra_Serviço_Realizado_O_Passo_Atual_Deve_Ser_Passo_1_Tipo_Participação_Técnica()
        {
            var art = ArtValidaParaContinuarEmissao();

            art.InformarTipoParticipacaoTecnicaObraServico(ArtObraServicoTipoParticipacaoTecnicaTela(), _usuarioLogado);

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

            art.InformarTipoParticipacaoTecnicaObraServico(ArtObraServicoTipoParticipacaoTecnicaTela(), _usuarioLogado);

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

            art.InformarTipoParticipacaoTecnicaObraServico(ArtObraServicoTipoParticipacaoTecnicaTela(), _usuarioLogado);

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
        private Art ArtVinculada()
        {
            return ArtBuilder
                .CriarUmaNovaArt()
                .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                .ComTipoParticipacaoTecnica(ETipoParticipacaoTecnica.COAUTOR)
                .ComSituacao(ESituacaoART.ATIVA)
                .Criar();
        }
    }
}