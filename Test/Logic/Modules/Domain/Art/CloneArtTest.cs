namespace Test.Logic.Modules.Domain.Art
{
    using System.Linq;
    using NUnit.Framework;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.Entities.Art;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using Test.Logic.Builders.Art;
    using Test.Logic.Builders.Cadastro;
    using static System.DateTime;
    using Test.Logic.Builders.Cadastro.PessoaFisica;
    using Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Test.Logic.Builders.Cadastro.PessoaJuridica.EmpresaSistema;

    [TestFixture]
    public class CloneArtTest
    {
        [Test]
        public void Ao_Clonar_A_Art_Decreto5296_Deve_Corresponder_A_Art_Original()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();
            Assert.AreEqual(original.Decreto5296, clone.Decreto5296);
        }

        [Test]
        public void Ao_Clonar_A_Art_EmpresaContratadaID_Deve_Corresponder_A_Art_Original()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();
            Assert.AreEqual(original.EmpresaContratadaID, clone.EmpresaContratadaID);
        }

        [Test]
        public void Ao_Clonar_A_Art_EntidadeClasseID_Deve_Corresponder_A_Art_Original()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();
            Assert.AreEqual(original.EntidadeClasseID, clone.EntidadeClasseID);
        }

        [Test]
        public void Ao_Clonar_A_Art_Lei9307_Deve_Corresponder_A_Art_Original()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();
            Assert.AreEqual(original.Lei9307, clone.Lei9307);
        }

        [Test]
        public void Ao_Clonar_A_Art_ProfissionalID_Deve_Corresponder_A_Art_Original()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();
            Assert.AreEqual(original.ProfissionalID, clone.ProfissionalID);
        }

        [Test]
        public void Ao_Clonar_A_Art_PossuiContratosSubEmpreitada_Deve_Corresponder_A_Art_Original()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();
            Assert.AreEqual(original.PossuiContratosSubEmpreitada, clone.PossuiContratosSubEmpreitada);
        }

        [Test]
        public void Ao_Clonar_A_Art_Observacao_Deve_Corresponder_A_Art_Original()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();
            Assert.AreEqual(original.Observacao, clone.Observacao);
        }

        [Test]
        public void Ao_Clonar_A_Art_Titulos_Deve_Corresponder_A_Art_Original()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();

            foreach (var t in original.Titulos)
            {
                Assert.True(clone.Titulos.Any(x => x.ProfissionalTituloID == t.ProfissionalTituloID));
            }

        }

        [Test]
        public void Ao_Clonar_A_Art_TipoArtValorID_Deve_Corresponder_A_Art_Original()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();
            Assert.AreEqual(original.TipoArtValorID, clone.TipoArtValorID);
        }

        [Test]
        public void Ao_Clonar_A_Art_TipoParticipacaoTecnicaValorID_Deve_Corresponder_A_Art_Original()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();
            Assert.AreEqual(original.TipoParticipacaoTecnicaValorID, clone.TipoParticipacaoTecnicaValorID);
        }

        [Test]
        public void Ao_Clonar_A_Art_TipoVinculoParticipacaoTecnicaValorID_Deve_Corresponder_A_Art_Original()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();
            Assert.AreEqual(original.TipoVinculoParticipacaoTecnicaValorID, clone.TipoVinculoParticipacaoTecnicaValorID);
        }

        [Test]
        public void Ao_Clonar_A_Art_ArtVinculadaID_Deve_Corresponder_A_Art_Original()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();
            Assert.AreEqual(original.ArtVinculadaID, clone.ArtVinculadaID);
        }

        [Test]
        public void Ao_Clonar_A_Art_NumeroArtVinculada_Deve_Corresponder_A_Art_Original()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();
            Assert.AreEqual(original.NumeroArtVinculada, clone.NumeroArtVinculada);
        }

        [Test]
        public void Ao_Clonar_A_Art_CnpjEmpresaContratada_Deve_Corresponder_A_Art_Original()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();
            Assert.AreEqual(original.CnpjEmpresaContratada, clone.CnpjEmpresaContratada);
        }

        [Test]
        public void Ao_Clonar_A_Art_NumeroVistoEmpresaContratada_Deve_Corresponder_A_Art_Original()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();
            Assert.AreEqual(original.NumeroVistoEmpresaContratada, clone.NumeroVistoEmpresaContratada);
        }

        [Test]
        public void Ao_Clonar_A_Art_NumeroRegistroEmpresaContratada_Deve_Corresponder_A_Art_Original()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();
            Assert.AreEqual(original.NumeroRegistroEmpresaContratada, clone.NumeroRegistroEmpresaContratada);
        }

        [Test]
        public void Ao_Clonar_A_Art_RazaoSocialEmpresaContratada_Deve_Corresponder_A_Art_Original()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();
            Assert.AreEqual(original.RazaoSocialEmpresaContratada, clone.RazaoSocialEmpresaContratada);
        }

        [Test]
        public void Ao_Clonar_A_Art_NomeEmpresaContratada_Deve_Corresponder_A_Art_Original()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();
            Assert.AreEqual(original.NomeEmpresaContratada, clone.NomeEmpresaContratada);
        }

        [Test]
        public void Ao_Clonar_A_Art_SubstituicaoDoSistemaLegado_Deve_Corresponder_A_Art_Original()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();
            Assert.AreEqual(original.SubstituicaoDoSistemaLegado, clone.SubstituicaoDoSistemaLegado);
        }

        [Test]
        public void Ao_Clonar_A_Art_SituacaoValorID_Deve_Corresponder_A_PENDENTE()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();
            Assert.AreEqual(ESituacaoART.PENDENTE, clone.SituacaoValorID);
        }

        [Test]
        public void Ao_Clonar_A_Art_DataConclusao_Deve_Corresponder_A_null()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();
            Assert.AreEqual(null, clone.DataConclusao);
        }

        [Test]
        public void Ao_Clonar_A_Art_DataCadastro_Deve_Corresponder_A_Today()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();
            Assert.AreEqual(Today, clone.DataCadastro.Date);
        }

        [Test]
        public void Ao_Clonar_A_Art_Contratantes_Deve_Corresponder_A_Art_Original()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();

            foreach (var a in original.Contratantes)
            {
                Assert.True(clone.Contratantes.Any(x => x.ContratanteSubstituidoID == a.ContratanteArtID
                                                              && x.CpfCnpjContratante == a.CpfCnpjContratante
                                                              && x.NomeContratante == a.NomeContratante
                                                              && x.TipoContratanteValorID == a.TipoContratanteValorID
                                                              && x.EnderecoArt.Bairro == a.EnderecoArt.Bairro
                                                              && x.EnderecoArt.Cep == a.EnderecoArt.Cep
                                                              && x.EnderecoArt.Cidade == a.EnderecoArt.Cidade
                                                              && x.EnderecoArt.Complemento == a.EnderecoArt.Complemento
                                                              && x.EnderecoArt.Estado == a.EnderecoArt.Estado
                                                              && x.EnderecoArt.Logradouro == a.EnderecoArt.Logradouro
                                                              && x.EnderecoArt.MunicipioID == a.EnderecoArt.MunicipioID
                                                              && x.EnderecoArt.Numero == a.EnderecoArt.Numero
                                                              && x.EnderecoArt.PaisID == a.EnderecoArt.PaisID

                ));
            }
        }

        [Test]
        public void Ao_Clonar_A_Art_Obra_Servico_Deve_Corresponder_A_Art_Original()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();
            

            Assert.True(clone.Contratantes.Any(x=>x.ObraServicoArt != null));
        }


        [Test]
        public void Ao_Clonar_A_Art_AtividadesTecnicas_Que_Possuim_Codigo_CONFEA_Deve_Corresponder_A_Art_Original()
        {
            var original = ArtObraServicoValidaClone();
            var clone = original.Clone();

            foreach (var a in original.AtividadesTecnicas)
            {
                Assert.True(clone.AtividadesTecnicas.Any(x => x.AtividadeArtID == a.AtividadeArtID
                && x.TipoObraServicoArtID == a.TipoObraServicoArtID
                && x.TipoObraServicoComplementoArtID == a.TipoObraServicoComplementoArtID
                && x.UnidadeMedidaAtividadeArtID == a.UnidadeMedidaAtividadeArtID
                && x.CubAtividadeTipoObraServicoArtID == a.CubAtividadeTipoObraServicoArtID
                && x.NivelOperacaoArtID == a.NivelOperacaoArtID));
            }
        }

        [Test]
        public void Ao_Clonar_A_Art_AtividadesTecnicas_Que_Nao_Possuim_Codigo_CONFEA__Mas_Possuam_De_Para_Deve_Corresponder_Ao_De_X_Para()
        {
            var novaAtividade = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeArt(AtividadeArtBuilder
                    .CriarUmaNovaAtividadeArt()
                    .ComAtividadeArtID(2)
                    .ComNovaAtividadeArtID(5)
                    .Criar())
                .ComUnidadeMedidaAtividadeArt(UnidadeAtividadeArtBuilder
                    .CriarUmaNovaUnidadeAtividadeArt()
                    .ComNovaUnidadeAtividadeArtID(5)
                    .ComUnidadeAtividadeArtID(1)
                    .Criar())
                .ComTipoObraServicoArt(TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                    .ComTipoObraServicoArtID(4)
                    .ComNovoTipoObraServicoArtID(5)
                    .ComDescricao("Obra")
                    .Criar())
                .ComQuantidade(66)
                .ComArt(ArtBuilder
                    .CriarUmaNovaArt()
                    .ComArtID(4)
                    .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                    .Criar())
                .Criar();


            var original = ArtObraServicoValidaClone();

            original.AtividadesTecnicas.Clear();
            original.AtividadesTecnicas.Add(novaAtividade);

            var clone = original.Clone();

            foreach (var a in original.AtividadesTecnicas)
            {
                Assert.True(clone.AtividadesTecnicas.Any(x => x.AtividadeArtID == a.AtividadeArt.NovaAtividadeArtID
                                                              && x.TipoObraServicoArtID == a.TipoObraServicoArt.NovoTipoObraServicoArtID
                                                              && x.UnidadeMedidaAtividadeArtID == a.UnidadeMedidaAtividadeArt.NovaUnidadeAtividadeArtID
                                                              && x.CubAtividadeTipoObraServicoArtID == a.CubAtividadeTipoObraServicoArtID
                                                              && x.NivelOperacaoArtID == a.NivelOperacaoArtID));
            }
        }

        [Test]
        public void Ao_Clonar_A_Art_AtividadesTecnicas_Que_Tos_Possui_De_X_Para_Mas_Unidade_De_Menida_Nao_Tem_Nao_Deve_Ser_Clonada()
        {
            var novaAtividade = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeArt(AtividadeArtBuilder
                    .CriarUmaNovaAtividadeArt()
                    .ComAtividadeArtID(2)
                    .ComNovaAtividadeArtID(5)
                    .Criar())
                .ComUnidadeMedidaAtividadeArt(UnidadeAtividadeArtBuilder
                    .CriarUmaNovaUnidadeAtividadeArt()
                    .ComUnidadeAtividadeArtID(1)
                    .Criar())
                .ComTipoObraServicoArt(TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                    .ComTipoObraServicoArtID(4)
                    .ComNovoTipoObraServicoArtID(5)
                    .ComDescricao("Obra")
                    .Criar())
                .ComQuantidade(66)
                .ComArt(ArtBuilder
                    .CriarUmaNovaArt()
                    .ComArtID(4)
                    .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                    .Criar())
                .Criar();


            var original = ArtObraServicoValidaClone();

            original.AtividadesTecnicas.Clear();
            original.AtividadesTecnicas.Add(novaAtividade);

            var clone = original.Clone();

            Assert.False(clone.AtividadesTecnicas.Any());
        }

        [Test]
        public void Ao_Clonar_A_Art_AtividadesTecnicas_Que_Tos_Possui_De_X_Para_Mas_Ativdade_Nao_Tem_Nao_Deve_Ser_Clonada()
        {
            var novaAtividade = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeArt(AtividadeArtBuilder
                    .CriarUmaNovaAtividadeArt()
                    .ComAtividadeArtID(2)
                    .Criar())
                .ComUnidadeMedidaAtividadeArt(UnidadeAtividadeArtBuilder
                    .CriarUmaNovaUnidadeAtividadeArt()
                    .ComUnidadeAtividadeArtID(1)
                    .ComNovaUnidadeAtividadeArtID(6)
                    .Criar())
                .ComTipoObraServicoArt(TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                    .ComTipoObraServicoArtID(4)
                    .ComNovoTipoObraServicoArtID(5)
                    .ComDescricao("Obra")
                    .Criar())
                .ComQuantidade(66)
                .ComArt(ArtBuilder
                    .CriarUmaNovaArt()
                    .ComArtID(4)
                    .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                    .Criar())
                .Criar();


            var original = ArtObraServicoValidaClone();

            original.AtividadesTecnicas.Clear();
            original.AtividadesTecnicas.Add(novaAtividade);

            var clone = original.Clone();

            Assert.False(clone.AtividadesTecnicas.Any());
        }

        [Test]
        public void Ao_Clonar_A_Art_AtividadesTecnicas_Que_Tos_Nao_Possui_De_X_Para_Mas_Ativdade_E_Unidade_Sim_Nao_Deve_Ser_Clonada()
        {
            var novaAtividade = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeArt(AtividadeArtBuilder
                    .CriarUmaNovaAtividadeArt()
                    .ComAtividadeArtID(2)
                    .ComNovaAtividadeArtID(6)
                    .Criar())
                .ComUnidadeMedidaAtividadeArt(UnidadeAtividadeArtBuilder
                    .CriarUmaNovaUnidadeAtividadeArt()
                    .ComUnidadeAtividadeArtID(1)
                    .ComNovaUnidadeAtividadeArtID(6)
                    .Criar())
                .ComTipoObraServicoArt(TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                    .ComTipoObraServicoArtID(4)
                    .ComDescricao("Obra")
                    .Criar())
                .ComQuantidade(66)
                .ComArt(ArtBuilder
                    .CriarUmaNovaArt()
                    .ComArtID(4)
                    .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                    .Criar())
                .Criar();


            var original = ArtObraServicoValidaClone();

            original.AtividadesTecnicas.Clear();
            original.AtividadesTecnicas.Add(novaAtividade);

            var clone = original.Clone();

            Assert.False(clone.AtividadesTecnicas.Any());
        }

        [Test]
        public void Ao_Clonar_A_Art_AtividadesTecnicas_Que_Nao_Possuim_Codigo_CONFEA_e_De_X_Para_A_Mesma_Nao_Deve_Ser_Clonada()
        {
            var novaAtividade = AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                .ComAtividadeArt(AtividadeArtBuilder
                    .CriarUmaNovaAtividadeArt()
                    .ComAtividadeArtID(2)
                    .Criar())
                .ComUnidadeMedidaAtividadeArt(UnidadeAtividadeArtBuilder
                    .CriarUmaNovaUnidadeAtividadeArt()
                    .ComUnidadeAtividadeArtID(1)
                    .Criar())
                .ComTipoObraServicoArt(TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                    .ComTipoObraServicoArtID(4)
                    .ComDescricao("Obra")
                    .Criar())
                .ComQuantidade(66)
                .ComArt(ArtBuilder
                    .CriarUmaNovaArt()
                    .ComArtID(4)
                    .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                    .Criar())
                .Criar();


            var original = ArtObraServicoValidaClone();

            original.AtividadesTecnicas.Clear();
            original.AtividadesTecnicas.Add(novaAtividade);

            var clone = original.Clone();

            Assert.False(clone.AtividadesTecnicas.Any());
        }

        private Art ArtObraServicoValidaClone()
        {
            return
            ArtBuilder.CriarUmaNovaArt()
                .ComArtID(15)
                .ComNumero("1300000000")
                .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                .ComProfissionalID(5)
                .AdicionarTituloProfissional(TituloProfissionalArtBuilder
                    .CriarUmNovoTituloProfissionalArt()
                    .ComProfissionalTituloID(157)
                    .ComArtID(15)
                    .Criar())
                .ComObservacao("Observação")
                .ComDataConclusao(Now)
                .ComDataConclusao(Now)
                .ComTipoParticipacaoTecnica(ETipoParticipacaoTecnica.INDIVIDUAL)
                .ComDecreto5296()
                .ComEntidadeClasseID(6)
                .AdicionarContratante(ContratanteArtBuilder
                    .CriarUmNovoContratante()
                    .ComObraServico(ObraServico())
                    .ComContratanteArtID(6)
                    .ComArtID(10)
                    .ComCpfCnpjContratante("55481011000122")
                    .ComNomeContratante("Nome Contratante")
                    .ComTipoContratante(ETipoContratante.PESSOA_JURÍDICA_DE_DIREITO_PRIVADO)
                    .ComEndereco(EnderecoArtBuilder
                        .CriarUmNovoEndereco()
                        .ComNumero("123")
                        .ComBairro("Bairro")
                        .ComCep("79072246")
                        .ComLogradouro("Logradouro")
                        .ComMunicipio(MunicipioBuilder
                            .CriarUmNovoMunicipio()
                            .ComMunicipioID(100)
                            .ComNome("Município")
                            .ComUnidadeFederativa(UnidadeFederativaBuilder
                                .CriarUmaNovaUnidadeFederativa()
                                .ComUf(EUF.MS.Descricao())
                                .ComUnidadeFederativaID((int)EUF.MS)
                                .Criar())
                            .Criar())
                        .ComPaisID((int)EPais.Brasil)
                        .Criar())
                    .Criar())
                .AdicionarAtividadeTecnica(AtividadeTecnicaArtBuilder
                    .CriarUmaNovAtividadeTecnicaArt()
                    .ComAtividadeArt(AtividadeArtBuilder
                        .CriarUmaNovaAtividadeArt()
                        .ComAtividadeArtID(2)
                        .ComCodigoCONFEA(2)
                        .Criar())
                    .ComUnidadeMedidaAtividadeArt(UnidadeAtividadeArtBuilder
                        .CriarUmaNovaUnidadeAtividadeArt()
                        .ComCodigoCONFEA(5)
                        .ComUnidadeAtividadeArtID(1)
                        .Criar())
                    .ComTipoObraServicoArt(TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                        .ComTipoObraServicoArtID(4)
                        .ComCodigoCONFEA("1224545")
                        .ComCONFEAID(5)
                        .ComDescricao("Obra")
                        .Criar())
                    .ComNivelOperacaoArt(new NivelOperacaoArt { NivelOperacaoArtID = 9, CodigoCONFEA = 9 })
                    .ComQuantidade(66)
                    .ComArt(ArtBuilder
                        .CriarUmaNovaArt()
                        .ComArtID(4)
                        .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                        .Criar())
                    .Criar())
                .Criar();
        }

        private ObraServicoArt ObraServico()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(10)
                .ComCpfCnpj("94235276808")
                .ComEmail("email@gmail.com")
                .ComNome("Nome")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .ComEnderecoDeCorrespondecia()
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
                .ComPessoaID(10)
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
            var empresaContratada = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(1452)
                .ComNome("Empresa Contratada")
                .ComCnpj("02373174000125")
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .Criar();
            var art = ArtBuilder
                .CriarUmaNovaArt()
                .ComProfissional(profissionalSistema)
                .ComEmpresaContratada(empresaContratada)
                .Criar();
            var contratante = ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComArt(art)
                .Criar();
            art.Contratantes.Add(contratante);
            var finalidade = FinalidadeArtBuilder
                .CriarUmaNovaFinalidadeArt()
                .ComFinalidadeArtID(159)
                .ComSituacao(ESituacaoFinalidadeArt.ATIVA)
                .ComDescricao("Finalidade")
                .Criar();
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
            return ObraServicoArtBuilder
                .CriarUmaNovaObraServico()
                .ComDataCelebracaoContrato(Today.AddDays(-10))
                .ComDataInicio(Today.AddDays(-5))
                .ComPrevisaoTermino(Today.AddDays(30))
                .ComCustoObraValorContrato(5000)
                .ComTipoProprietario(ETipoContratante.PESSOA_FÍSICA)
                .ComCpfCnpjProprietario("31868316521")
                .ComNomeProprietario("Proprietário")
                .ComFinalidade(finalidade)
                .AdicionarEndereco(endereco)
                .ComContratante(contratante)
                .Criar();
        }


    }
}
