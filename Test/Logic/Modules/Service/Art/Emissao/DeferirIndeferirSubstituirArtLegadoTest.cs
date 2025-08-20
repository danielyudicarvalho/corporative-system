namespace Test.Logic.Modules.Service.Art.Emissao
{
    using System;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Galera;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Art;
    using Test.Logic.Builders.Financeiro;
    using Test.Logic.Builders.Financeiro.Boleto;
    using Test.Logic.Builders.Legado.Art;
    using Moq;
    using NUnit.Framework;
    public partial class EmissaoArtTest
    {
        [Test]
        public void Ao_Deferir_Ou_Indeferir_Uma_Substituicao_De_Art_Do_Sistema_Legado_E_Nao_Encontrar_A_Substituta_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var art = service.DeferirIndeferirSubstituicaoLegado(15, 0, string.Empty, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Deferir_Ou_Indeferir_Uma_Substituicao_De_Art_Do_Sistema_Legado_E_Nao_Informar_A_Situacao_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ArtObraServicoValida());

            var art = service.DeferirIndeferirSubstituicaoLegado(15, 0, string.Empty, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Deferir_Ou_Indeferir_Uma_Substituicao_Do_Sistema_Legado_E_O_Usuario_Nao_For_Funcionario_Do_CREA_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ArtObraServicoValida());

            var usuario = new UsuarioLogado { UsuarioID = 1, GrupoAcessoID = EGrupoAcesso.EXTERNO.ToInt32() };

            var art = service.DeferirIndeferirSubstituicaoLegado(15, ESituacaoAnaliseSubstituicaoART.INDEFERIDO, string.Empty, usuario);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Deferir_Ou_Indeferir_Uma_Substituicao_Do_Sistema_Legado_E_A_ART_Nao_Estiver_Aguardando_Aprovacao_Retornar_Quebra_De_Regra()
        {

            var artBD = ArtObraServicoValida();
            artBD.SituacaoValorID = ESituacaoART.ATIVA;
            artBD.NumeroArtSubstituida = "14";

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.DeferirIndeferirSubstituicaoLegado(15, ESituacaoAnaliseSubstituicaoART.INDEFERIDO, "Teste", _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Deferir_Ou_Indeferir_Uma_Substituicao_Do_Sistema_Legado_E_A_ART_Nao_For_De_Substituicao_Retornar_Quebra_De_Regra()
        {

            var artBD = ArtObraServicoValida();
            artBD.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.DeferirIndeferirSubstituicaoLegado(15, ESituacaoAnaliseSubstituicaoART.INDEFERIDO, "Teste", _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Deferir_Ou_Indeferir_Uma_Substituicao_Do_Sistema_Legado_E_A_ART_Nao_For_De_Substituicao_Do_Sistema_Legado_Retornar_Quebra_De_Regra()
        {

            var artBD = ArtObraServicoValida();
            artBD.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artBD.ArtSubstituidaID = 5;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.DeferirIndeferirSubstituicaoLegado(15, ESituacaoAnaliseSubstituicaoART.INDEFERIDO, "Teste", _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Indeferir_Uma_Substituicao_Do_Sistema_Legado_E_A_ART_Nao_Informar_O_Motivo_Retornar_Quebra_De_Regra()
        {

            var artBD = ArtObraServicoValida();
            artBD.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artBD.NumeroArtSubstituida = "14";

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.DeferirIndeferirSubstituicaoLegado(15, ESituacaoAnaliseSubstituicaoART.INDEFERIDO, string.Empty, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Indeferir_Uma_Substituicao_Do_Sistema_Legado_E_A_Situacao_Da_Mesma_Deve_Ser_INDEFERIDO()
        {

            var artBD = ArtObraServicoValida();
            artBD.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artBD.NumeroArtSubstituida = "14";

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var motivo = "Motivo";

            var art = service.DeferirIndeferirSubstituicaoLegado(15, ESituacaoAnaliseSubstituicaoART.INDEFERIDO, motivo, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoART.INDEFERIDO, art.SituacaoValorID);
        }

        [Test]
        public void Ao_Indeferir_Uma_Substituicao_Do_Sistema_Legado_O_Motivo_Deve_Ser_O_Informado()
        {

            var artBD = ArtObraServicoValida();
            artBD.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artBD.NumeroArtSubstituida = "14";

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var motivo = "Motivo";

            var art = service.DeferirIndeferirSubstituicaoLegado(15, ESituacaoAnaliseSubstituicaoART.INDEFERIDO, motivo, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(motivo, art.MotivoIndeferimentoSubstituicao);
        }

        [Test]
        public void Ao_Indeferir_Uma_Substituicao_Do_Sistema_Legado_O_Usuario_De_Indeferimento_Deve_Ser_O_Logado()
        {

            var artBD = ArtObraServicoValida();
            artBD.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artBD.NumeroArtSubstituida = "14";

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var motivo = "Motivo";

            var art = service.DeferirIndeferirSubstituicaoLegado(15, ESituacaoAnaliseSubstituicaoART.INDEFERIDO, motivo, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, art.UsuarioAprovouDeferiuSubID);
        }

        [Test]
        public void Ao_Deferir_Uma_Substituicao_Do_Sistema_Legado_E_Nao_Encontrala_A_Art_Substituida_Do_Legado_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtObraServicoValida();
            var tituloFinanceiro = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComValor(_valorFaixa1ObraServico)
                .ComSaldo(_valorFaixa1ObraServico)
                .AdicionarGuia(GuiaBuilder
                    .CriarUmaGuia()
                    .ComGuiaID(10)
                    .ComCriterioCobrancaID(157)
                    .ComValor(_valorFaixa1ObraServico)
                    .ComBoleto(BoletoBuilder
                        .CriarUmNovoBoleto()
                        .ComBoletoID(10)
                        .ComValor(_valorFaixa1ObraServico)
                        .Criar())
                    .Criar())
                .Criar();
            artBD.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artBD.NumeroArtSubstituida = "14";

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            artSistemaLegadoRepository.Setup(x => x.ObterPorNumeroECpf(It.IsAny<string>(), It.IsAny<string>()));


            _criterioCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(CriterioCobrancaBuilder
                    .CriarUmNovoCriterio()
                    .ComFaixasParaArtObraServico(DateTime.Today.Year, 100, 200, 300)
                    .Criar());

            _criterioCobrancaRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()))
                .Returns(CriterioCobrancaBuilder
                    .CriarUmNovoCriterio()
                    .ComFaixasParaArtObraServico(DateTime.Today.Year, 100, 200, 300)
                    .Criar());

            _gerarTituloFinanceiroArtService.Setup(x => x.GerarTituloParaGravarValorArtLegado(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(tituloFinanceiro);

            var art = service.DeferirIndeferirSubstituicaoLegado(15, ESituacaoAnaliseSubstituicaoART.DEFERIDO, string.Empty, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Deferir_Uma_Substituicao_Do_Sistema_Legado_E_A_Situacao_Da_Art_Substituida_Deve_Ficar_Invalida()
        {
            var artBD = ArtObraServicoValida();
            var tituloFinanceiro = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComValor(_valorFaixa1ObraServico)
                .ComSaldo(_valorFaixa1ObraServico)
                .AdicionarGuia(GuiaBuilder
                    .CriarUmaGuia()
                    .ComGuiaID(10)
                    .ComCriterioCobrancaID(157)
                    .ComValor(_valorFaixa1ObraServico)
                    .ComBoleto(BoletoBuilder
                        .CriarUmNovoBoleto()
                        .ComBoletoID(10)
                        .ComValor(_valorFaixa1ObraServico)
                        .Criar())
                    .Criar())
                .Criar();
            artBD.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artBD.NumeroArtSubstituida = "14";

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var artLegado = ArtLegadoBuilder
                .CriarUmaNovaArtLegadoBuilder()
                .ComSituacaoAtual(ESituacaoArtGalera.VÁLIDA)
                .ComCpfProfissional(_usuarioLogado.CPF)
                .Criar();

            artSistemaLegadoRepository.Setup(x => x.ObterPorNumeroECpf(It.IsAny<string>(), It.IsAny<string>())).Returns(artLegado);

            _criterioCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(CriterioCobrancaBuilder
                    .CriarUmNovoCriterio()
                    .ComFaixasParaArtObraServico(DateTime.Today.Year, 100, 200, 300)
                    .Criar());

            _criterioCobrancaRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()))
                .Returns(CriterioCobrancaBuilder
                    .CriarUmNovoCriterio()
                    .ComFaixasParaArtObraServico(DateTime.Today.Year, 100, 200, 300)
                    .Criar());

            _gerarTituloFinanceiroArtService.Setup(x => x.GerarTituloParaGravarValorArtLegado(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(tituloFinanceiro);

            var art = service.DeferirIndeferirSubstituicaoLegado(15, ESituacaoAnaliseSubstituicaoART.DEFERIDO, string.Empty, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual((byte)ESituacaoArtGalera.INVALIDA, artLegado.SituacaoAtual);
        }

        [Test]
        public void Ao_Deferir_Uma_Substituicao_Do_Sistema_Legado_E_A_Situacao_Da_Mesma_Deve_Ser_Ativa()
        {
            var artBD = ArtObraServicoValida();
            var tituloFinanceiro = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComValor(_valorFaixa1ObraServico)
                .ComSaldo(_valorFaixa1ObraServico)
                .AdicionarGuia(GuiaBuilder
                    .CriarUmaGuia()
                    .ComGuiaID(10)
                    .ComCriterioCobrancaID(157)
                    .ComValor(_valorFaixa1ObraServico)
                    .ComBoleto(BoletoBuilder
                        .CriarUmNovoBoleto()
                        .ComBoletoID(10)
                        .ComValor(_valorFaixa1ObraServico)
                        .Criar())
                    .Criar())
                .Criar();
            artBD.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artBD.NumeroArtSubstituida = "14";

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            artSistemaLegadoRepository.Setup(x => x.ObterPorNumeroECpf(It.IsAny<string>(), It.IsAny<string>())).Returns(
                ArtLegadoBuilder
                    .CriarUmaNovaArtLegadoBuilder()
                    .ComSituacaoAtual(ESituacaoArtGalera.VÁLIDA)
                    .ComCpfProfissional(_usuarioLogado.CPF)
                    .Criar());


            _criterioCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(CriterioCobrancaBuilder
                    .CriarUmNovoCriterio()
                    .ComFaixasParaArtObraServico(DateTime.Today.Year, 100, 200, 300)
                    .Criar());

            _criterioCobrancaRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()))
                .Returns(CriterioCobrancaBuilder
                    .CriarUmNovoCriterio()
                    .ComFaixasParaArtObraServico(DateTime.Today.Year, 100, 200, 300)
                    .Criar());

            _gerarTituloFinanceiroArtService.Setup(x => x.GerarTituloParaGravarValorArtLegado(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(tituloFinanceiro);

            var art = service.DeferirIndeferirSubstituicaoLegado(15, ESituacaoAnaliseSubstituicaoART.DEFERIDO, string.Empty, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoART.ATIVA, art.SituacaoValorID);
        }

        [Test]
        public void Ao_Deferir_Uma_Substituicao_Do_Sistema_Legado_O_Usuario_De_Indeferimento_Deve_Ser_O_Logado()
        {
            var artBD = ArtObraServicoValida();
            var tituloFinanceiro = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComValor(_valorFaixa1ObraServico)
                .ComSaldo(_valorFaixa1ObraServico)
                .AdicionarGuia(GuiaBuilder
                    .CriarUmaGuia()
                    .ComGuiaID(10)
                    .ComCriterioCobrancaID(157)
                    .ComValor(_valorFaixa1ObraServico)
                    .ComBoleto(BoletoBuilder
                        .CriarUmNovoBoleto()
                        .ComBoletoID(10)
                        .ComValor(_valorFaixa1ObraServico)
                        .Criar())
                    .Criar())
                .Criar();
            artBD.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artBD.NumeroArtSubstituida = "14";

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            artSistemaLegadoRepository.Setup(x => x.ObterPorNumeroECpf(It.IsAny<string>(), It.IsAny<string>())).Returns(
                ArtLegadoBuilder
                    .CriarUmaNovaArtLegadoBuilder()
                    .ComSituacaoAtual(ESituacaoArtGalera.VÁLIDA)
                    .ComCpfProfissional(_usuarioLogado.CPF)
                    .Criar());


            _criterioCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(CriterioCobrancaBuilder
                    .CriarUmNovoCriterio()
                    .ComFaixasParaArtObraServico(DateTime.Today.Year, 100, 200, 300)
                    .Criar());

            _criterioCobrancaRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()))
                .Returns(CriterioCobrancaBuilder
                    .CriarUmNovoCriterio()
                    .ComFaixasParaArtObraServico(DateTime.Today.Year, 100, 200, 300)
                    .Criar());

            _gerarTituloFinanceiroArtService.Setup(x => x.GerarTituloParaGravarValorArtLegado(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(tituloFinanceiro);

            var art = service.DeferirIndeferirSubstituicaoLegado(15, ESituacaoAnaliseSubstituicaoART.DEFERIDO, string.Empty, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, art.UsuarioAprovouDeferiuSubID);
        }

        [Test]
        public void Ao_Deferir_Uma_Substituicao_Do_Sistema_Legado_A_Quantidade_De_Substituicoes_Deve_Ser_Igual_A_1()
        {
            var artBD = ArtObraServicoValida();
            var tituloFinanceiro = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComValor(_valorFaixa1ObraServico)
                .ComSaldo(_valorFaixa1ObraServico)
                .AdicionarGuia(GuiaBuilder
                    .CriarUmaGuia()
                    .ComGuiaID(10)
                    .ComCriterioCobrancaID(157)
                    .ComValor(_valorFaixa1ObraServico)
                    .ComBoleto(BoletoBuilder
                        .CriarUmNovoBoleto()
                        .ComBoletoID(10)
                        .ComValor(_valorFaixa1ObraServico)
                        .Criar())
                    .Criar())
                .Criar();
            artBD.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artBD.NumeroArtSubstituida = "14";

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            artSistemaLegadoRepository.Setup(x => x.ObterPorNumeroECpf(It.IsAny<string>(), It.IsAny<string>())).Returns(
                ArtLegadoBuilder
                    .CriarUmaNovaArtLegadoBuilder()
                    .ComSituacaoAtual(ESituacaoArtGalera.VÁLIDA)
                    .ComCpfProfissional(_usuarioLogado.CPF)
                    .Criar());


            _criterioCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(CriterioCobrancaBuilder
                    .CriarUmNovoCriterio()
                    .ComFaixasParaArtObraServico(DateTime.Today.Year, 100, 200, 300)
                    .Criar());

            _criterioCobrancaRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()))
                .Returns(CriterioCobrancaBuilder
                    .CriarUmNovoCriterio()
                    .ComFaixasParaArtObraServico(DateTime.Today.Year, 100, 200, 300)
                    .Criar());

            _gerarTituloFinanceiroArtService.Setup(x => x.GerarTituloParaGravarValorArtLegado(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(tituloFinanceiro);

            var art = service.DeferirIndeferirSubstituicaoLegado(15, ESituacaoAnaliseSubstituicaoART.DEFERIDO, string.Empty, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(1, art.NumeroSubstituicoes);
        }

        [Test]
        public void Ao_Deferir_Uma_Substituicao_Do_Sistema_Legado_O_Titulo_Financeiro_Deve_Ser_Nulo()
        {
            var artBD = ArtObraServicoValida();
            var tituloFinanceiro = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComValor(_valorFaixa1ObraServico)
                .ComSaldo(_valorFaixa1ObraServico)
                .AdicionarGuia(GuiaBuilder
                    .CriarUmaGuia()
                    .ComGuiaID(10)
                    .ComCriterioCobrancaID(157)
                    .ComValor(_valorFaixa1ObraServico)
                    .ComBoleto(BoletoBuilder
                        .CriarUmNovoBoleto()
                        .ComBoletoID(10)
                        .ComValor(_valorFaixa1ObraServico)
                        .Criar())
                    .Criar())
                .Criar();
            artBD.SituacaoValorID = ESituacaoART.AGUARDANDO_APROVAÇÃO;
            artBD.NumeroArtSubstituida = "14";

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            artSistemaLegadoRepository.Setup(x => x.ObterPorNumeroECpf(It.IsAny<string>(), It.IsAny<string>())).Returns(
                ArtLegadoBuilder
                    .CriarUmaNovaArtLegadoBuilder()
                    .ComSituacaoAtual(ESituacaoArtGalera.VÁLIDA)
                    .ComCpfProfissional(_usuarioLogado.CPF)
                    .Criar());


            _criterioCobrancaRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(CriterioCobrancaBuilder
                    .CriarUmNovoCriterio()
                    .ComFaixasParaArtObraServico(DateTime.Today.Year, 100, 200, 300)
                    .Criar());

            _criterioCobrancaRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()))
                .Returns(CriterioCobrancaBuilder
                    .CriarUmNovoCriterio()
                    .ComFaixasParaArtObraServico(DateTime.Today.Year, 100, 200, 300)
                    .Criar());

            _gerarTituloFinanceiroArtService.Setup(x => x.GerarTituloParaGravarValorArtLegado(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(tituloFinanceiro);

            var art = service.DeferirIndeferirSubstituicaoLegado(15, ESituacaoAnaliseSubstituicaoART.DEFERIDO, string.Empty, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(null, art.TituloFinanceiro);
        }
    }
}