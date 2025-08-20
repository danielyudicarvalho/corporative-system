namespace Test.Logic.Modules.Service.Art.ArtSubstituicao
{
    using System.Collections.Generic;
    using Test.Logic.Builders.Administracao;
    using Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Test.Logic.Builders.Financeiro.Boleto;
    using Builders.Art;
    using Builders.Financeiro;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.Entities.Art;
    using global::Domain.Logic.Entities.Autenticacao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ArtSubstituicaoTeste
    {
        [Test]
        public void Dada_Uma_Análise_Que_Não_Informou_A_Situação_Não_Deve_Deixar_Deferir_Ou_Indeferir()
        {
            var artSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true);
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artSubstituida.SituacaoValorID = ESituacaoART.EM_ANÁLISE;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);
            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.False(analise.EhValido, analise.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Análise_Que_Não_Informou_A_ArtID_Não_Deve_Deixar_Deferir_Ou_Indeferir()
        {
            var artSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true);
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artSubstituida.SituacaoValorID = ESituacaoART.EM_ANÁLISE;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.DEFERIDO)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);
            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.False(analise.EhValido, analise.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Análise_Que_Informou_A_Situação_Diferente_De_Deferido_Ou_Indeferido_Não_Deve_Deixar_Deferir_Ou_Indeferir()
        {
            var artSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true);
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artSubstituida.SituacaoValorID = ESituacaoART.EM_ANÁLISE;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);
            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.False(analise.EhValido, analise.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Análise_Que_Não_Esteja_Com_A_Situação_Aguardando_Aprovação_Não_Deve_Deixar_Deferir_Ou_Indeferir()
        {
            var artSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true);
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artSubstituida.SituacaoValorID = ESituacaoART.EM_ANÁLISE;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.DEFERIDO)
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.DEFERIDO)
                .ComArt(artSubstituida)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);
            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.False(analise.EhValido, analise.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Análise_Que_Esteja_Com_A_Situação_Aguardando_Aprovação_Deve_Deixar_Deferir_Ou_Indeferir()
        {
            var artSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true);
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artSubstituida.SituacaoValorID = ESituacaoART.EM_ANÁLISE;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .ComArt(artSubstituida)
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.DEFERIDO)
                .ComArt(artSubstituida)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);
            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.True(analise.EhValido, analise.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Análise_Deferida_A_ART_Que_Estava_Aguardando_Aprovação_Deve_Ficar_Substituída()
        {
            var artSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true);
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artSubstituida.SituacaoValorID = ESituacaoART.EM_ANÁLISE;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.DEFERIDO)
                .ComArt(artSubstituida)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);
            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.True(analise.EhValido, analise.ObterMensagensPorExtenso());
            Assert.AreEqual(analise.Art.ArtSubstituida.SituacaoValorID, ESituacaoART.SUBSTITUÍDA);
        }

        [Test]
        public void Dada_Uma_Análise_Deferida_A_ART_Que_Estava_Em_Análise_Deve_Ficar_Ativa()
        {
            var artSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true);
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artSubstituida.SituacaoValorID = ESituacaoART.EM_ANÁLISE;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.DEFERIDO)
                .ComArt(artSubstituida)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);
            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.True(analise.EhValido, analise.ObterMensagensPorExtenso());
            Assert.AreEqual(analise.Art.SituacaoValorID, ESituacaoART.ATIVA);
        }

        [Test]
        public void Dada_Uma_Análise_Deferida_Em_Que_A_ART_Não_Seja_Complementar_O_Método_Gerar_Título_Calculando_Diferença_De_Valor_Deve_Ser_Executado()
        {
            var artSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true);
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artSubstituida.SituacaoValorID = ESituacaoART.EM_ANÁLISE;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.DEFERIDO)
                .ComArt(artSubstituida)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);
            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.True(analise.EhValido, analise.ObterMensagensPorExtenso());
            _tituloFinanceiroArtService.Verify(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }

        [Test]
        public void Dada_Uma_Análise_Deferida_Em_Que_A_ART_Seja_Complementar_E_Deve_Gerar_Financeiro_O_Método_Gerar_Título_Calculando_Diferença_De_Valor_Deve_Ser_Executado()
        {
            var artSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true);
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artSubstituida.SituacaoValorID = ESituacaoART.EM_ANÁLISE;
            artSubstituida.ArtComplementar = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .AdicionarContratante(artSubstituida.Contratantes.First())
                .ComObservacao("Observação")
                .Criar();
            artSubstituida.ArtComplementarID = artSubstituida.ArtComplementar.ArtID;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.DEFERIDO)
                .ComArt(artSubstituida)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);
            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.True(analise.EhValido, analise.ObterMensagensPorExtenso());
            _tituloFinanceiroArtService.Verify(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }
        
        [Test]
        public void Dada_Uma_Análise_Deferida_Em_Que_A_ART_De_Substituicao_Complementar_Que_Ja_Pagaou_Tenha_Gerado_Título_Financeiro_A_Situação_Da_ART_Deve_Ser_Ativa()
        {
            var artSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true);
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artSubstituida.SituacaoValorID = ESituacaoART.EM_ANÁLISE;
            artSubstituida.ArtComplementar = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .AdicionarContratante(artSubstituida.Contratantes.First())
                .ComObservacao("Observação")
                .Criar();
            artSubstituida.AtividadesTecnicas.Add(AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComNivelOperacaoArtID(1)
                .ComTipoObraServicoArtID(5)
                .ComUnidadeMedidaAtividadeArtID(4)
                .ComAtividadeArtID(6)
                .Criar());

            artSubstituida.ArtComplementarID = artSubstituida.ArtComplementar.ArtID;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.DEFERIDO)
                .ComArt(artSubstituida)
                .Criar();
            analise.Art.TituloFinanceiro = TituloBuilder
                .CriarUmTitulo()
                .ComSaldo(100)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);
            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.True(analise.EhValido, analise.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoART.ATIVA, analise.Art.SituacaoValorID);
        }
        
        [Test]
        public void Dada_Uma_Análise_Deferida_Em_Que_A_ART_Tenha_Gerado_Título_Financeiro_E_O_Mesmo_Possua_Saldo_A_Situação_Da_ART_Deve_Ser_Concluída()
        {
            var artSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true);
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artSubstituida.SituacaoValorID = ESituacaoART.EM_ANÁLISE;
            artSubstituida.ArtComplementar = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .AdicionarContratante(artSubstituida.Contratantes.First())
                .ComObservacao("Observação")
                .Criar();
            artSubstituida.AtividadesTecnicas.Add(AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComNivelOperacaoArtID(1)
                .ComTipoObraServicoArtID(5)
                .ComUnidadeMedidaAtividadeArtID(4)
                .ComAtividadeArtID(6)
                .Criar());

            artSubstituida.ArtSubstituida.FaixaPagamento = null;

            artSubstituida.ArtComplementarID = artSubstituida.ArtComplementar.ArtID;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.DEFERIDO)
                .ComArt(artSubstituida)
                .Criar();
            analise.Art.TituloFinanceiro = TituloBuilder
                .CriarUmTitulo()
                .ComSaldo(100)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);
            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.True(analise.EhValido, analise.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoART.CONCLUÍDA, analise.Art.SituacaoValorID);
        }

        [Test]
        public void Dada_Uma_Análise_Deferida_A_ART_Que_Estava_Em_Análise_Deve_Conter_O_Número_De_Substituição()
        {
            var artSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true);
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artSubstituida.SituacaoValorID = ESituacaoART.EM_ANÁLISE;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.DEFERIDO)
                .ComArt(artSubstituida)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);
            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.True(analise.EhValido, analise.ObterMensagensPorExtenso());
            Assert.True(analise.Art.NumeroSubstituicoes.HasValue);
        }

        [Test]
        public void Dada_Uma_Análise_Deferida_De_Uma_ART_Substituída_Mais_De_Uma_Vez_A_ART_Que_Estava_Em_Análise_Deve_Conter_O_Número_De_Substituição_Incrementado_Em_Mais_Um()
        {
            var artSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true);
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artSubstituida.SituacaoValorID = ESituacaoART.EM_ANÁLISE;
            artSubstituida.ArtSubstituida.ArtSubstituida = ArtBuilder.CriarUmaNovaArt().Criar();
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.DEFERIDO)
                .ComArt(artSubstituida)
                .Criar();
            const int numeroDeSubstituicao = 2;
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);
            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.True(analise.EhValido, analise.ObterMensagensPorExtenso());
            Assert.AreEqual(analise.Art.NumeroSubstituicoes, numeroDeSubstituicao);
        }

        [Test]
        public void Dada_Uma_Análise_Deferida_A_Situação_Final_Deve_Ser_Deferida()
        {
            var artSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true);
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artSubstituida.SituacaoValorID = ESituacaoART.EM_ANÁLISE;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.DEFERIDO)
                .ComArt(artSubstituida)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);
            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.True(analise.EhValido, analise.ObterMensagensPorExtenso());
            Assert.AreEqual(analise.SituacaoAnaliseValorID, ESituacaoAprovacaoSubstituicaoART.DEFERIDO);
        }
        
        [Test]
        public void Ao_Deferir_Uma_Analise_De_Art_De_Receituario_E_Nao_Informar_As_Configuraceos_Retornar_Quebra_De_Regra()
        {
            var artSubstituida = ArtReceituario();
            artSubstituida.ArtSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true).ArtSubstituida;
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.DEFERIDO)
                .ComArt(artSubstituida)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);


            configuracaoModuloRepository.Setup(x => x.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>()));

            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.False(analise.EhValido, analise.ObterMensagensPorExtenso());
            
        }

        [Test]
        public void Ao_Deferir_Uma_Analise_De_Art_De_Receituario_E_Informar_As_Configuraceos_Retornar_Sucesso()
        {
            var artSubstituida = ArtReceituario();
            artSubstituida.ArtSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true).ArtSubstituida;
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.DEFERIDO)
                .ComArt(artSubstituida)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);

            configuracaoModuloRepository.Setup(x => x.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloReceituario().AsQueryable());

            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.True(analise.EhValido, analise.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Deferir_Uma_Analise_De_Art_De_Receituario_Que_Fique_Ativa_A_Mesma_Deve_Possuir_Saldo_Igual_A_Quantidade_Maxima()
        {
            var artSubstituida = ArtReceituario();
            artSubstituida.ArtSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true).ArtSubstituida;
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.DEFERIDO)
                .ComArt(artSubstituida)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);

            configuracaoModuloRepository.Setup(x => x.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloReceituario().AsQueryable());

            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.True(analise.EhValido, analise.ObterMensagensPorExtenso());
            Assert.True(analise.Art.SaldoRA.HasValue);
            Assert.True(analise.Art.SaldoRA > 0);
            Assert.AreEqual(analise.Art.SaldoRA, analise.Art.QtdMaximaRA);


        }

        [Test]
        public void Dada_Uma_Análise_Indeferida_A_Situação_Final_Deve_Ser_Indeferida()
        {
            var artSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true);
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artSubstituida.SituacaoValorID = ESituacaoART.EM_ANÁLISE;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            var motivo = ArtMotivoIndeferimentoSubstituicaoBuilder
                .CriarUmNovoMotivoIndeferimentoSubstituicao()
                .ComDescricao("Motivo 1")
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.INDEFERIDO)
                .ComArt(artSubstituida)
                .AdicionarMotivo(motivo)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);
            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.True(analise.EhValido, analise.ObterMensagensPorExtenso());
            Assert.AreEqual(analise.SituacaoAnaliseValorID, ESituacaoAprovacaoSubstituicaoART.INDEFERIDO);
        }

        [Test]
        public void Dada_Uma_Análise_Indeferida_A_ART_Que_Estava_Aguardando_Aprovação_Deve_Ficar_Ativa()
        {
            var artSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true);
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artSubstituida.SituacaoValorID = ESituacaoART.EM_ANÁLISE;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            var motivo = ArtMotivoIndeferimentoSubstituicaoBuilder
                .CriarUmNovoMotivoIndeferimentoSubstituicao()
                .ComDescricao("Motivo 1")
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .AdicionarMotivo(motivo)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.INDEFERIDO)
                .ComArt(artSubstituida)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);
            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.True(analise.EhValido, analise.ObterMensagensPorExtenso());
            Assert.AreEqual(analise.Art.ArtSubstituida.SituacaoValorID, ESituacaoART.ATIVA);
        }

        [Test]
        public void Dada_Uma_Análise_Indeferida_A_ART_Que_Estava_Em_Análise_Deve_Ficar_Indeferida()
        {
            var artSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true);
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artSubstituida.SituacaoValorID = ESituacaoART.EM_ANÁLISE;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            var motivo = ArtMotivoIndeferimentoSubstituicaoBuilder
                .CriarUmNovoMotivoIndeferimentoSubstituicao()
                .ComDescricao("Motivo 1")
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .AdicionarMotivo(motivo)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.INDEFERIDO)
                .ComArt(artSubstituida)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);
            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.True(analise.EhValido, analise.ObterMensagensPorExtenso());
            Assert.AreEqual(analise.Art.SituacaoValorID, ESituacaoART.INDEFERIDO);
        }

        [Test]
        public void Dada_Uma_Análise_Indeferida_Que_Não_Tenha_Informado_Os_Motivos_Não_Deve_Deixar_Indeferir()
        {
            var artSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true);
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artSubstituida.SituacaoValorID = ESituacaoART.EM_ANÁLISE;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.INDEFERIDO)
                .ComArt(artSubstituida)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);
            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.False(analise.EhValido, analise.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Análise_Indeferida_Que_Tenha_Informado_Os_Motivos_Deve_Deixar_Indeferir()
        {
            var artSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true);
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artSubstituida.SituacaoValorID = ESituacaoART.EM_ANÁLISE;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.INDEFERIDO)
                .ComArt(artSubstituida)
                .AdicionarMotivo(ArtMotivoIndeferimentoSubstituicaoBuilder.CriarUmNovoMotivoIndeferimentoSubstituicao().ComDescricao("Motivo 1").Criar())
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);
            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.True(analise.EhValido, analise.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Análise_Indeferida_Que_Tenha_Informado_Os_Motivos_A_Análise_Deve_Salvar_Os_Motivos()
        {
            var artSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true);
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artSubstituida.SituacaoValorID = ESituacaoART.EM_ANÁLISE;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.INDEFERIDO)
                .ComArt(artSubstituida)
                .AdicionarMotivo(ArtMotivoIndeferimentoSubstituicaoBuilder.CriarUmNovoMotivoIndeferimentoSubstituicao().ComDescricao("Motivo 1").Criar())
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);
            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.True(analise.EhValido, analise.ObterMensagensPorExtenso());
            Assert.True(analise.MotivosIndeferimento.Any(), analise.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Análise_Realizada_O_Campo_Usuário_Da_Análise_Deve_Estar_Preenchido()
        {
            var artSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true);
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artSubstituida.SituacaoValorID = ESituacaoART.EM_ANÁLISE;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.DEFERIDO)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);
            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.True(analise.EhValido, analise.ObterMensagensPorExtenso());
            Assert.True(analise.UsuarioAnaliseID.HasValue, analise.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Análise_Realizada_O_Campo_Data_Da_Análise_Deve_Estar_Preenchido()
        {
            var artSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true);
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artSubstituida.SituacaoValorID = ESituacaoART.EM_ANÁLISE;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.DEFERIDO)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);
            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.True(analise.EhValido, analise.ObterMensagensPorExtenso());
            Assert.True(analise.DataAnalise.HasValue, analise.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Análise_Realizada_O_Campo_Data_Da_Análise_Deve_Ser_Válido()
        {
            var artSubstituida = CriarUmaArtSubstituida(ETipoArt.OBRA_SERVIÇO, true);
            artSubstituida.ArtSubstituida.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artSubstituida.SituacaoValorID = ESituacaoART.EM_ANÁLISE;
            var analise = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO)
                .Criar();
            var analiseTela = ArtSubstituicaoBuilder
                .CriarUmaNovaArtSubstituicao()
                .ComArt(artSubstituida)
                .ComSituacaoAnalise(ESituacaoAprovacaoSubstituicaoART.DEFERIDO)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise);
            _tituloFinanceiroArtService.Setup(_ => _.GerarTituloCalculandoDiferencaValor(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(analise.Art);

            analise = _service.DeferirOuIndeferirSubstituicao(analiseTela, _usuarioLogado);

            Assert.True(analise.EhValido, analise.ObterMensagensPorExtenso());
            Assert.True(analise.DataAnalise.HasValue);
            Assert.AreEqual(analise.DataAnalise.Value.Date, Today);
        }
        
        private Art ArtReceituario()
        {
            return ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComTipoParticipacaoTecnica(ETipoParticipacaoTecnica.INDIVIDUAL)
                .ComSituacao(ESituacaoART.EM_ANÁLISE)
                .ComTituloFinanceiro(TituloBuilder
                    .CriarUmTitulo()
                    .ComValor(150)
                    .ComTotalDeParcelas(1)
                    .ComPagamento(150)
                    .AdicionarGuia(GuiaBuilder.CriarUmaGuia()
                        .ComSituacao(ESituacaoGuia.ATIVO)
                        .ComValor(150)
                        .ComNumeroDeParcela(1)
                        .ComBoleto(BoletoBuilder
                            .CriarUmNovoBoleto()
                            .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                            .Criar())
                        .Criar())
                    .ComSituacao(ESituacaoTitulo.ATIVO)
                    .Criar())
                .ComFaixaContrato(1)
                .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                .ComProfissional(ProfissionalSistemaBuilder
                    .CriarUmNovoProfissional()
                    .ComPessoaID(_usuarioLogado.PessoaID)
                    .Criar())
                .AdicionarAtividadeTecnica(AtividadeTecnicaArtBuilder
                    .CriarUmaNovAtividadeTecnicaArt()
                    .ComNivelOperacaoArt(NivelOperacaoArtBuilder
                        .CriarUmNovoNivelOperacaoArt()
                        .ComCodigoCONFEA((int)ENivelOperacaoArtCodigoConfea.Assistência)
                        .Criar())
                    .ComAtividadeArt(AtividadeArtBuilder
                        .CriarUmaNovaAtividadeArt()
                        .ComCodigoCONFEA((int)EAtividadeArtCodigoConfea.Assistência)
                        .Criar())
                    .ComTipoObraServicoArt(TipoObraServicoArtBuilder
                        .CriarUmNovoTipoObraServicoArt()
                        .ComCONFEAID((int)ETipoObraServicoArtCodigoConfea.De_Receituário_Agronômico)
                        .Criar())
                    .Criar())
                .Criar();
        }
        private List<ConfiguracaoModulo> ConfiguracoesModuloReceituario()
        {
            var configuracaoModuloFaixa1 = ConfiguracaoModuloBuilder
                .CriarUmaNovaConfiguracaoModulo()
                .ComTipo(ETipoConfiguracaoModulo.Qtd_Máxima_Receituário_Faixa_1_ART)
                .ComInteiro(51)
                .Criar();
            var configuracaoModuloFaixa2 = ConfiguracaoModuloBuilder
                .CriarUmaNovaConfiguracaoModulo()
                .ComTipo(ETipoConfiguracaoModulo.Qtd_Máxima_Receituário_Faixa_2_ART)
                .ComInteiro(90)
                .Criar();
            var configuracaoModuloFaixa3 = ConfiguracaoModuloBuilder
                .CriarUmaNovaConfiguracaoModulo()
                .ComTipo(ETipoConfiguracaoModulo.Qtd_Máxima_Receituário_Faixa_3_ART)
                .ComInteiro(136)
                .Criar();

            return new List<ConfiguracaoModulo> { configuracaoModuloFaixa1, configuracaoModuloFaixa2, configuracaoModuloFaixa3 };
        }
    }
}