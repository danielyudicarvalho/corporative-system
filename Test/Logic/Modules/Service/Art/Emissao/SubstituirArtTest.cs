namespace Test.Logic.Modules.Service.Art.Emissao
{
    using Builders.Art;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Art;
    using global::Domain.Logic.Entities.Receituario;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class EmissaoArtTest
    {
        [Test]
        public void Dada_Substituição_De_ART_Em_Que_O_Saldo_De_RA_Seja_Diferente_Da_Quantidade_Máxima_De_RA_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtObraServicoValida();
            art.QtdMaximaRA = 10;
            art.SaldoRA = 1;
            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(art);

            art = service.Substituir(art.ArtID, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Substituir_A_Art_E_Ja_Possuir_Uma_Art_Substituta_Com_A_Situacao_Pendente_Retornar_A_Mesma()
        {
            var artAnterior = ArtObraServicoValida();
            var artBd = ArtBuilder
                .CriarUmaNovaArt()
                .ComSituacao(ESituacaoART.PENDENTE)
                .ComArtID(20)
                .ComArtSubstituida(artAnterior)
                .ComProfissional(artAnterior.Profissional)
                .Criar();
            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>())).Returns(artBd);

            var art = service.Substituir(15, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(20, art.ArtID);
        }

        [Test]
        public void Ao_Substituir_A_Art_E_Encontrar_Uma_Art_Substituta_Com_Situacao_Diferente_De_Pendente_Retornar_Quebra_De_Regra()
        {
            var artAnterior = ArtObraServicoValida();
            var artBd = ArtBuilder
                .CriarUmaNovaArt()
                .ComSituacao(ESituacaoART.ATIVA)
                .ComArtID(20)
                .ComArtSubstituida(artAnterior)
                .ComProfissional(artAnterior.Profissional)
                .Criar();
            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>())).Returns(artBd);

            var art = service.Substituir(15, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(20, art.ArtID);
        }

        [Test]
        public void Ao_Substituir_A_Art_E_Encontrar_Uma_Art_Substituta_Mas_Nao_For_Do_Profissional_Retornar_Quebra_De_Regra()
        {
            var artAnterior = ArtObraServicoValida();
            var artBd = ArtBuilder
                .CriarUmaNovaArt()
                .ComSituacao(ESituacaoART.PENDENTE)
                .ComArtID(20)
                .ComArtSubstituida(artAnterior)
                .ComProfissional(ProfissionalSistemaBuilder.CriarUmNovoProfissional().ComPessoaID(7).Criar())
                .Criar();
            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>())).Returns(artBd);

            var art = service.Substituir(15, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(20, art.ArtID);
        }

        [Test]
        public void Ao_Substituir_A_Art_E_Nao_Encontrar_A_ART_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var art = service.Substituir(1, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Substituir_A_Art_E_A_Mesma_Nao_Estiver_Ativa_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtObraServicoValida();
            artBD.SituacaoValorID = ESituacaoART.PENDENTE;
            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.Substituir(15, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Substituir_A_Art_E_O_Profissional_Nao_Esta_Ativo_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtObraServicoValida();
            artBD.Profissional.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;
            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.Substituir(15, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Substituir_A_Art_E_O_Profissional_Nao_Possui_RNP_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtObraServicoValida();
            artBD.Profissional.RegistroNacionalProfissional = null;
            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.Substituir(15, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Substituir_A_Art_E_O_Profissional_Nao_Possui_Endereco_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtObraServicoValida();
            artBD.Profissional.Enderecos.Clear();
            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.Substituir(15, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Substituir_A_Art_E_O_Usuario_Logado_Nao_For_Dono_Da_ART_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtObraServicoValida();
            artBD.ProfissionalID = 99;
            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.Substituir(15, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Substituir_A_Art_E_Pertencer_A_Um_Bloco_De_Receitas_Ativo_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtObraServicoValida();
            artBD.BlocosReceitaAgronomica.Add(new BlocoReceitaAgronomica { SituacaoValorID = ESituacaoBlocoReceitaAgronomica.ATIVO });
            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.Substituir(15, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Substituir_A_Art_E_Ja_Possuir_Uma_Art_Substituta_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtObraServicoValida();
            artBD.ArtsSubstitutas.Add(ArtBuilder.CriarUmaNovaArt().ComSituacao(ESituacaoART.PENDENTE).Criar());
            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.Substituir(15, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Substituir_A_Art_For_Complementar_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtObraServicoValida();
            artBD.ArtComplementarID = 20;
            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.Substituir(15, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Substituir_A_Art_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ArtObraServicoValida());

            var art = service.Substituir(15, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Substituir_A_Art_A_Art_Substituta_Deve_Ficar_Pendente()
        {
            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ArtObraServicoValida());

            var art = service.Substituir(15, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoART.PENDENTE, art.SituacaoValorID);
        }

        private Art ArtObraServicoValida()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComCpfCnpj("94235276808")
                .ComEmail("email@gmail.com")
                .ComNome("Nome")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .ComEnderecoDeCorrespondecia()
                .ComTelefoneCelular()
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComDataEmissaoRG(Today.AddYears(-50))
                .ComDataNascimento(Today.AddYears(-60))
                .ComEstadoCivil(ETipoEstadoCivil.SOLTEIRO)
                .ComFatorRH(EFatorRH.POSITIVO)
                .ComMunicipioEleitoralID(1)
                .ComMunicipioNaturalidadeID(1)
                .ComNaturalidade("Naturalidade")
                .ComNomeMae("Nome mãe")
                .ComNomePai("Nome pai")
                .ComNumeroTituloEleitoral("663311781902")
                .ComOrgaoEmissorID(1)
                .ComPaisNacionalidade(EPais.Brasil)
                .ComPaisNaturalidade(EPais.Brasil)
                .ComRg("139118871")
                .ComSecaoEleitoral(048)
                .ComSexo(ETipoSexo.MASCULINO)
                .ComTipoNecessidadeEspecial(ETipoNecessidadeEspecial.NENHUMA)
                .ComTipoSanguineo(ETipoSanguineo.O)
                .ComUfRG(EUF.MS)
                .ComZonaEleitoral(123)
                .ComPessoa(pessoa)
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTipoProfissional(ETipoProfissional.Registro)
                .ComNumeroDeRegistro("123456")
                .ComPontuacao(10)
                .ComUfRegistro(EUF.MS)
                .ComRegistroNacionalProfissional("123456")
                .ComTituloSuperiorDefinitivoValido()
                .ComTituloTecnicoDefinitivoValido()
                .ComTituloQueEmiteRA()
                .ComAnuidadeDoExercicioQuitada(Today.Year, 600, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .AdicionarPessoaFisica(pessoaFisica)
                .Criar();
            var tituloProfissionalArt = TituloProfissionalArtBuilder
                .CriarUmNovoTituloProfissionalArt()
                .ComProfissionalTituloID(157)
                .ComArtID(15)
                .Criar();
            var unidadeFederativa = UnidadeFederativaBuilder
                .CriarUmaNovaUnidadeFederativa()
                .ComUf(EUF.MS.Descricao())
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipio = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(100)
                .ComNome("Município")
                .ComUnidadeFederativa(unidadeFederativa)
                .Criar();
            var enderecoContratante = EnderecoArtBuilder
                .CriarUmNovoEndereco()
                .ComNumero("123")
                .ComBairro("Bairro")
                .ComCep("79072246")
                .ComLogradouro("Logradouro")
                .ComMunicipio(municipio)
                .ComPaisID((int)EPais.Brasil)
                .Criar();
            var finalidade = FinalidadeArtBuilder
                .CriarUmaNovaFinalidadeArt()
                .ComFinalidadeArtID(159)
                .ComSituacao(ESituacaoFinalidadeArt.ATIVA)
                .ComDescricao("Finalidade")
                .Criar();
            var enderecoObraServico = EnderecoArtBuilder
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
            var obraServico = ObraServicoArtBuilder
                .CriarUmaNovaObraServico()
                .ComDataCelebracaoContrato(Today.AddDays(-10))
                .ComDataInicio(Today.AddDays(-5))
                .ComPrevisaoTermino(Today.AddDays(30))
                .ComCustoObraValorContrato(5000)
                .ComTipoProprietario(ETipoContratante.PESSOA_FÍSICA)
                .ComCpfCnpjProprietario("31868316521")
                .ComNomeProprietario("Proprietário")
                .ComFinalidade(finalidade)
                .AdicionarEndereco(enderecoObraServico)
                .Criar();
            var contratante = ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComObraServico(obraServico)
                .ComContratanteArtID(6)
                .ComArtID(10)
                .ComCpfCnpjContratante("55481011000122")
                .ComNomeContratante("Nome Contratante")
                .ComTipoContratante(ETipoContratante.PESSOA_JURÍDICA_DE_DIREITO_PRIVADO)
                .ComEndereco(enderecoContratante)
                .Criar();
            var tipoObraServico = TipoObraServicoArtBuilder
                .CriarUmNovoTipoObraServicoArt()
                .ComTipoObraServicoArtID(4)
                .ComCodigoCONFEA("1224545")
                .ComCONFEAID(5)
                .ComDescricao("Obra")
                .Criar();
            var unidadeMedida = UnidadeAtividadeArtBuilder
                .CriarUmaNovaUnidadeAtividadeArt()
                .ComCodigoCONFEA(5)
                .ComUnidadeAtividadeArtID(1)
                .Criar();
            var atividade = AtividadeArtBuilder
                .CriarUmaNovaAtividadeArt()
                .ComAtividadeArtID(2)
                .ComCodigoCONFEA(2)
                .Criar();
            var nivelOperacao = NivelOperacaoArtBuilder
                .CriarUmNovoNivelOperacaoArt()
                .ComNivelOperacaoArtID(9)
                .ComCodigoCONFEA(9)
                .Criar();
            var atividadeTecnica = AtividadeTecnicaArtBuilder
                .CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeArt(atividade)
                .ComUnidadeMedidaAtividadeArt(unidadeMedida)
                .ComTipoObraServicoArt(tipoObraServico)
                .ComNivelOperacaoArt(nivelOperacao)
                .ComQuantidade(66)
                .Criar();
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(15)
                .ComNumero("1300000000")
                .ComSituacao(ESituacaoART.ATIVA)
                .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                .ComProfissional(profissionalSistema)
                .AdicionarTituloProfissional(tituloProfissionalArt)
                .ComObservacao("Observação")
                .ComDataConclusao(Now)
                .ComDataConclusao(Now)
                .ComTipoParticipacaoTecnica(ETipoParticipacaoTecnica.INDIVIDUAL)
                .ComDecreto5296()
                .ComEntidadeClasseID(6)
                .AdicionarContratante(contratante)
                .AdicionarAtividadeTecnica(atividadeTecnica)
                .Criar();

            atividadeTecnica.Art = art;
            contratante.Art = art;
            atividadeTecnica.ArtID = art.ArtID;
            contratante.ArtID = art.ArtID;
            return art;
        }
    }
}