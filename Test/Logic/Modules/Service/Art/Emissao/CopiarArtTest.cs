namespace Test.Logic.Modules.Service.Art.Emissao
{
    using Builders.Art;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.ConstantTypes.Atendimento;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Cadastro;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class EmissaoArtTest
    {
        [Test]
        public void Dado_Copiar_ART_Em_Que_A_Mesma_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var art = service.Copiar(1, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Copiar_ART_Em_Que_A_Mesma_Não_Pertença_Ao_Profissional_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValida();
            art.ProfissionalID += 10;
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(art);

            art = service.Copiar(art.ArtID, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Copiar_ART_Em_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ArtObraServicoValida());

            var art = service.Copiar(1, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Copiar_ART_Realizado_Os_Campos_Da_Nova_ART_Devem_Corresponder_Aos_Mesmos_Da_ART_Copiada()
        {
            var art = ArtObraServicoValida();
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(art);

            var novaArt = service.Copiar(art.ArtID, _usuarioLogado);

            Assert.True(novaArt.EhValido, novaArt.ObterMensagensPorExtenso());
            Assert.AreEqual(null, novaArt.Numero);
            Assert.AreEqual(art.Decreto5296, novaArt.Decreto5296);
            Assert.AreEqual(art.EmpresaContratadaID, novaArt.EmpresaContratadaID);
            Assert.AreEqual(art.EntidadeClasseID, novaArt.EntidadeClasseID);
            Assert.AreEqual(art.Lei9307, novaArt.Lei9307);
            Assert.AreEqual(art.ProfissionalID, novaArt.ProfissionalID);
            Assert.AreEqual(art.PossuiContratosSubEmpreitada, novaArt.PossuiContratosSubEmpreitada);
            Assert.AreEqual(art.Observacao, novaArt.Observacao);
            Assert.AreEqual(art.TipoArtValorID, novaArt.TipoArtValorID);
            Assert.AreEqual(art.TipoParticipacaoTecnicaValorID, novaArt.TipoParticipacaoTecnicaValorID);
            Assert.AreEqual(art.TipoVinculoParticipacaoTecnicaValorID, novaArt.TipoVinculoParticipacaoTecnicaValorID);
            Assert.AreEqual(art.ArtVinculadaID, novaArt.ArtVinculadaID);
            Assert.AreEqual(art.NumeroArtVinculada, novaArt.NumeroArtVinculada);
            Assert.AreEqual(art.CnpjEmpresaContratada, novaArt.CnpjEmpresaContratada);
            Assert.AreEqual(art.NumeroVistoEmpresaContratada, novaArt.NumeroVistoEmpresaContratada);
            Assert.AreEqual(art.NumeroRegistroEmpresaContratada, novaArt.NumeroRegistroEmpresaContratada);
            Assert.AreEqual(art.RazaoSocialEmpresaContratada, novaArt.RazaoSocialEmpresaContratada);
            Assert.AreEqual(art.NomeEmpresaContratada, novaArt.NomeEmpresaContratada);
            Assert.AreEqual(art.CnpjEntidadeClasse, novaArt.CnpjEntidadeClasse);
            Assert.AreEqual(art.NomeEntidadeClasse, novaArt.NomeEntidadeClasse);
            Assert.AreEqual(art.RazaoSocialEntidadeClasse, novaArt.RazaoSocialEntidadeClasse);
            Assert.AreEqual(art.SubstituicaoDoSistemaLegado, novaArt.SubstituicaoDoSistemaLegado);
            Assert.AreEqual(art.Contratantes.First().NomeContratante, novaArt.Contratantes.First().NomeContratante);
            Assert.AreEqual(art.Contratantes.First().TipoContratanteValorID, novaArt.Contratantes.First().TipoContratanteValorID);
            Assert.AreEqual(art.Contratantes.First().CpfCnpjContratante, novaArt.Contratantes.First().CpfCnpjContratante);
            Assert.AreEqual(art.Contratantes.First().EnderecoArt?.Bairro, novaArt.Contratantes.First().EnderecoArt?.Bairro);
            Assert.AreEqual(art.Contratantes.First().EnderecoArt?.Cep, novaArt.Contratantes.First().EnderecoArt?.Cep);
            Assert.AreEqual(art.Contratantes.First().EnderecoArt?.Cidade, novaArt.Contratantes.First().EnderecoArt?.Cidade);
            Assert.AreEqual(art.Contratantes.First().EnderecoArt?.Complemento, novaArt.Contratantes.First().EnderecoArt?.Complemento);
            Assert.AreEqual(art.Contratantes.First().EnderecoArt?.Estado, novaArt.Contratantes.First().EnderecoArt?.Estado);
            Assert.AreEqual(art.Contratantes.First().EnderecoArt?.Logradouro, novaArt.Contratantes.First().EnderecoArt?.Logradouro);
            Assert.AreEqual(art.Contratantes.First().EnderecoArt?.MunicipioID, novaArt.Contratantes.First().EnderecoArt?.MunicipioID);
            Assert.AreEqual(art.Contratantes.First().EnderecoArt?.Numero, novaArt.Contratantes.First().EnderecoArt?.Numero);
            Assert.AreEqual(art.Contratantes.First().EnderecoArt?.PaisID, novaArt.Contratantes.First().EnderecoArt?.PaisID);
            Assert.AreEqual(art.Contratantes.First().EnderecoArt?.CoordenadaGeografica?.LatitudeSegundo, novaArt.Contratantes.First().EnderecoArt?.CoordenadaGeografica?.LatitudeSegundo);
            Assert.AreEqual(art.Contratantes.First().EnderecoArt?.CoordenadaGeografica?.LatitudeMinuto, novaArt.Contratantes.First().EnderecoArt?.CoordenadaGeografica?.LatitudeMinuto);
            Assert.AreEqual(art.Contratantes.First().EnderecoArt?.CoordenadaGeografica?.LatitudeGrau, novaArt.Contratantes.First().EnderecoArt?.CoordenadaGeografica?.LatitudeGrau);
            Assert.AreEqual(art.Contratantes.First().EnderecoArt?.CoordenadaGeografica?.TipoPosicaoGeograficaLatitudeValorID, novaArt.Contratantes.First().EnderecoArt?.CoordenadaGeografica?.TipoPosicaoGeograficaLatitudeValorID);
            Assert.AreEqual(art.Contratantes.First().EnderecoArt?.CoordenadaGeografica?.LongitudeSegundo, novaArt.Contratantes.First().EnderecoArt?.CoordenadaGeografica?.LongitudeSegundo);
            Assert.AreEqual(art.Contratantes.First().EnderecoArt?.CoordenadaGeografica?.LongitudeMinuto, novaArt.Contratantes.First().EnderecoArt?.CoordenadaGeografica?.LongitudeMinuto);
            Assert.AreEqual(art.Contratantes.First().EnderecoArt?.CoordenadaGeografica?.LongitudeGrau, novaArt.Contratantes.First().EnderecoArt?.CoordenadaGeografica?.LongitudeGrau);
            Assert.AreEqual(art.Contratantes.First().EnderecoArt?.CoordenadaGeografica?.TipoPosicaoGeograficaLongitudeValorID, novaArt.Contratantes.First().EnderecoArt?.CoordenadaGeografica?.TipoPosicaoGeograficaLongitudeValorID);
            Assert.True(art.AtividadesTecnicas.Where(x => x.AtividadePossuiDeXParaOuCodigoCONFEA()).All(a => novaArt.AtividadesTecnicas.Any(at => at.AtividadeArtID == (a.AtividadeArt.CodigoCONFEA.HasValue ? a.AtividadeArtID : a.AtividadeArt.NovaAtividadeArtID ?? 0)
                && at.TipoObraServicoArtID == a.ObterTipoObraServicoArtIDValido()
                && at.TipoObraServicoComplementoArtID == a.ObterTipoObraServicoComplementoArtIDValido()
                && at.Quantidade == a.Quantidade
                && at.UnidadeMedidaAtividadeArtID == (a.UnidadeMedidaAtividadeArt.CodigoCONFEA.HasValue ? a.UnidadeMedidaAtividadeArtID : a.UnidadeMedidaAtividadeArt.NovaUnidadeAtividadeArtID ?? 0)
                && at.CubAtividadeTipoObraServicoArtID == a.CubAtividadeTipoObraServicoArtID
                && at.NivelOperacaoArtID == a.NivelOperacaoArtID)));
        }

        [Test]
        public void Dado_Copiar_ART_Obra_Serviço_Realizado_Os_Campos_Da_Nova_ART_Devem_Corresponder_Aos_Mesmos_Da_ART_Copiada()
        {
            var art = ArtObraServicoValida();
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(art);

            var novaArt = service.Copiar(art.ArtID, _usuarioLogado);

            Assert.True(novaArt.EhValido, novaArt.ObterMensagensPorExtenso());
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.AtividadeRealizadaEscritorioProfissional, novaArt.Contratantes.First().ObraServicoArt.AtividadeRealizadaEscritorioProfissional);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.CodigoObraPublica, novaArt.Contratantes.First().ObraServicoArt.CodigoObraPublica);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.CpfCnpjProprietario, novaArt.Contratantes.First().ObraServicoArt.CpfCnpjProprietario);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.CustoObraValorContrato, novaArt.Contratantes.First().ObraServicoArt.CustoObraValorContrato);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.DataCelebracaoContrato, novaArt.Contratantes.First().ObraServicoArt.DataCelebracaoContrato);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.DataInicio, novaArt.Contratantes.First().ObraServicoArt.DataInicio);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.Finalidade, novaArt.Contratantes.First().ObraServicoArt.Finalidade);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.FinalidadeArtID, novaArt.Contratantes.First().ObraServicoArt.FinalidadeArtID);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.TipoProprietarioID, novaArt.Contratantes.First().ObraServicoArt.TipoProprietarioID);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.NomeProprietario, novaArt.Contratantes.First().ObraServicoArt.NomeProprietario);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.NumeroContrato, novaArt.Contratantes.First().ObraServicoArt.NumeroContrato);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.NumeroConvenio, novaArt.Contratantes.First().ObraServicoArt.NumeroConvenio);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.ConvenioID, novaArt.Contratantes.First().ObraServicoArt.ConvenioID);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.PrevisaoTermino, novaArt.Contratantes.First().ObraServicoArt.PrevisaoTermino);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.TipoAcaoInstitucionalValorID, novaArt.Contratantes.First().ObraServicoArt.TipoAcaoInstitucionalValorID);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.EhPericiaJudicial, novaArt.Contratantes.First().ObraServicoArt.EhPericiaJudicial);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.Enderecos.First().Bairro, novaArt.Contratantes.First().ObraServicoArt.Enderecos.First().Bairro);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.Enderecos.First().Cep, novaArt.Contratantes.First().ObraServicoArt.Enderecos.First().Cep);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.Enderecos.First().Cidade, novaArt.Contratantes.First().ObraServicoArt.Enderecos.First().Cidade);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.Enderecos.First().Complemento, novaArt.Contratantes.First().ObraServicoArt.Enderecos.First().Complemento);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.Enderecos.First().Estado, novaArt.Contratantes.First().ObraServicoArt.Enderecos.First().Estado);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.Enderecos.First().Logradouro, novaArt.Contratantes.First().ObraServicoArt.Enderecos.First().Logradouro);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.Enderecos.First().MunicipioID, novaArt.Contratantes.First().ObraServicoArt.Enderecos.First().MunicipioID);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.Enderecos.First().Numero, novaArt.Contratantes.First().ObraServicoArt.Enderecos.First().Numero);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.Enderecos.First().PaisID, novaArt.Contratantes.First().ObraServicoArt.Enderecos.First().PaisID);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.Enderecos.First().CoordenadaGeografica?.LatitudeSegundo, novaArt.Contratantes.First().ObraServicoArt.Enderecos.First().CoordenadaGeografica?.LatitudeSegundo);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.Enderecos.First().CoordenadaGeografica?.LatitudeMinuto, novaArt.Contratantes.First().ObraServicoArt.Enderecos.First().CoordenadaGeografica?.LatitudeMinuto);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.Enderecos.First().CoordenadaGeografica?.LatitudeGrau, novaArt.Contratantes.First().ObraServicoArt.Enderecos.First().CoordenadaGeografica?.LatitudeGrau);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.Enderecos.First().CoordenadaGeografica?.TipoPosicaoGeograficaLatitudeValorID, novaArt.Contratantes.First().ObraServicoArt.Enderecos.First().CoordenadaGeografica?.TipoPosicaoGeograficaLatitudeValorID);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.Enderecos.First().CoordenadaGeografica?.LongitudeSegundo, novaArt.Contratantes.First().ObraServicoArt.Enderecos.First().CoordenadaGeografica?.LongitudeSegundo);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.Enderecos.First().CoordenadaGeografica?.LongitudeMinuto, novaArt.Contratantes.First().ObraServicoArt.Enderecos.First().CoordenadaGeografica?.LongitudeMinuto);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.Enderecos.First().CoordenadaGeografica?.LongitudeGrau, novaArt.Contratantes.First().ObraServicoArt.Enderecos.First().CoordenadaGeografica?.LongitudeGrau);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArt.Enderecos.First().CoordenadaGeografica?.TipoPosicaoGeograficaLongitudeValorID, novaArt.Contratantes.First().ObraServicoArt.Enderecos.First().CoordenadaGeografica?.TipoPosicaoGeograficaLongitudeValorID);
        }

        [Test]
        public void Dado_Copiar_ART_Cargo_Função_Realizado_Os_Campos_Da_Nova_ART_Devem_Corresponder_Aos_Mesmos_Da_ART_Copiada()
        {
            var art = ArtObraServicoValida();
            art.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;
            art.Contratantes.First().ObraServicoArt = null;
            var endereco = EnderecoArtBuilder
                .CriarUmNovoEndereco()
                .ComMunicipioID(1)
                .ComBairro("bairro")
                .ComCep("79072246")
                .ComCidade("cidade")
                .ComComplemento("complemento")
                .ComEnderecoArtID(1)
                .ComEstado("estado")
                .ComLogradouro("logradouro")
                .ComNumero("123")
                .ComPaisID((int)EPais.Brasil)
                .Criar();
            art.Contratantes.First().VinculoContratual = VinculoContratualBuilder
                .CriarUmaNovaArtDeCargoFuncao()
                .ComDataInicio(Today.AddDays(-10))
                .ComDesignacaoCargoFuncao("Designação")
                .ComEnderecoArt(endereco)
                .ComPrevisaoTermino(Today.AddDays(-9))
                .ComTipoVinculo(ETipoVinculo.EMPREGADO)
                .ComUnidadeAdministrativaID(100)
                .Criar();
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(art);

            var novaArt = service.Copiar(art.ArtID, _usuarioLogado);

            Assert.True(novaArt.EhValido, novaArt.ObterMensagensPorExtenso());
            Assert.AreEqual(art.Contratantes.First().VinculoContratual.DataInicio, novaArt.Contratantes.First().VinculoContratual.DataInicio);
            Assert.AreEqual(art.Contratantes.First().VinculoContratual.DesignacaoCargoFuncao, novaArt.Contratantes.First().VinculoContratual.DesignacaoCargoFuncao);
            Assert.AreEqual(art.Contratantes.First().VinculoContratual.PrevisaoTermino, novaArt.Contratantes.First().VinculoContratual.PrevisaoTermino);
            Assert.AreEqual(art.Contratantes.First().VinculoContratual.TipoVinculoValorID, novaArt.Contratantes.First().VinculoContratual.TipoVinculoValorID);
            Assert.AreEqual(art.Contratantes.First().VinculoContratual.UnidadeAdministrativaID, novaArt.Contratantes.First().VinculoContratual.UnidadeAdministrativaID);
            Assert.AreEqual(art.Contratantes.First().VinculoContratual.EnderecoArt.Bairro, novaArt.Contratantes.First().VinculoContratual.EnderecoArt.Bairro);
            Assert.AreEqual(art.Contratantes.First().VinculoContratual.EnderecoArt.Cep, novaArt.Contratantes.First().VinculoContratual.EnderecoArt.Cep);
            Assert.AreEqual(art.Contratantes.First().VinculoContratual.EnderecoArt.Cidade, novaArt.Contratantes.First().VinculoContratual.EnderecoArt.Cidade);
            Assert.AreEqual(art.Contratantes.First().VinculoContratual.EnderecoArt.Complemento, novaArt.Contratantes.First().VinculoContratual.EnderecoArt.Complemento);
            Assert.AreEqual(art.Contratantes.First().VinculoContratual.EnderecoArt.Estado, novaArt.Contratantes.First().VinculoContratual.EnderecoArt.Estado);
            Assert.AreEqual(art.Contratantes.First().VinculoContratual.EnderecoArt.Logradouro, novaArt.Contratantes.First().VinculoContratual.EnderecoArt.Logradouro);
            Assert.AreEqual(art.Contratantes.First().VinculoContratual.EnderecoArt.MunicipioID, novaArt.Contratantes.First().VinculoContratual.EnderecoArt.MunicipioID);
            Assert.AreEqual(art.Contratantes.First().VinculoContratual.EnderecoArt.Numero, novaArt.Contratantes.First().VinculoContratual.EnderecoArt.Numero);
            Assert.AreEqual(art.Contratantes.First().VinculoContratual.EnderecoArt.PaisID, novaArt.Contratantes.First().VinculoContratual.EnderecoArt.PaisID);
            Assert.AreEqual(art.Contratantes.First().VinculoContratual.EnderecoArt.CoordenadaGeografica?.LatitudeSegundo, novaArt.Contratantes.First().VinculoContratual.EnderecoArt.CoordenadaGeografica?.LatitudeSegundo);
            Assert.AreEqual(art.Contratantes.First().VinculoContratual.EnderecoArt.CoordenadaGeografica?.LatitudeMinuto, novaArt.Contratantes.First().VinculoContratual.EnderecoArt.CoordenadaGeografica?.LatitudeMinuto);
            Assert.AreEqual(art.Contratantes.First().VinculoContratual.EnderecoArt.CoordenadaGeografica?.LatitudeGrau, novaArt.Contratantes.First().VinculoContratual.EnderecoArt.CoordenadaGeografica?.LatitudeGrau);
            Assert.AreEqual(art.Contratantes.First().VinculoContratual.EnderecoArt.CoordenadaGeografica?.TipoPosicaoGeograficaLatitudeValorID, novaArt.Contratantes.First().VinculoContratual.EnderecoArt.CoordenadaGeografica?.TipoPosicaoGeograficaLatitudeValorID);
            Assert.AreEqual(art.Contratantes.First().VinculoContratual.EnderecoArt.CoordenadaGeografica?.LongitudeSegundo, novaArt.Contratantes.First().VinculoContratual.EnderecoArt.CoordenadaGeografica?.LongitudeSegundo);
            Assert.AreEqual(art.Contratantes.First().VinculoContratual.EnderecoArt.CoordenadaGeografica?.LongitudeMinuto, novaArt.Contratantes.First().VinculoContratual.EnderecoArt.CoordenadaGeografica?.LongitudeMinuto);
            Assert.AreEqual(art.Contratantes.First().VinculoContratual.EnderecoArt.CoordenadaGeografica?.LongitudeGrau, novaArt.Contratantes.First().VinculoContratual.EnderecoArt.CoordenadaGeografica?.LongitudeGrau);
            Assert.AreEqual(art.Contratantes.First().VinculoContratual.EnderecoArt.CoordenadaGeografica?.TipoPosicaoGeograficaLongitudeValorID, novaArt.Contratantes.First().VinculoContratual.EnderecoArt.CoordenadaGeografica?.TipoPosicaoGeograficaLongitudeValorID);
        }

        [Test]
        public void Dado_Copiar_ART_Multipla_Mensal_Realizado_Os_Campos_Da_Nova_ART_Devem_Corresponder_Aos_Mesmos_Da_ART_Copiada()
        {
            var art = ArtObraServicoValida();
            art.TipoArtValorID = ETipoArt.MULTIPLA_MENSAL;
            art.Contratantes.First().ObraServicoArt = null;
            var endereco = EnderecoArtBuilder
                .CriarUmNovoEndereco()
                .ComMunicipioID(1)
                .ComBairro("bairro")
                .ComCep("79072246")
                .ComCidade("cidade")
                .ComComplemento("complemento")
                .ComEnderecoArtID(1)
                .ComEstado("estado")
                .ComLogradouro("logradouro")
                .ComNumero("123")
                .ComPaisID((int)EPais.Brasil)
                .Criar();
            art.Contratantes.First().ObraServicoArtMultiplaMensal = ObraServicoArtMultiplaMensalBuilder
                .CriarUmaNovaArtDeObraServico()
                .ComNumeroDocumento("123456")
                .ComNumeroConvenio("123456")
                .ComConvenio(new Convenio { Numero = "123456", ConvenioID = 10 })
                .ComDataInicio(Today.AddDays(-10))
                .ComPrevisaoTermino(Today.AddDays(10))
                .ComTipoAcaoInstitucional(ETipoAcaoInstitucional.MORADIA_POPULAR)
                .ComTipoDocumento(ETipoDocumento.CONTRATO)
                .ComValorContrato(_valorFaixa3ObraServico)
                .Criar();
            var quantidade = ArtQuantidadeAtividadeContratanteBuilder
                .CriarUmaNovaArtQuantidadeAtividadeContratante()
                .ComContratanteArt(art.Contratantes.First())
                .ComAtividadeTecnicaArt(art.AtividadesTecnicas.First())
                .ComQuantidade(100)
                .Criar();
            art.Contratantes.First().QuantidadeAtividades.Add(quantidade);
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(art);

            var novaArt = service.Copiar(art.ArtID, _usuarioLogado);

            Assert.True(novaArt.EhValido, novaArt.ObterMensagensPorExtenso());
            Assert.AreEqual(art.Contratantes.First().ObraServicoArtMultiplaMensal.DataInicio, novaArt.Contratantes.First().ObraServicoArtMultiplaMensal.DataInicio);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArtMultiplaMensal.NumeroConvenio, novaArt.Contratantes.First().ObraServicoArtMultiplaMensal.NumeroConvenio);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArtMultiplaMensal.ConvenioID, novaArt.Contratantes.First().ObraServicoArtMultiplaMensal.ConvenioID);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArtMultiplaMensal.NumeroDocumento, novaArt.Contratantes.First().ObraServicoArtMultiplaMensal.NumeroDocumento);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArtMultiplaMensal.PrevisaoTermino, novaArt.Contratantes.First().ObraServicoArtMultiplaMensal.PrevisaoTermino);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArtMultiplaMensal.TipoAcaoInstitucionalValorID, novaArt.Contratantes.First().ObraServicoArtMultiplaMensal.TipoAcaoInstitucionalValorID);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArtMultiplaMensal.TipoDocumentoValorID, novaArt.Contratantes.First().ObraServicoArtMultiplaMensal.TipoDocumentoValorID);
            Assert.AreEqual(art.Contratantes.First().ObraServicoArtMultiplaMensal.ValorContrato, novaArt.Contratantes.First().ObraServicoArtMultiplaMensal.ValorContrato);
        }

        [Test]
        public void Dado_Copiar_ART_Realizado_Os_Campos_Do_Profissional_Devem_Corresponder_Ao_Do_Profissional_Da_Nova_ART()
        {
            var art = ArtObraServicoValida();
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(art);

            var novaArt = service.Copiar(art.ArtID, _usuarioLogado);

            Assert.True(novaArt.EhValido, novaArt.ObterMensagensPorExtenso());
            Assert.AreEqual(art.Profissional.Cpf, novaArt.CpfProfissional);
            Assert.AreEqual(art.Profissional.Nome, novaArt.NomeProfissional);
            Assert.AreEqual(art.Profissional.RegistroNacionalProfissional, novaArt.RnpProfissional);
            Assert.AreEqual((!string.IsNullOrEmpty(art.Profissional?.NumeroRegistro) ? $"{art.Profissional.UFRegistroID.Descricao()}{art.Profissional?.NumeroRegistro}" : null), novaArt.NumeroRegistroProfissional);
            Assert.AreEqual(art.Profissional.NumeroVisto, novaArt.NumeroVistoProfissional);
            Assert.True(novaArt.Titulos.All(t => novaArt.Profissional.Titulos.Any(ti => ti.ProfissionalTituloID == t.ProfissionalTituloID)));
        }
    }
}