using Test.Logic.Builders.Cadastro.PessoaJuridica;

namespace Test.Logic.Modules.Service.Art.Emissao
{
    using Builders.Art;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Art;
    using global::Domain.Logic.Entities.Autenticacao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class EmissaoArtTest
    {
        [Test]
        public void Dado_Substituir_ART_Complementar_Em_Que_A_ART_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>()));
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Em_Que_Não_Seja_Possível_Gerar_A_Numeração_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>()));
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.ConfirmarEmissao(1, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_O_Profissional_Deve_Corresponder_Ao_Profissional_Da_ART_Substituída()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.Profissional, artComplementar.Profissional);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_A_Empresa_Contratada_Deve_Corresponder_A_Empresa_Contratada_Da_ART_Substituída()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            artComplementar.EmpresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(10)
                .Criar();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.EmpresaContratada, artComplementar.EmpresaContratada);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_A_ART_Substituída_Deve_Corresponder_A_ART_Complementar()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(artComplementar, art.ArtSubstituida);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_A_ART_Complementar_Deve_Corresponder_A_ART_Complementar_Da_ART_Substituída()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(artComplementar.ArtComplementar, art.ArtComplementar);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_Em_Que_A_ART_Complementar_Da_ART_Substituída_Não_Esteja_Ativa_A_ART_Complementar_Deve_Corresponder_A_ART_Valida()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            artComplementar.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .Criar();
            artComplementar.ArtSubstituida.FaixaPagamento = artComplementar.FaixaPagamento;
            artComplementar.ArtComplementar.SituacaoValorID = ESituacaoART.SUBSTITUÍDA;
            var novaArtComplementada = ArtComplementarValidaParaSubstituicao();
            novaArtComplementada.ArtID = 159874;
               
            repository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar).Returns(novaArtComplementada);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(novaArtComplementada, art.ArtComplementar);
        }

        [Test]
        public void Ao_Substituir_ART_Complementar_Em_Que_A_ART_Complementar_Da_ART_Substituída_E_Empresa_Contratada_Foi_Alterada_A_Substituicao_Deve_Corresponder_A_Nova()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            artComplementar.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .Criar();
            artComplementar.ArtSubstituida.FaixaPagamento = artComplementar.FaixaPagamento;
            artComplementar.ArtComplementar.SituacaoValorID = ESituacaoART.SUBSTITUÍDA;
            var novaArtComplementada = ArtComplementarValidaParaSubstituicao();
            novaArtComplementada.ArtID = 159874;
            novaArtComplementada.EmpresaContratada = EmpresaSistemaBuilder.CriarUmaNovaEmpresa()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComNome("Empresa")
                .ComPessoaID(5)
                .Criar();

            repository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar).Returns(novaArtComplementada);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(novaArtComplementada.EmpresaContratada, art.ArtComplementar.EmpresaContratada);
            Assert.AreEqual(novaArtComplementada.EmpresaContratada, art.EmpresaContratada);
        }

        [Test]
        public void Ao_Substituir_ART_Complementar_Em_Que_A_ART_Complementar_Da_ART_Substituída_E_Entidade_De_Classe_Foi_Alterada_A_Substituicao_Deve_Corresponder_A_Nova()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            artComplementar.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .Criar();
            artComplementar.ArtSubstituida.FaixaPagamento = artComplementar.FaixaPagamento;
            artComplementar.ArtComplementar.SituacaoValorID = ESituacaoART.SUBSTITUÍDA;
            var novaArtComplementada = ArtComplementarValidaParaSubstituicao();
            novaArtComplementada.ArtID = 159874;
            novaArtComplementada.EntidadeClasse = PessoaJuridicaBuilder.CriarUmaNovaPessoaJuridica()
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .ComNome("Empresa")
                .ComPessoaID(5)
                .Criar();

            repository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar).Returns(novaArtComplementada);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(novaArtComplementada.EntidadeClasse, art.ArtComplementar.EntidadeClasse);
            Assert.AreEqual(novaArtComplementada.EntidadeClasse, art.EntidadeClasse);
        }


        [Test]
        public void Ao_Substituir_ART_Complementar_Em_Que_A_ART_Complementar_Da_ART_Substituída_E_Nome_Do_Contratante_Foi_Alterada_A_Substituicao_Deve_Corresponder_A_Nova()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            artComplementar.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .Criar();
            artComplementar.ArtSubstituida.FaixaPagamento = artComplementar.FaixaPagamento;
            artComplementar.ArtComplementar.SituacaoValorID = ESituacaoART.SUBSTITUÍDA;
            var novaArtComplementada = ArtComplementarValidaParaSubstituicao();
            novaArtComplementada.ArtID = 159874;
            novaArtComplementada.Contratantes.First().NomeContratante = "José";

            repository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar).Returns(novaArtComplementada);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(novaArtComplementada.Contratantes.First().NomeContratante, art.ArtComplementar.Contratantes.First().NomeContratante);
            Assert.AreEqual(novaArtComplementada.Contratantes.First().NomeContratante, art.Contratantes.First().NomeContratante);
        }

        [Test]
        public void Ao_Substituir_ART_Complementar_Em_Que_A_ART_Complementar_Da_ART_Substituída_E_CpfCnpj_Do_Contratante_Foi_Alterada_A_Substituicao_Deve_Corresponder_A_Nova()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            artComplementar.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .Criar();
            artComplementar.ArtSubstituida.FaixaPagamento = artComplementar.FaixaPagamento;
            artComplementar.ArtComplementar.SituacaoValorID = ESituacaoART.SUBSTITUÍDA;
            var novaArtComplementada = ArtComplementarValidaParaSubstituicao();
            novaArtComplementada.ArtID = 159874;
            novaArtComplementada.Contratantes.First().CpfCnpjContratante = "27439989465";

            repository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar).Returns(novaArtComplementada);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(novaArtComplementada.Contratantes.First().CpfCnpjContratante, art.ArtComplementar.Contratantes.First().CpfCnpjContratante);
            Assert.AreEqual(novaArtComplementada.Contratantes.First().CpfCnpjContratante, art.Contratantes.First().CpfCnpjContratante);
        }


        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_O_Número_Do_Contrato_Deve_Corresponder_Ao_Informado_Pelo_Profissional()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            var artTela = ArtComplementarTela();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(artTela.Contratantes.First().ObraServicoArt.NumeroContrato, art.Contratantes.First().ObraServicoArt.NumeroContrato);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_O_Custo_Da_Obra_Deve_Corresponder_Ao_Informado_Pelo_Profissional()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            var artTela = ArtComplementarTela();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(artTela.Contratantes.First().ObraServicoArt.CustoObraValorContrato, art.Contratantes.First().ObraServicoArt.CustoObraValorContrato);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_A_Data_Da_Celebração_Do_Contrato_Deve_Corresponder_Ao_Informado_Pelo_Profissional()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            var artTela = ArtComplementarTela();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(artTela.Contratantes.First().ObraServicoArt.DataCelebracaoContrato, art.Contratantes.First().ObraServicoArt.DataCelebracaoContrato);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_A_Data_De_Início_Deve_Corresponder_Ao_Informado_Pelo_Profissional()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            var artTela = ArtComplementarTela();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(artTela.Contratantes.First().ObraServicoArt.DataInicio, art.Contratantes.First().ObraServicoArt.DataInicio);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_A_Data_De_Previsão_De_Término_Deve_Corresponder_Ao_Informado_Pelo_Profissional()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            var artTela = ArtComplementarTela();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(artTela.Contratantes.First().ObraServicoArt.PrevisaoTermino, art.Contratantes.First().ObraServicoArt.PrevisaoTermino);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_As_Atividades_Técnicas_Devem_Corresponder_As_Informadas_Pelo_Profissional()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            artComplementar.ArtSubstituida = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .Criar();
            artComplementar.ArtSubstituida.FaixaPagamento = artComplementar.FaixaPagamento;
            var artTela = ArtComplementarTela();
            var grupoArtPai = GrupoArtBuilder
                .CriarUmNovoGrupoArt()
                .ComGrupoArtID(1055)
                .ComArea(EAreaInstancia.Câmara_Especializada_de_Agronomia)
                .ComDescricao("Grupo ART Pai")
                .ComNumeroDecisao("1234567")
                .ComSituacao(ESituacaoGrupoArt.ATIVO)
                .Criar();
            var grupoArt = GrupoArtBuilder
                .CriarUmNovoGrupoArt()
                .ComGrupoArtID(105)
                .ComArea(EAreaInstancia.Câmara_Especializada_de_Agronomia)
                .ComDescricao("Grupo ART")
                .ComNumeroDecisao("123456")
                .ComSituacao(ESituacaoGrupoArt.ATIVO)
                .ComGrupoArtPai(grupoArtPai)
                .Criar();
            var tipoObraServicoArt = TipoObraServicoArtBuilder
                .CriarUmNovoTipoObraServicoArt()
                .ComTipoObraServicoArtID(10)
                .ComDescricao("Tipo Obra/Serviço ART")
                .ComArea(EAreaInstancia.Câmara_Especializada_de_Agronomia)
                .ComGrupoArt(grupoArt)
                .ComSituacao(ESituacaoTipoObraServicoArt.ATIVO)
                .ComCodigoCONFEA("1")
                .ComCONFEAID(10)
                .Criar();
            var atividadeArt = AtividadeArtBuilder
                .CriarUmaNovaAtividadeArt()
                .ComAtividadeArtID(10)
                .ComDescricao("Atividade ART")
                .ComGrupoAtividadeArtID(EGrupoAtividadeArt.Atividade_01)
                .ComCodigoCONFEA(1)
                .Criar();
            var unidadeMedidaAtividadeArt = UnidadeAtividadeArtBuilder
                .CriarUmaNovaUnidadeAtividadeArt()
                .ComDescricao("Unidade Medida Atividade ART")
                .ComUnidadeAtividadeArtID(1055)
                .ComCodigoCONFEA(1)
                .Criar();
            var nivelOperacaoART = NivelOperacaoArtBuilder
                .CriarUmNovoNivelOperacaoArt()
                .ComDescricao("Nível")
                .ComNivelOperacaoArtID(159)
                .ComCodigoCONFEA(1)
                .Criar();
            var atividadeTecnica = AtividadeTecnicaArtBuilder
                .CriarUmaNovAtividadeTecnicaArt()
                .ComArt(artTela)
                .ComAtividadeArtID(atividadeArt.AtividadeArtID)
                .ComTipoObraServicoArtID(tipoObraServicoArt.TipoObraServicoArtID)
                .ComUnidadeMedidaAtividadeArtID(unidadeMedidaAtividadeArt.UnidadeAtividadeArtID)
                .ComNivelOperacaoArtID(nivelOperacaoART.NivelOperacaoArtID)
                .ComQuantidade(100)
                .Criar();
            artTela.AtividadesTecnicas.Add(atividadeTecnica);
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            tipoObraServicoArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tipoObraServicoArt);
            atividadeArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(atividadeArt);
            nivelOperacaoArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(nivelOperacaoART);
            unidadeAtividadeArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(unidadeMedidaAtividadeArt);

            var art = service.SubstituirArtComplementar(artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(artTela.AtividadesTecnicas.Count, art.AtividadesTecnicas.Count);
            Assert.True(artTela.AtividadesTecnicas.All(atividadeTela => art.AtividadesTecnicas.Any(atividade => atividade.GetHashCode(atividadeTela))));
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_O_Campo_CPFProfissional_Deve_Corresponder_Ao_CPF_Do_Profissional()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.Profissional.Cpf, art.CpfProfissional);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_O_Campo_NomeProfissional_Deve_Corresponder_Ao_Nome_Do_Profissional()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.Profissional.Nome, art.NomeProfissional);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_O_Campo_RnpProfissional_Deve_Corresponder_Ao_Rnp_Do_Profissional()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.Profissional.RegistroNacionalProfissional, art.RnpProfissional);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_O_Campo_NumeroRegistroProfissional_Deve_Corresponder_Ao_Número_Do_Registro_Do_Profissional()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual($"{art.Profissional.UFRegistroID.Descricao()}{art.Profissional.NumeroRegistro}", art.NumeroRegistroProfissional);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_O_Campo_NumeroVistoProfissional_Deve_Corresponder_Ao_Número_Do_Visto_Do_Profissional()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.Profissional.NumeroVisto, art.NumeroVistoProfissional);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_Em_Que_A_ART_Possua_Entidade_De_Classe_O_Campo_CnpjEntidadeClasse_Deve_Corresponder_Ao_CNPJ_Da_Entidade_De_Classe()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            artComplementar.EntidadeClasse = EntidadeClasseBuilder
                .CriarUmaNovaEntidadeClass()
                .ComCnpj("57647614000187")
                .ComRazaoSocial("Razão Social")
                .Criar();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.EntidadeClasse.CpfCnpj, art.CnpjEntidadeClasse);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_Em_Que_A_ART_Possua_Entidade_De_Classe_O_Campo_RazaoSocialEntidadeClasse_Deve_Corresponder_A_Razão_Social_Da_Entidade_De_Classe()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            artComplementar.EntidadeClasse = EntidadeClasseBuilder
                .CriarUmaNovaEntidadeClass()
                .ComCnpj("57647614000187")
                .ComRazaoSocial("Razão Social")
                .Criar();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.EntidadeClasse.RazaoSocial, art.RazaoSocialEntidadeClasse);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_Em_Que_A_ART_Possua_Entidade_De_Classe_O_Campo_NomeEntidadeClasse_Deve_Corresponder_Ao_Nome_Da_Entidade_De_Classe()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            artComplementar.EntidadeClasse = EntidadeClasseBuilder
                .CriarUmaNovaEntidadeClass()
                .ComCnpj("57647614000187")
                .ComRazaoSocial("Razão Social")
                .ComNome("Nome")
                .Criar();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.EntidadeClasse.Nome, art.NomeEntidadeClasse);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_Em_Que_A_ART_Possua_Entidade_De_Classe_O_Campo_CnpjEmpresaContratada_Deve_Corresponder_Ao_CNPJ_Da_Empresa_Contratada()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            artComplementar.EmpresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(10)
                .ComCnpj("57647614000187")
                .ComRazaoSocial("Razão Social")
                .Criar();
            artComplementar.EmpresaContratadaID = artComplementar.EmpresaContratada.PessoaID;
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComEmpresaSistema(artComplementar.EmpresaContratada)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            artComplementar.Profissional.Empresas.Add(quadroTecnico);
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.EmpresaContratada.CpfCnpj, art.CnpjEmpresaContratada);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_Em_Que_A_ART_Possua_Entidade_De_Classe_O_Campo_RazaoSocialEmpresaContratada_Deve_Corresponder_A_Razão_Social_Da_Empresa_Contratada()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            artComplementar.EmpresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(10)
                .ComCnpj("57647614000187")
                .ComRazaoSocial("Razão Social")
                .Criar();
            artComplementar.EmpresaContratadaID = artComplementar.EmpresaContratada.PessoaID;
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComEmpresaSistema(artComplementar.EmpresaContratada)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            artComplementar.Profissional.Empresas.Add(quadroTecnico);
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.EmpresaContratada.RazaoSocial, art.RazaoSocialEmpresaContratada);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_Em_Que_A_ART_Possua_Entidade_De_Classe_O_Campo_NomeEmpresaContratada_Deve_Corresponder_Ao_Nome_Da_Empresa_Contratada()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            artComplementar.EmpresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(10)
                .ComCnpj("57647614000187")
                .ComRazaoSocial("Razão Social")
                .ComNome("Nome")
                .Criar();
            artComplementar.EmpresaContratadaID = artComplementar.EmpresaContratada.PessoaID;
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComEmpresaSistema(artComplementar.EmpresaContratada)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            artComplementar.Profissional.Empresas.Add(quadroTecnico);
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.EmpresaContratada.RazaoSocial, art.RazaoSocialEmpresaContratada);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_Em_Que_A_ART_Possua_Entidade_De_Classe_O_Campo_NumeroRegistroEmpresaContratada_Deve_Corresponder_Ao_Número_Do_Registro_Da_Empresa_Contratada()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            artComplementar.EmpresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(10)
                .ComCnpj("57647614000187")
                .ComRazaoSocial("Razão Social")
                .ComNumeroRegistro("159632")
                .Criar();
            artComplementar.EmpresaContratadaID = artComplementar.EmpresaContratada.PessoaID;
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComEmpresaSistema(artComplementar.EmpresaContratada)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            artComplementar.Profissional.Empresas.Add(quadroTecnico);
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.EmpresaContratada.NumeroRegistro, art.NumeroRegistroEmpresaContratada);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_Em_Que_A_ART_Possua_Entidade_De_Classe_O_Campo_NumeroVistoEmpresaContratada_Deve_Corresponder_Ao_Número_Do_Visto_Da_Empresa_Contratada()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            artComplementar.EmpresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(10)
                .ComCnpj("57647614000187")
                .ComRazaoSocial("Razão Social")
                .ComNumeroVisto("156876566")
                .Criar();
            artComplementar.EmpresaContratadaID = artComplementar.EmpresaContratada.PessoaID;
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComEmpresaSistema(artComplementar.EmpresaContratada)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            artComplementar.Profissional.Empresas.Add(quadroTecnico);
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(art.EmpresaContratada.NumeroVisto, art.NumeroVistoEmpresaContratada);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_Em_Que_A_ART_Não_Precise_Ser_Analisada_O_Número_De_Substituições_Da_ART_Deve_Ser_1()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(1, art.NumeroSubstituicoes);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_Em_Que_A_ART_Não_Precise_Ser_Analisada_A_Situação_Da_ART_Substituída_Deve_Ser_Substituída()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoART.SUBSTITUÍDA, art.ArtSubstituida.SituacaoValorID);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_Em_Que_A_ART_Não_Precise_Ser_Analisada_E_Não_Tenha_Gerado_Financeiro_A_Situação_Da_ART_Deve_Ser_Ativa()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoART.ATIVA, art.SituacaoValorID);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_Em_Que_A_Substituição_Da_ART_Precise_Ser_Analisada_A_Geração_Da_Análise_Da_Substituição_Deve_Ser_Executada()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            artComplementar.NumeroSubstituicoes = 1;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _artSubstituicaoService.Setup(_ => _.GerarAnaliseDeSubstituicao(It.IsAny<Art>(), It.IsAny<UsuarioLogado>()));

            var art = service.SubstituirArtComplementar(ArtComplementarTela(), _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            _artSubstituicaoService.Verify(_ => _.GerarAnaliseDeSubstituicao(It.IsAny<Art>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_Em_Que_A_Substituição_Da_ART_Precise_Gerar_Financeiro_A_Geração_Do_Título_Financeiro_Deve_Ser_Executada()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            artComplementar.FaixaPagamento = 0;
            var artTela = ArtComplementarTela();
            artTela.Observacao = "Teste Teste Teste 123";
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _gerarTituloFinanceiroArtService.Setup(_ => _.GerarTitulo(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(artComplementar);

            var art = service.SubstituirArtComplementar(artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            _gerarTituloFinanceiroArtService.Verify(_ => _.GerarTitulo(It.IsAny<Art>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_Em_Que_A_Substituição_Da_ART_Precise_Gerar_Financeiro_E_O_Título_Possua_Saldo_A_Situação_Da_ART_Deve_Ser_Concluída()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            artComplementar = ArtValidaParaConfirmarEmissaoComTituloFinanceiro(artComplementar, true);
            artComplementar.FaixaPagamento = 0;
            var artTela = ArtComplementarTela();
            artTela.Observacao = "Teste Teste Teste 123";
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _gerarTituloFinanceiroArtService.Setup(_ => _.GerarTitulo(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(artComplementar);

            var art = service.SubstituirArtComplementar(artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoART.CONCLUÍDA, art.SituacaoValorID);
        }

        [Test]
        public void Dado_Substituir_ART_Complementar_Realizado_Em_Que_A_Substituição_Da_ART_Precise_Gerar_Financeiro_E_O_Título_Possua_Saldo_A_Faixa_De_Pagamento_Da_ART_Deve_Estar_Preenchida()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            artComplementar = ArtValidaParaConfirmarEmissaoComTituloFinanceiro(artComplementar, true);
            artComplementar.FaixaPagamento = 0;
            var artTela = ArtComplementarTela();
            artTela.Observacao = "Teste Teste Teste 123";
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(artComplementar);
            _numeroArtRaRepository.Setup(_ => _.GerarNumero(It.IsAny<int>(), It.IsAny<int>())).Returns(_numeroARTGeracao);
            referenciaCalculoCubRepository.Setup(_ => _.ObterUltimaReferenciaAtiva()).Returns(ReferenciaCalculoCub());
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _criterioCobrancaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CriterioCobrancaObraServico());
            _gerarTituloFinanceiroArtService.Setup(_ => _.GerarTitulo(It.IsAny<Art>(), It.IsAny<UsuarioLogado>())).Returns(artComplementar);

            var art = service.SubstituirArtComplementar(artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.FaixaPagamento.HasValue);
        }

        private Art ArtComplementarTela()
        {
            var artComplementar = ArtComplementarValidaParaSubstituicao();
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComObservacao(artComplementar.Observacao)
                .AdicionarContratante(artComplementar.Contratantes.First())
                .Criar();

            art.Contratantes.First().Art = art;
            return art;
        }
        private Art ArtComplementarValidaParaSubstituicao()
        {
            var obraServicoArt = ObraServicoArtBuilder
                .CriarUmaNovaObraServico()
                .ComNumeroContrato("123456")
                .ComCustoObraValorContrato(1000)
                .ComDataCelebracaoContrato(Today.AddDays(-10))
                .ComDataInicio(Today.AddDays(-9))
                .ComPrevisaoTermino(Today)
                .Criar();
            var contratante = ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComContratanteArtID(159)
                .ComObraServico(obraServicoArt)
                .Criar();
            obraServicoArt.ContratanteArt = contratante;
            var dataConclusao = Today.AddDays(-10);
            var artComplementada = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComSituacao(ESituacaoART.ATIVA)
                .ComProfissional(ProfissionalSistemaValido())
                .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                .ComDataConclusao(dataConclusao)
                .ComFaixaPagamento(1)
                .ComObservacao("Observação")
                .AdicionarContratante(contratante)
                .Criar();
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(artComplementada.ArtID + 10)
                .ComFaixaPagamento(artComplementada.FaixaPagamento ?? 1)
                .ComArtComplementar(artComplementada)
                .ComSituacao(ESituacaoART.ATIVA)
                .ComProfissional(artComplementada.Profissional)
                .ComObservacao(artComplementada.Observacao)
                .AdicionarContratante(contratante)
                .ComTipoArt(artComplementada.TipoArtValorID)
                .ComDataConclusao(dataConclusao.AddDays(2))
                .Criar();

            contratante.Art = art;
            return art;
        }
    }
}