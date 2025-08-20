using Commons.Util;

namespace Test.Logic.Modules.Service.Art.Emissao
{
    using System.Linq;
    using System;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.Art;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.Entities.Receituario;
    using global::Domain.Logic.Entities.Art;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using Test.Logic.Builders.Financeiro;
    public partial class EmissaoArtTest
    {
        [Test]
        public void Ao_Complementar_A_Art_E_Nao_Encontrar_A_ART_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var art = service.Complementar(1, ArtBuilder.CriarUmaNovaArt().Criar(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Complementar_A_Art_E_A_Mesma_Nao_Estiver_Ativa_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtObraServicoValida();
            artBD.SituacaoValorID = ESituacaoART.PENDENTE;
            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);
            var art = service.Complementar(15, ArtBuilder.CriarUmaNovaArt().Criar(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Complementar_A_Art_E_O_Profissional_Nao_Possui_RNP_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtObraServicoValida();
            artBD.Profissional.RegistroNacionalProfissional = null;
            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.Complementar(15, ArtBuilder.CriarUmaNovaArt().Criar(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Complementar_A_Art_E_O_Profissional_Nao_Possui_Endereco_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtObraServicoValida();
            artBD.Profissional.Enderecos.Clear();
            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.Complementar(15, ArtBuilder.CriarUmaNovaArt().Criar(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Complementar_A_Art_E_O_Usuario_Logado_Nao_For_Dono_Da_ART_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtObraServicoValida();
            artBD.ProfissionalID = 99;
            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.Complementar(15, ArtBuilder.CriarUmaNovaArt().Criar(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Complementar_A_Art_E_Pertencer_A_Um_Bloco_De_Receitas_Ativo_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtObraServicoValida();
            artBD.BlocosReceitaAgronomica.Add(new BlocoReceitaAgronomica { SituacaoValorID = ESituacaoBlocoReceitaAgronomica.ATIVO });
            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.Complementar(15, ArtBuilder.CriarUmaNovaArt().Criar(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Complementar_A_Art_E_A_Mesma_Nao_For_Do_Tipo_Obra_Servico_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtObraServicoValida();
            artBD.TipoArtValorID = ETipoArt.CARGO__FUNÇÃO;

            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.Complementar(15, ArtBuilder.CriarUmaNovaArt().Criar(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Complementar_A_Art_E_Ja_Possuir_Uma_Art_Substituta_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtObraServicoValida();
            artBD.ArtsSubstitutas.Add(ArtBuilder.CriarUmaNovaArt().ComSituacao(ESituacaoART.PENDENTE).Criar());
            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.Complementar(15, ArtBuilder.CriarUmaNovaArt().Criar(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Complementar_A_Art_For_Complementar_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtObraServicoValida();
            artBD.ArtComplementarID = 20;
            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var art = service.Complementar(15, ArtBuilder.CriarUmaNovaArt().Criar(), _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Complementar_A_Art_E_Nao_Informar_As_Datas_Do_Contrato_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtObraServicoValida();

            foreach (var contratante in artBD.Contratantes)
            {
                contratante.ObraServicoArt.DataInicio = DateTime.MaxValue;
                contratante.ObraServicoArt.DataCelebracaoContrato = DateTime.MinValue;
                contratante.ObraServicoArt.PrevisaoTermino = DateTime.MinValue;
            }

            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var artView = ArtBuilder.CriarUmaNovaArt()
                .AdicionarContratante(ContratanteArtBuilder
                    .CriarUmNovoContratante()
                    .ComObraServico(ObraServicoArtBuilder
                        .CriarUmaNovaObraServico()
                        .Criar())
                    .Criar())
                .Criar();

            var art = service.Complementar(15, artView, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Complementar_A_Art_E_A_Data_De_Inicio_Do_Contrato_For_Menor_Que_A_Data_Da_Celebracao_Do_Contratao_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtObraServicoValida();

            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var artView = ArtBuilder.CriarUmaNovaArt()
                .AdicionarContratante(ContratanteArtBuilder
                    .CriarUmNovoContratante()
                    .ComObraServico(ObraServicoArtBuilder
                        .CriarUmaNovaObraServico()
                        .ComDataInicio(DateTime.Today.AddYears(-1))
                        .ComDataCelebracaoContrato(DateTime.Today)
                        .Criar())
                    .Criar())
                .Criar();

            var art = service.Complementar(15, artView, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Complementar_A_Art_E_A_Data_De_Inicio_Do_Contrato_For_Maior_Que_A_Data_De_Termino_Do_Contratao_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtObraServicoValida();

            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var artView = ArtBuilder.CriarUmaNovaArt()
                .AdicionarContratante(ContratanteArtBuilder
                    .CriarUmNovoContratante()
                    .ComObraServico(ObraServicoArtBuilder
                        .CriarUmaNovaObraServico()
                        .ComDataInicio(DateTime.Today)
                        .ComDataCelebracaoContrato(DateTime.Today)
                        .ComPrevisaoTermino(DateTime.Today.AddYears(-1))
                        .Criar())
                    .Criar())
                .Criar();

            var art = service.Complementar(15, artView, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Complementar_A_Art_E_A_Data_De_Previsao_De_Termino_Do_Contrato_For_Menor_Que_A_Data_De_Conclusao_Retornar_Quebra_De_Regra()
        {
            var artBD = ArtObraServicoValida();

            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);

            var artView = ArtBuilder.CriarUmaNovaArt()
                .AdicionarContratante(ContratanteArtBuilder
                    .CriarUmNovoContratante()
                    .ComObraServico(ObraServicoArtBuilder
                        .CriarUmaNovaObraServico()
                        .ComDataInicio(DateTime.Today.AddYears(-2))
                        .ComDataCelebracaoContrato(DateTime.Today.AddYears(-3))
                        .ComPrevisaoTermino(DateTime.Today.AddYears(-1))
                        .Criar())
                    .Criar())
                .Criar();

            var art = service.Complementar(15, artView, _usuarioLogado);

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Complementar_A_Art_E_Nao_For_Possivel_Gerar_O_Numero()
        {
            var artBD = ArtObraServicoValida();

            repository.Setup(x => x.ObterArtSubstituta(It.IsAny<int>()));
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);
            _numeroArtRaRepository.Setup(x => x.GerarNumero(It.IsAny<int>(), It.IsAny<int>()));

            var artView = ArtBuilder.CriarUmaNovaArt()
                .AdicionarContratante(ContratanteArtBuilder
                    .CriarUmNovoContratante()
                    .ComObraServico(ObraServicoArtBuilder
                        .CriarUmaNovaObraServico()
                        .ComDataInicio(DateTime.Today)
                        .ComDataCelebracaoContrato(DateTime.Today)
                        .ComPrevisaoTermino(DateTime.Today.AddYears(20))
                        .Criar())
                    .Criar())
                .Criar();

            var art = service.Complementar(15, artView, _usuarioLogado);
            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Complementar_A_Art_O_Campo_ArtComplementarID_Deve_Corresponder_A_Art_Complementada()
        {
            var artBD = ArtObraServicoValida();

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

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);
            _numeroArtRaRepository.Setup(x => x.GerarNumero(It.IsAny<int>(), It.IsAny<int>()))
                .Returns($"13{DateTime.Today.Year}0001");

            var artView = ArtBuilder.CriarUmaNovaArt()
                .AdicionarContratante(ContratanteArtBuilder
                    .CriarUmNovoContratante()
                    .ComObraServico(ObraServicoArtBuilder
                        .CriarUmaNovaObraServico()
                        .ComDataInicio(DateTime.Today)
                        .ComDataCelebracaoContrato(DateTime.Today)
                        .ComPrevisaoTermino(DateTime.Today.AddYears(20))
                        .ComCustoObraValorContrato(artBD.Contratantes.First().ObraServicoArt.CustoObraValorContrato)
                        .Criar())
                    .Criar())
                .ComObservacao(artBD.Observacao)
                .Criar();

            var art = service.Complementar(15, artView, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(artBD.ArtID, art.ArtComplementarID);
        }


        [Test]
        public void Ao_Complementar_A_Art_A_Mesma_Nao_Deve_Possuir_O_Campo_Finalidade_Preenchido()
        {
            var artBD = ArtObraServicoValida();
            artBD.Contratantes.First().ObraServicoArt.FinalidadeArtID = EFinalidadeArt.Outro.ToInt16();
            artBD.Contratantes.First().ObraServicoArt.Finalidade = "Teste teste teste";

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

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);
            _numeroArtRaRepository.Setup(x => x.GerarNumero(It.IsAny<int>(), It.IsAny<int>()))
                .Returns($"13{DateTime.Today.Year}0001");

            var artView = ArtBuilder.CriarUmaNovaArt()
                .AdicionarContratante(ContratanteArtBuilder
                    .CriarUmNovoContratante()
                    .ComObraServico(ObraServicoArtBuilder
                        .CriarUmaNovaObraServico()
                        .ComDataInicio(DateTime.Today)
                        .ComDataCelebracaoContrato(DateTime.Today)
                        .ComPrevisaoTermino(DateTime.Today.AddYears(20))
                        .ComCustoObraValorContrato(artBD.Contratantes.First().ObraServicoArt.CustoObraValorContrato)
                        .Criar())
                    .Criar())
                .ComObservacao(artBD.Observacao)
                .Criar();

            var art = service.Complementar(15, artView, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(null, art.Contratantes.First().ObraServicoArt.FinalidadeArtID);
            Assert.AreEqual(null, art.Contratantes.First().ObraServicoArt.Finalidade);
        }


        [Test]
        public void Ao_Complementar_E_Nao_Mudar_A_Observação_Ou_Atividade_Ou_Valor_Do_Contrato_A_Situacao_Da_Mesma_Deve_Ser_Ativa()
        {
            var artBD = ArtObraServicoValida();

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

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);
            _numeroArtRaRepository.Setup(x => x.GerarNumero(It.IsAny<int>(), It.IsAny<int>()))
                .Returns($"13{DateTime.Today.Year}0001");

            var artView = ArtBuilder.CriarUmaNovaArt()
                .AdicionarContratante(ContratanteArtBuilder
                    .CriarUmNovoContratante()
                    .ComObraServico(ObraServicoArtBuilder
                        .CriarUmaNovaObraServico()
                        .ComDataInicio(DateTime.Today)
                        .ComDataCelebracaoContrato(DateTime.Today)
                        .ComPrevisaoTermino(DateTime.Today.AddYears(20))
                        .ComCustoObraValorContrato(artBD.Contratantes.First().ObraServicoArt.CustoObraValorContrato)
                        .Criar())
                    .Criar())
                .ComObservacao(artBD.Observacao)
                .Criar();

            var art = service.Complementar(15, artView, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoART.ATIVA, art.SituacaoValorID);
        }

        [Test]
        public void Ao_Complementar_E_Mudar_A_Observação_Deve_Gear_Financeiro_E_A_Situacao_Da_Mesma_Deve_Ser_Concluida()
        {
            var artBD = ArtObraServicoValida();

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

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);
            _numeroArtRaRepository.Setup(x => x.GerarNumero(It.IsAny<int>(), It.IsAny<int>()))
                .Returns($"13{DateTime.Today.Year}0001");

            var artView = ArtBuilder.CriarUmaNovaArt()
                .AdicionarContratante(ContratanteArtBuilder
                    .CriarUmNovoContratante()
                    .ComObraServico(ObraServicoArtBuilder
                        .CriarUmaNovaObraServico()
                        .ComDataInicio(DateTime.Today)
                        .ComDataCelebracaoContrato(DateTime.Today)
                        .ComPrevisaoTermino(DateTime.Today.AddYears(20))
                        .ComCustoObraValorContrato(artBD.Contratantes.First().ObraServicoArt.CustoObraValorContrato)
                        .Criar())
                    .Criar())
                .ComObservacao("TESTE")
                .Criar();


            _gerarTituloFinanceiroArtService.Setup(x => x.GerarTitulo(It.IsAny<Art>(), It.IsAny<UsuarioLogado>()))
                .Returns(ArtValidaParaConfirmarEmissaoComTituloFinanceiro(ArtBuilder.CriarUmaNovaArt()
                    .ComProfissional(artBD.Profissional)
                    .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                    .AdicionarContratante(ContratanteArtBuilder
                        .CriarUmNovoContratante()
                        .ComObraServico(ObraServicoArtBuilder
                            .CriarUmaNovaObraServico()
                            .ComDataInicio(DateTime.Today)
                            .ComDataCelebracaoContrato(DateTime.Today)
                            .ComPrevisaoTermino(DateTime.Today.AddYears(20))
                            .ComCustoObraValorContrato(artBD.Contratantes.First().ObraServicoArt.CustoObraValorContrato)
                            .Criar())
                        .Criar())
                    .ComObservacao("TESTE")
                    .Criar(), true));

            var art = service.Complementar(15, artView, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoART.CONCLUÍDA, art.SituacaoValorID);
        }

        [Test]
        public void Ao_Complementar_E_Mudar_O_Valor_Do_Contrato_Deve_Gear_Financeiro_E_A_Situacao_Da_Mesma_Deve_Ser_Concluida()
        {
            var artBD = ArtObraServicoValida();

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

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);
            _numeroArtRaRepository.Setup(x => x.GerarNumero(It.IsAny<int>(), It.IsAny<int>()))
                .Returns($"13{DateTime.Today.Year}0001");

            var artView = ArtBuilder.CriarUmaNovaArt()
                .AdicionarContratante(ContratanteArtBuilder
                    .CriarUmNovoContratante()
                    .ComObraServico(ObraServicoArtBuilder
                        .CriarUmaNovaObraServico()
                        .ComDataInicio(DateTime.Today)
                        .ComDataCelebracaoContrato(DateTime.Today)
                        .ComPrevisaoTermino(DateTime.Today.AddYears(20))
                        .ComCustoObraValorContrato(500)
                        .Criar())
                    .Criar())
                .ComObservacao(artBD.Observacao)
                .Criar();


            _gerarTituloFinanceiroArtService.Setup(x => x.GerarTitulo(It.IsAny<Art>(), It.IsAny<UsuarioLogado>()))
                .Returns(ArtValidaParaConfirmarEmissaoComTituloFinanceiro(ArtBuilder.CriarUmaNovaArt()
                    .ComProfissional(artBD.Profissional)
                    .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                    .AdicionarContratante(ContratanteArtBuilder
                        .CriarUmNovoContratante()
                        .ComObraServico(ObraServicoArtBuilder
                            .CriarUmaNovaObraServico()
                            .ComDataInicio(DateTime.Today)
                            .ComDataCelebracaoContrato(DateTime.Today)
                            .ComPrevisaoTermino(DateTime.Today.AddYears(20))
                            .ComCustoObraValorContrato(500)
                            .Criar())
                        .Criar())
                    .ComObservacao(artBD.Observacao)
                    .Criar(), true));

            var art = service.Complementar(15, artView, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoART.CONCLUÍDA, art.SituacaoValorID);
        }

        [Test]
        public void Ao_Complementar_E_Adicionar_Atividade_Tecnica_Deve_Gear_Financeiro_E_A_Situacao_Da_Mesma_Deve_Ser_Concluida()
        {
            var artBD = ArtObraServicoValida();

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

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);
            _numeroArtRaRepository.Setup(x => x.GerarNumero(It.IsAny<int>(), It.IsAny<int>()))
                .Returns($"13{DateTime.Today.Year}0001");

            tipoObraServicoArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                .ComTipoObraServicoArtID(4)
                .ComDescricao("Obra")
                .ComCONFEAID(6)
                .Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(artBD);
            atividadeArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(AtividadeArtBuilder
                .CriarUmaNovaAtividadeArt()
                .ComAtividadeArtID(2)
                .ComCodigoCONFEA(2)
                .Criar());

            nivelOperacaoArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(new NivelOperacaoArt { NivelOperacaoArtID = 9, CodigoCONFEA = 9 });
            unidadeAtividadeArtRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(UnidadeAtividadeArtBuilder
                .CriarUmaNovaUnidadeAtividadeArt()
                .ComCodigoCONFEA(5)
                .ComUnidadeAtividadeArtID(1)
                .Criar());


            var artView = ArtBuilder.CriarUmaNovaArt()
                .AdicionarContratante(ContratanteArtBuilder
                    .CriarUmNovoContratante()
                    .ComObraServico(ObraServicoArtBuilder
                        .CriarUmaNovaObraServico()
                        .ComDataInicio(DateTime.Today)
                        .ComDataCelebracaoContrato(DateTime.Today)
                        .ComPrevisaoTermino(DateTime.Today.AddYears(20))
                        .ComCustoObraValorContrato(artBD.Contratantes.First().ObraServicoArt.CustoObraValorContrato)
                        .Criar())
                    .Criar())
                .AdicionarAtividadeTecnica(AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                    .ComAtividadeTecnicaArtID(8)
                    .ComAtividadeArtID(2)
                    .ComNivelOperacaoArtID(3)
                    .ComUnidadeMedidaAtividadeArtID(1)
                    .ComTipoObraServicoArtID(4)
                    .ComQuantidade(66)
                    .ComArtID(4)
                    .Criar())
                .ComObservacao(artBD.Observacao)
                .Criar();


            _gerarTituloFinanceiroArtService.Setup(x => x.GerarTitulo(It.IsAny<Art>(), It.IsAny<UsuarioLogado>()))
                .Returns(ArtValidaParaConfirmarEmissaoComTituloFinanceiro(ArtBuilder.CriarUmaNovaArt()
                    .ComProfissional(artBD.Profissional)
                    .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                    .AdicionarContratante(ContratanteArtBuilder
                        .CriarUmNovoContratante()
                        .ComObraServico(ObraServicoArtBuilder
                            .CriarUmaNovaObraServico()
                            .ComDataInicio(DateTime.Today)
                            .ComDataCelebracaoContrato(DateTime.Today)
                            .ComPrevisaoTermino(DateTime.Today.AddYears(20))
                            .ComCustoObraValorContrato(artBD.Contratantes.First().ObraServicoArt.CustoObraValorContrato)
                            .Criar())
                        .Criar())
                    .AdicionarAtividadeTecnica(AtividadeTecnicaArtBuilder.CriarUmaNovAtividadeTecnicaArt()
                        .ComAtividadeTecnicaArtID(8)
                        .ComAtividadeArtID(2)
                        .ComNivelOperacaoArtID(3)
                        .ComUnidadeMedidaAtividadeArtID(1)
                        .ComTipoObraServicoArtID(4)
                        .ComQuantidade(66)
                        .ComArtID(4)
                        .Criar())
                    .ComObservacao(artBD.Observacao)
                    .Criar(), true));

            var art = service.Complementar(15, artView, _usuarioLogado);

            Assert.True(art.EhValido, art.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoART.CONCLUÍDA, art.SituacaoValorID);
        }
    }
}

