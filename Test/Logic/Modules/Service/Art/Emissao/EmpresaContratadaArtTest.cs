namespace Test.Logic.Modules.Service.Art.Emissao
{
    using Commons.Util;
    using System.Linq;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.Art;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.Entities.Art;
    public partial class EmissaoArtTest
    {
        [Test]
        public void Ao_Informar_A_Empresa_Contratada_E_Nao_Encontrar_A_ART_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var art = service.InformarEmpresaContratada(ArtBuilder.CriarUmaNovaArt().Criar(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_A_Empresa_Contratada_E_A_ART_Nao_For_Do_Profissional_Retornar_Quebra_De_Regra()
        {
            var artBD = ObterArtEmpresaContratadaValida();
            artBD.ProfissionalID = 8;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.InformarEmpresaContratada(ArtBuilder.CriarUmaNovaArt().Criar(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_A_Empresa_Contratada_E_A_ART_Nao_Estiver_Pendente_Retornar_Quebra_De_Regra()
        {
            var artBD = ObterArtEmpresaContratadaValida();
            artBD.SituacaoValorID = ESituacaoART.ATIVA;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.InformarEmpresaContratada(ArtBuilder.CriarUmaNovaArt().Criar(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_A_Empresa_Contratada_E_A_ART_For_De_Cargo_E_Funcao_Retornar_Quebra_De_Regra()
        {
            var artBD = ObterArtEmpresaContratadaValida();
            artBD.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.InformarEmpresaContratada(ArtBuilder.CriarUmaNovaArt().Criar(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Nao_Informar_A_Empresa_Contratada_Para_ART_MULTIPLA_MENSAL_Retornar_Quebra_De_Regra()
        {
            var artBD = ObterArtEmpresaContratadaValida();
            artBD.TipoArtValorID = ETipoArt.MULTIPLA_MENSAL;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.InformarEmpresaContratada(ArtBuilder.CriarUmaNovaArt().Criar(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_A_Empresa_Contratada_Substituicao_Do_Legado_E_Informar_Numero_Visto_Empresa_Contratada_E_Nao_Informar_Razao_Social_Retornar_Quebra_De_Regra()
        {
            var artBD = ObterArtEmpresaContratadaValida();
            artBD.SubstituicaoDoSistemaLegado = true;
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var artTela = ArtBuilder
                .CriarUmaNovaArt()
                .ComNumeroVistoEmpresaContratada("65565")
                .Criar();

            var art = service.InformarEmpresaContratada(artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_A_Empresa_Contratada_Substituicao_Do_Legado_E_Informar_Numero_Registro_EmpresaContratada_E_Nao_Informar_Razao_Social_Retornar_Quebra_De_Regra()
        {
            var artBD = ObterArtEmpresaContratadaValida();
            artBD.SubstituicaoDoSistemaLegado = true;
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var artTela = ArtBuilder
                .CriarUmaNovaArt()
                .ComNumeroRegistroEmpresaContratada("65565")
                .Criar();

            var art = service.InformarEmpresaContratada(artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_A_Empresa_Contratada_Substituicao_Do_Legado_E_Informar_Nome_Empresa_Contratada_E_Nao_Informar_Razao_Social_Retornar_Quebra_De_Regra()
        {
            var artBD = ObterArtEmpresaContratadaValida();
            artBD.SubstituicaoDoSistemaLegado = true;
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var artTela = ArtBuilder
                .CriarUmaNovaArt()
                .ComNomeEmpresaContratada("Global")
                .Criar();

            var art = service.InformarEmpresaContratada(artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_A_Empresa_Contratada_Substituicao_Do_Legado_E_Informar_CNPJ_Empresa_Contratada_E_Nao_Informar_Razao_Social_Retornar_Quebra_De_Regra()
        {
            var artBD = ObterArtEmpresaContratadaValida();
            artBD.SubstituicaoDoSistemaLegado = true;
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var artTela = ArtBuilder
                .CriarUmaNovaArt()
                .ComCnpjEmpresaContratada("37677538000145")
                .Criar();

            var art = service.InformarEmpresaContratada(artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_A_Empresa_Contratada_Substituicao_Do_Legado_E_Informar_Razao_Social_E_Nao_Informar_Numero_Do_Numero_Registro_E_Visto_Retornar_Quebra_De_Regra()
        {
            var artBD = ObterArtEmpresaContratadaValida();
            artBD.SubstituicaoDoSistemaLegado = true;
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var artTela = ArtBuilder
                .CriarUmaNovaArt()
                .ComRazaoSocialEmpresaContratada("Teste Empresa")
                .Criar();

            var art = service.InformarEmpresaContratada(artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_A_Empresa_Contratada_Substituicao_Do_Legado_E_CNPJ_Invalido_Retornar_Quebra_De_Regra()
        {
            var artBD = ObterArtEmpresaContratadaValida();
            artBD.SubstituicaoDoSistemaLegado = true;
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var artTela = ArtBuilder
                .CriarUmaNovaArt()
                .ComNumeroRegistroEmpresaContratada("66666")
                .ComRazaoSocialEmpresaContratada("Teste Empresa")
                .ComCnpjEmpresaContratada("36565")
                .Criar();

            var art = service.InformarEmpresaContratada(artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_A_Empresa_Contratada_ID_E_Nao_Fizer_Parte_Do_Quadro_Tecnico_Retornar_Quebra_De_Regra()
        {
            var artBD = ObterArtEmpresaContratadaValida();
            artBD.SubstituicaoDoSistemaLegado = true;
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var artTela = ArtBuilder
                .CriarUmaNovaArt()
                .ComEmpresaContratadaID(1)
                .Criar();

            var art = service.InformarEmpresaContratada(artTela, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Nao_Informar_A_Empresa_Contratada_Para_Art_De_Obra_E_Servico_Retornar_Sucesso()
        {
            var artBD = ObterArtEmpresaContratadaValida();
            artBD.TipoArtValorID = ETipoArt.OBRA_SERVIÇO;
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var artTela = ArtBuilder
                .CriarUmaNovaArt()
                .Criar();

            var art = service.InformarEmpresaContratada(artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(null, art.RazaoSocialEmpresaContratada);
            Assert.AreEqual(null, art.NomeEmpresaContratada);
            Assert.AreEqual(null, art.CnpjEmpresaContratada);
            Assert.AreEqual(null, art.NumeroRegistroEmpresaContratada);
            Assert.AreEqual(null, art.NumeroVistoEmpresaContratada);
        }

        [Test]
        public void Ao_Nao_Informar_A_Empresa_Contratada_ID_O_Nome_Razão_Cnpj_E_Numero_Registro_Ou_Visto_Deve_Estar_Preenchidos()
        {
            var artBD = ObterArtEmpresaContratadaValida();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var artTela = ArtBuilder
                .CriarUmaNovaArt()
                .ComEmpresaContratadaID(artBD.Profissional.Empresas.First().EmpresaPessoaID)
                .Criar();

            var art = service.InformarEmpresaContratada(artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.True(art.EmpresaContratadaID.HasValue);
            Assert.True(!string.IsNullOrEmpty(art.NomeEmpresaContratada));
            Assert.True(!string.IsNullOrEmpty(art.RazaoSocialEmpresaContratada));
            Assert.True(!string.IsNullOrEmpty(art.CnpjEmpresaContratada));
            Assert.True(!string.IsNullOrEmpty(art.NumeroVistoEmpresaContratada) || !string.IsNullOrEmpty(art.NumeroRegistroEmpresaContratada));
        }

        [Test]
        public void Ao_Nao_Informar_A_Empresa_Contratada_De_Art_De_Obra_E_Servico_O_Passo_Atual_De_Ser_Passo_2________Empresa_Contratada()
        {
            var artBD = ObterArtEmpresaContratadaValida();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var artTela = ArtBuilder
                .CriarUmaNovaArt()
                .ComEmpresaContratadaID(artBD.Profissional.Empresas.First().EmpresaPessoaID)
                .Criar();

            var art = service.InformarEmpresaContratada(artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(EPassoArtObraServico.Passo_2________Empresa_Contratada.ToInt32(), art.PassoAtual);
            Assert.AreEqual(EPassoArtObraServico.Passo_2________Empresa_Contratada.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Ao_Nao_Informar_A_Empresa_Contratada_De_Art_De_MULTIPLA_MENSAL_O_Passo_Atual_De_Ser_Passo_1________Vínculo_Contratual()
        {
            var artBD = ObterArtEmpresaContratadaValida();
            artBD.TipoArtValorID = ETipoArt.MULTIPLA_MENSAL;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var artTela = ArtBuilder
                .CriarUmaNovaArt()
                .ComEmpresaContratadaID(artBD.Profissional.Empresas.First().EmpresaPessoaID)
                .Criar();

            var art = service.InformarEmpresaContratada(artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_1________Vínculo_Contratual.ToInt32(), art.PassoAtual);
            Assert.AreEqual(EPassoArtMultiplaMensal.Passo_1________Vínculo_Contratual.Descricao(), art.PassoAtualDescricao);
        }

        [Test]
        public void Ao_Informar_A_Empresa_Contratada_Substituicao_Do_Legado_A_Razao_Social_E_Numero_Do_Numero_Registro_E_Visto_Devem_Corresponder_Ao_Que_Foi_Informado()
        {
            var artBD = ObterArtEmpresaContratadaValida();
            artBD.SubstituicaoDoSistemaLegado = true;
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var artTela = ArtBuilder
                .CriarUmaNovaArt()
                .ComRazaoSocialEmpresaContratada("Teste Empresa")
                .ComCnpjEmpresaContratada("74179391000190")
                .ComNumeroRegistroEmpresaContratada("1234")
                .Criar();

            var art = service.InformarEmpresaContratada(artTela, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(artTela.RazaoSocialEmpresaContratada, art.RazaoSocialEmpresaContratada);
            Assert.AreEqual(artTela.CnpjEmpresaContratada, art.CnpjEmpresaContratada);
            Assert.AreEqual(artTela.NumeroRegistroEmpresaContratada, art.NumeroRegistroEmpresaContratada);
        }

        private Art ObterArtEmpresaContratadaValida()
        {
            return ArtBuilder.CriarUmaNovaArt()
                .ComSituacao(ESituacaoART.PENDENTE)
                .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                .ComProfissional(ProfissionalSistemaValido())
                .Criar();
        }

    }
}
