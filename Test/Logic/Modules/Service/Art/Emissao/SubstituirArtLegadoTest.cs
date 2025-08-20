namespace Test.Logic.Modules.Service.Art.Emissao
{
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Galera;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.Legado.Art;

    public partial class EmissaoArtTest
    {
        [Test]
        public void Ao_Substituir_Uma_Art_Do_Sistema_Legado_E_Ja_Possuir_Uma_Substituicao_No_Ecrea_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ExisteArtSubstituidaLegado(It.IsAny<string>(), It.IsAny<int>())).Returns(true);
            artSistemaLegadoRepository.Setup(x => x.ArtJaFoiSubstituida(It.IsAny<string>(), It.IsAny<string>())).Returns(false);
            
            var art = service.SubstituirArtLegado("10", _usuarioLogado);

            Assert.False(art.EhValido,art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Substituir_Uma_Art_Do_Sistema_Legado_E_Ja_Possuir_Uma_Substituicao_No_Legado_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ExisteArtSubstituidaLegado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            artSistemaLegadoRepository.Setup(x => x.ArtJaFoiSubstituida(It.IsAny<string>(), It.IsAny<string>())).Returns(true);

            var art = service.SubstituirArtLegado("10", _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Substituir_Uma_Art_Do_Sistema_Legado_E_Nao_Encontrala_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ExisteArtSubstituidaLegado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            artSistemaLegadoRepository.Setup(x => x.ArtJaFoiSubstituida(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            artSistemaLegadoRepository.Setup(x => x.ObterPorNumeroECpf(It.IsAny<string>(), It.IsAny<string>()));

            var art = service.SubstituirArtLegado("10", _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Substituir_Uma_Art_Do_Sistema_Legado_E_Nao_Estiver_Ativa_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ExisteArtSubstituidaLegado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            artSistemaLegadoRepository.Setup(x => x.ArtJaFoiSubstituida(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            artSistemaLegadoRepository.Setup(x => x.ObterPorNumeroECpf(It.IsAny<string>(), It.IsAny<string>())).Returns(ArtLegadoBuilder.CriarUmaNovaArtLegadoBuilder()
                    .ComSituacaoAtual(ESituacaoArtGalera.BAIXADA)
                    .ComCpfProfissional(_usuarioLogado.CPF)
                    .ComNumeroArt("10")
                    .Criar());

            var art = service.SubstituirArtLegado("10", _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Substituir_Uma_Art_Do_Sistema_Legado_A_Art_Nao_Pertencer_Ao_Profissional_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ExisteArtSubstituidaLegado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            artSistemaLegadoRepository.Setup(x => x.ArtJaFoiSubstituida(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            artSistemaLegadoRepository.Setup(x => x.ObterPorNumeroECpf(It.IsAny<string>(), It.IsAny<string>())).Returns(ArtLegadoBuilder.CriarUmaNovaArtLegadoBuilder()
                .ComSituacaoAtual(ESituacaoArtGalera.VÁLIDA)
                .ComCpfProfissional("36397322190")
                .ComNumeroArt("10")
                .Criar());

            var art = service.SubstituirArtLegado("10", _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Substituir_Uma_Art_Do_Sistema_Legado_A_Situacao_Da_Nova_Art_Deve_Ser_Pendente()
        {

            const string numeroArtLegado = "123456";

            profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValido());

            repository.Setup(x => x.ExisteArtSubstituidaLegado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            artSistemaLegadoRepository.Setup(x => x.ArtJaFoiSubstituida(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            artSistemaLegadoRepository.Setup(x => x.ObterPorNumeroECpf(It.IsAny<string>(), It.IsAny<string>())).Returns(ArtLegadoBuilder.CriarUmaNovaArtLegadoBuilder()
                .ComSituacaoAtual(ESituacaoArtGalera.VÁLIDA)
                .ComCpfProfissional(_usuarioLogado.CPF)
                .ComTipoArt(ETipoArtGalera.PROJETO_OBRA)
                .ComNumeroArt(numeroArtLegado)
                .Criar());

            

            var art = service.SubstituirArtLegado(numeroArtLegado, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoART.PENDENTE, art.SituacaoValorID);
        }
        
        [Test]
        public void Ao_Substituir_Uma_Art_Do_Sistema_Legado_Realizado_O_Número_Da_Art_Do_Sistema_Legado_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Informado()
        {

            const string numeroArtLegado = "123456";

            profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValido());

            repository.Setup(x => x.ExisteArtSubstituidaLegado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            artSistemaLegadoRepository.Setup(x => x.ArtJaFoiSubstituida(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            artSistemaLegadoRepository.Setup(x => x.ObterPorNumeroECpf(It.IsAny<string>(), It.IsAny<string>())).Returns(ArtLegadoBuilder.CriarUmaNovaArtLegadoBuilder()
                .ComSituacaoAtual(ESituacaoArtGalera.VÁLIDA)
                .ComCpfProfissional(_usuarioLogado.CPF)
                .ComTipoArt(ETipoArtGalera.PROJETO_OBRA)
                .ComNumeroArt(numeroArtLegado)
                .Criar());

            

            var art = service.SubstituirArtLegado(numeroArtLegado, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(numeroArtLegado, art.NumeroArtSubstituida);
        }

        [Test]
        public void Ao_Substituir_Uma_Art_Do_Sistema_Legado_O_Campo_SubstituicaoDoSistemaLegado_Deve_Ser_Verdadeiro()
        {

            const string numeroArtLegado = "123456";

            profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValido());

            repository.Setup(x => x.ExisteArtSubstituidaLegado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            artSistemaLegadoRepository.Setup(x => x.ArtJaFoiSubstituida(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            artSistemaLegadoRepository.Setup(x => x.ObterPorNumeroECpf(It.IsAny<string>(), It.IsAny<string>())).Returns(ArtLegadoBuilder.CriarUmaNovaArtLegadoBuilder()
                .ComSituacaoAtual(ESituacaoArtGalera.VÁLIDA)
                .ComCpfProfissional(_usuarioLogado.CPF)
                .ComTipoArt(ETipoArtGalera.PROJETO_OBRA)
                .ComNumeroArt(numeroArtLegado)
                .Criar());

            

            var art = service.SubstituirArtLegado(numeroArtLegado, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.SubstituicaoDoSistemaLegado);
        }

    }
}
