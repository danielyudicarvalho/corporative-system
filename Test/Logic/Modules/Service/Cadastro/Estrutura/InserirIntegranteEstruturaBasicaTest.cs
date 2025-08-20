namespace Test.Logic.Modules.Service.Cadastro.Estrutura
{
    using global::Domain.Logic.ConstantTypes.Diaria;
    using Test.Logic.Builders.GestaoPessoal.Colaborador;
    using System;
    using System.Linq;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Cadastro.Estrutura;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.Administracao;
    using Test.Logic.Builders.Cadastro;
    using Test.Logic.Builders.Cadastro.Endereco;
    using Test.Logic.Builders.Cadastro.PessoaFisica;
    using Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Test.Logic.Builders.Cadastro.Estrutura;
    using static System.DateTime;

    [TestFixture]
    public partial class InserirEstruturaBasicaTest
    {
        [Test]
        public void Ao_Inserir_Um_Integrante_Na_Estrutura_Basica_E_Nao_Encontrala_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var estrutura = service.InserirIntegrante(1, 1, ECargo.CONSELHEIRO.ToInt16(), numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Integrante_Na_Estrutura_Basica_E_A_Estrutura_Nao_Estiver_Ativa_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaValida();
            estruturaBD.SituacaoValorID = ESituacaoEstruturaBasica.CANCELADA;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValido());

            var estrutura = service.InserirIntegrante(1, 1, ECargo.CONSELHEIRO.ToInt16(), numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Inserir_Um_Integrante_Na_Estrutura_Basica_E_Nao_For_Possivel_Obter_O_Profissional_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EstruturaBasicaValida());
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var estrutura = service.InserirIntegrante(1, 1, ECargo.CONSELHEIRO.ToInt16(), numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Inserir_Um_Integrante_Na_Estrutura_Basica_E_O_Profissional_Nao_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EstruturaBasicaValida());


            var profssionlal = ProfissionalValido();
            profssionlal.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profssionlal);

            var estrutura = service.InserirIntegrante(1, 1, ECargo.CONSELHEIRO.ToInt16(), numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Integrante_Na_Estrutura_Basica_E_O_Profissional_Estiver_Com_O_Cadastro_Incompleto_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EstruturaBasicaValida());


            var profssionlal = ProfissionalValido();
            profssionlal.Telefones.Clear();
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profssionlal);

            var estrutura = service.InserirIntegrante(1, 1, ECargo.CONSELHEIRO.ToInt16(), numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Integrante_Na_Estrutura_Basica_E_O_Profissional_Ja_Foi_Adicionado_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaValida();
            estruturaBD.Integrantes.Add(EstruturaBasicaPessoaBuilder
                .CriarUmNovoIntegrante()
                .ComSituacaoValorID(ESituacaoEstruturaBasicaPessoa.ATIVO)
                .ComPessoaArea(
                PessoaAreaBuilder.CriarUmaNovaPessoaArea()
                .ComPessoa(ProfissionalValido())
                .ComDataInicio(Today.Date.AddDays(-5))
                .Criar())
                .Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValido());

            var estrutura = service.InserirIntegrante(1, 1, ECargo.CONSELHEIRO.ToInt16(), numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Integrante_Na_Estrutura_Basica_E_A_Quantidade_De_Pessoas_Ja_Esta_Completa_Para_O_Cargo_Informado_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaValida();
            estruturaBD.Integrantes
                .Add(EstruturaBasicaPessoaBuilder
                    .CriarUmNovoIntegrante()
                    .ComSituacaoValorID(ESituacaoEstruturaBasicaPessoa.ATIVO)
                    .ComPessoaArea(
                    PessoaAreaBuilder.CriarUmaNovaPessoaArea()
                .ComPessoaID(9898)
                .ComCargoID(ECargo.PRESIDENTE.ToInt16())
                .ComDataInicio(Today.Date.AddDays(-5))
                .Criar()).Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValido());

            var estrutura = service.InserirIntegrante(1, 1, ECargo.PRESIDENTE.ToInt16(), numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Inserir_Um_Integrante_Na_Estrutura_Basica_E_O_Cargo_Exija_Que_Seja_Profissional_Do_Sistema_E_Mesmo_Nao_For_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaValida();
            estruturaBD.Area.Cargos.Add(AreaCargoBuilder.CriarUmaNovaAreaCargo()
                .ComSituacao(ESituacaoCargo.ATIVO)
                .ComQtdMaximaCargo(1)
                .ComCargo(CargoBuilder.CriarUmNovoCargo()
                    .ComCargoEnum(ECargo.ANALISTA_TÉCNICO)
                    .PertenceEstruturaBasica()
                    .RequerRegistroNoCREA()
                    .ComSituacao(ESituacaoCargo.ATIVO)
                    .Criar())
                .Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(
                PessoaFisicaBuilder
                    .CriarUmaNovaPessoaFisica()
                    .AdicionarColaborador(ColaboradorBuilder
                        .CriarUmNovoColaborador()
                        .ComSituacao(ESituacaoColaborador.ATIVO)
                        .Criar())
                    .ComPessoa(PessoaBuilder
                        .CriarUmaNovaPessoa()
                        .ComSituacao(ESituacaoPessoa.ATIVO)
                        .ComCpfCnpj("17528145840")
                        .ComNome("TESTE")
                        .ComPessoaID(5)
                        .Criar())
                    .Criar());

            var estrutura = service.InserirIntegrante(1, 1, ECargo.ANALISTA_TÉCNICO.ToInt16(), numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Integrante_Na_Estrutura_Basica_E_O_Mesmo_Nao_For_Colaborador_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaValida();
            estruturaBD.Area.Cargos.Add(AreaCargoBuilder.CriarUmaNovaAreaCargo()
                .ComSituacao(ESituacaoCargo.ATIVO)
                .ComQtdMaximaCargo(1)
                .ComCargo(CargoBuilder.CriarUmNovoCargo()
                    .ComCargoEnum(ECargo.ANALISTA_TÉCNICO)
                    .PertenceEstruturaBasica()
                    .ComSituacao(ESituacaoCargo.ATIVO)
                    .Criar())
                .Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(
                PessoaFisicaBuilder
                    .CriarUmaNovaPessoaFisica()
                    .ComPessoa(PessoaBuilder
                        .CriarUmaNovaPessoa()
                        .ComSituacao(ESituacaoPessoa.ATIVO)
                        .ComCpfCnpj("17528145840")
                        .ComNome("TESTE")
                        .ComPessoaID(5)
                        .Criar())
                    .Criar());

            var estrutura = service.InserirIntegrante(1, 1, ECargo.ANALISTA_TÉCNICO.ToInt16(), numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Integrante_Na_Estrutura_Basica_E_O_Cargo_Nao_Exija_Seja_Profissional_Do_Sistema_E_Mesmo_Nao_For_Retornar_Sucesso()
        {
            var estruturaBD = EstruturaBasicaValida();
            estruturaBD.Area.Cargos.Add(AreaCargoBuilder.CriarUmaNovaAreaCargo()
                .ComSituacao(ESituacaoCargo.ATIVO)
                .ComQtdMaximaCargo(1)
                .ComCargo(CargoBuilder.CriarUmNovoCargo()
                    .ComCargoEnum(ECargo.ANALISTA_TÉCNICO)
                    .PertenceEstruturaBasica()
                    .ComSituacao(ESituacaoCargo.ATIVO)
                    .Criar())
                .Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(
                PessoaFisicaBuilder
                    .CriarUmaNovaPessoaFisica()
                    .AdicionarColaborador(ColaboradorBuilder
                        .CriarUmNovoColaborador()
                        .ComSituacao(ESituacaoColaborador.ATIVO)
                        .Criar())
                    .ComPessoa(PessoaBuilder
                        .CriarUmaNovaPessoa()
                        .ComSituacao(ESituacaoPessoa.ATIVO)
                        .ComCpfCnpj("17528145840")
                        .ComNome("TESTE")
                        .ComPessoaID(5)
                        .Criar())
                    .Criar());

            var estrutura = service.InserirIntegrante(1, 1, ECargo.ANALISTA_TÉCNICO.ToInt16(), numeroDecisao, usuarioLogado);

            Assert.True(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Integrante_Na_Estrutura_Basica_Para_O_Cargo_Que_Exija_Possuir_Registro_De_Conselheiro_Ativo_E_O_Mesmo_Nao_Possuir_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaValida();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);

            var profissional = ProfissionalValido();
            profissional.Conselheiros.First().SituacaoValorID = ESituacaoProfissionalSistemaConselheiro.ENCERRADO;

            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);

            var estrutura = service.InserirIntegrante(1, 1, ECargo.CONSELHEIRO.ToInt16(), numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Integrante_Na_Estrutura_Basica_Para_O_Cargo_Que_Exija_Possuir_Registro_De_Conselheiro_Ativo_E_O_Mesmo_For_Suplente_E_Seu_Efetivo_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaValida();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);

            var profissional = ProfissionalValido();
            profissional.Conselheiros.First().ProfissionalSistemaConselheiroEfetivoID = 15;
            profissional.Conselheiros.First().ConselheiroEfetivo = ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO).Criar();

            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);

            var estrutura = service.InserirIntegrante(1, 1, ECargo.CONSELHEIRO.ToInt16(), numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Integrante_Na_Estrutura_Basica_Para_O_Cargo_Que_Exija_Possuir_Registro_De_Conselheiro_Ativo_E_O_Mesmo_For_Suplente_E_Seu_Efetivo_Nao_Estiver_Ativo_Retornar_Sucesso()
        {
            var estruturaBD = EstruturaBasicaValida();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);

            var profissional = ProfissionalValido();
            profissional.Conselheiros.First().ProfissionalSistemaConselheiroEfetivoID = 15;
            profissional.Conselheiros.First().ConselheiroEfetivo = ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().ComSituacao(ESituacaoProfissionalSistemaConselheiro.LICENCIADO).Criar();

            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);

            var estrutura = service.InserirIntegrante(1, 1, ECargo.CONSELHEIRO.ToInt16(), numeroDecisao, usuarioLogado);

            Assert.True(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Integrante_Na_Estrutura_Basica_E_O_Cargo_Nao_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaValida();
            estruturaBD.Area.Cargos.First(x => x.Cargo.CargoID == ECargo.CONSELHEIRO.ToInt16()).SituacaoValorID = ESituacaoCargo.CANCELADO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValido());

            var estrutura = service.InserirIntegrante(1, 1, ECargo.CONSELHEIRO.ToInt16(), numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Integrante_Na_Estrutura_Basica_E_O_Cargo_Nao_Pertencer_A_Estrutura_Basica_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaValida();
            estruturaBD.Area.Cargos.First(x => x.Cargo.CargoID == ECargo.CONSELHEIRO.ToInt16()).Cargo.PertenceEstruturaBasica = false;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValido());

            var estrutura = service.InserirIntegrante(1, 1, ECargo.CONSELHEIRO.ToInt16(), numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Integrante_Na_Estrutura_Basica_Com_Cargo_REPRESENTANTE_DAS_DEMAIS_CATEGORIAS_E_Conselheiro_For_Da_Mesma_Area_Da_Estrutura_Basica_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaValida();
            estruturaBD.Area = ProfissionalValido().Conselheiros.Last().Area;
            estruturaBD.AreaID = ProfissionalValido().Conselheiros.Last().AreaID;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValido());

            var estrutura = service.InserirIntegrante(1, 1, ECargo.REPRESENTANTE_DAS_DEMAIS_CATEGORIAS.ToInt16(), numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Integrante_Na_Estrutura_Basica_Com_Cargo_REPRESENTANTE_DAS_DEMAIS_CATEGORIAS_E_Conselheiro_For_De_Outra_Camara_Retornar_Sucesso()
        {
            var estruturaBD = EstruturaBasicaValida();
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValido());

            var estrutura = service.InserirIntegrante(1, 1, ECargo.REPRESENTANTE_DAS_DEMAIS_CATEGORIAS.ToInt16(), numeroDecisao, usuarioLogado);

            Assert.True(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Inserir_Um_Integrante_Na_Estrutura_Basica_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var estruturaBD = EstruturaBasicaValida();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValido());

            var estrutura = service.InserirIntegrante(1, 1, ECargo.CONSELHEIRO.ToInt16(), numeroDecisao, usuarioLogado);

            Assert.True(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Integrante_Na_Estrutura_Basica_Os_Campos_Data_E_Usuario_De_Atualizacao_Devem_Ser_Preenchidos()
        {
            var estruturaBD = EstruturaBasicaValida();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValido());

            var estrutura = service.InserirIntegrante(1, 1, ECargo.CONSELHEIRO.ToInt16(), numeroDecisao, usuarioLogado);

            Assert.True(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());
            Assert.AreEqual(usuarioLogado.UsuarioID, estrutura.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, estrutura.DataAtualizacao.Value.Date);

        }

        [Test]
        public void Ao_Inserir_Um_Integrante_Na_Estrutura_Basica_O_Profissional_Deve_Estar_Vinculado_A_Pessoa_Area()
        {
            var estruturaBD = EstruturaBasicaValida();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValido());

            var estrutura = service.InserirIntegrante(1, 1, ECargo.CONSELHEIRO.ToInt16(), numeroDecisao, usuarioLogado);

            Assert.True(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());
            Assert.AreEqual(estruturaBD.AreaID, estrutura.Integrantes.Last().PessoaArea.AreaID);
            Assert.AreEqual(estruturaBD.Calendario.DataInicio, estrutura.Integrantes.Last().PessoaArea.DataInicio);
            Assert.AreEqual(ECargo.CONSELHEIRO.ToInt32(), estrutura.Integrantes.Last().PessoaArea.CargoID);

        }

        public EstruturaBasica EstruturaBasicaValida()
        {
            return EstruturaBasicaBuilder
                .CriarUmaNovaEstruturaBasica()
                .ComEstruturaBasicaID(1)
                .ComSituacaoValorID(ESituacaoEstruturaBasica.ATIVO)
                .ComCalendario(CalendarioBuilder.CriarUmNovoCalendario()
                    .ComSituacaoValorID(ESituacaoCalendario.ATIVO)
                    .ComCalendarioID(1)
                    .ComDataInicio(new DateTime(DateTime.Today.Year, 1, 1))
                    .ComDataFim(new DateTime(DateTime.Today.Year, 12, 31))
                    .ComTipoCalendarioValorID(ETipoCalendario.Permanente)
                    .Criar())
                .ComArea(AreaBuilder.CriarUmaNovaArea()
                    .ComSigla("PL")
                    .ComDescricao("Plenário")
                    .ComSituacao(ESituacaoArea.ATIVA)
                    .ComAreaID(2)
                    .AdicionarAreaCargo(AreaCargoBuilder
                        .CriarUmaNovaAreaCargo()
                        .ComCargo(CargoBuilder.CriarUmNovoCargo()
                            .ComCargoEnum(ECargo.PRESIDENTE)
                            .ComSituacao(ESituacaoCargo.ATIVO)
                            .ComTipoBeneficiarioDiaria(ETipoBeneficiario.Conselheiro)
                            .PertenceEstruturaBasica()
                            .Criar())
                        .ComSituacao(ESituacaoCargo.ATIVO)
                        .ComQtdMaximaCargo(1)
                        .Criar()
                    )
                    .AdicionarAreaCargo(AreaCargoBuilder
                        .CriarUmaNovaAreaCargo()
                        .ComCargo(CargoBuilder.CriarUmNovoCargo()
                            .ComCargoEnum(ECargo.CONSELHEIRO)
                            .ComSituacao(ESituacaoCargo.ATIVO)
                            .ComTipoBeneficiarioDiaria(ETipoBeneficiario.Conselheiro)
                            .PertenceEstruturaBasica()
                            .Criar())
                        .ComSituacao(ESituacaoCargo.ATIVO)
                        .ComQtdMaximaCargo(2)
                        .Criar()
                    )
                    .AdicionarAreaCargo(AreaCargoBuilder
                        .CriarUmaNovaAreaCargo()
                        .ComCargo(CargoBuilder.CriarUmNovoCargo()
                            .ComCargoEnum(ECargo.CONSELHEIRO_SUPLENTE)
                            .ComSituacao(ESituacaoCargo.ATIVO)
                            .ComTipoBeneficiarioDiaria(ETipoBeneficiario.Conselheiro)
                            .PertenceEstruturaBasica()
                            .Criar())
                        .ComSituacao(ESituacaoCargo.ATIVO)
                        .ComQtdMaximaCargo(1)
                        .Criar()
                    )
                    .AdicionarAreaCargo(AreaCargoBuilder
                        .CriarUmaNovaAreaCargo()
                        .ComCargo(CargoBuilder.CriarUmNovoCargo()
                            .ComCargoEnum(ECargo.REPRESENTANTE_DAS_DEMAIS_CATEGORIAS)
                            .ComSituacao(ESituacaoCargo.ATIVO)
                            .ComTipoBeneficiarioDiaria(ETipoBeneficiario.Conselheiro)
                            .PertenceEstruturaBasica()
                            .Criar())
                        .ComSituacao(ESituacaoCargo.ATIVO)
                        .ComQtdMaximaCargo(1)
                        .Criar()
                    )
                    .Criar())
                .Criar();

        }

        private global::Domain.Logic.Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalValido()
        {
            return ProfissionalSistemaBuilder
                 .CriarUmNovoProfissional()
                 .ComPessoaID(10)
                 .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                 .ComDataDeRegistroEm(Today.AddDays(-100))
                 .ComTipoProfissional(ETipoProfissional.Registro)
                 .ComNumeroDeRegistro("645454")
                 .ComPontuacao(10)
                 .ComUfRegistro(EUF.MS)
                 .ComRegistroNacionalProfissional("65656")
                 .ComTituloSuperiorDefinitivoValido()
                 .ComAnuidadeDoExercicioQuitada(Today.Year, 600, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                 .AdicionarPessoaFisica(PessoaFisicaBuilder
                     .CriarUmaNovaPessoaFisica()
                     .AdicionarColaborador(ColaboradorBuilder
                         .CriarUmNovoColaborador()
                         .ComSituacao(ESituacaoColaborador.ATIVO)
                         .Criar())
                     .ComDataEmissaoRG(Today.AddYears(-50))
                     .ComDataNascimento(Today.AddYears(-60))
                     .ComEstadoCivil(ETipoEstadoCivil.SOLTEIRO)
                     .ComFatorRH(EFatorRH.POSITIVO)
                     .ComMunicipioEleitoralID(1)
                     .ComMunicipioNaturalidadeID(1)
                     .ComNaturalidade("Naturalidade")
                     .ComNomeMae("Nome mãe")
                     .ComNomePai("Nome pai")
                     .ComNumeroTituloEleitoral("22222")
                     .ComOrgaoEmissorID(1)
                     .ComPaisNacionalidade(EPais.Brasil)
                     .ComPaisNaturalidade(EPais.Brasil)
                     .ComRg("6565656")
                     .ComSecaoEleitoral(048)
                     .ComSexo(ETipoSexo.MASCULINO)
                     .ComTipoNecessidadeEspecial(ETipoNecessidadeEspecial.NENHUMA)
                     .ComTipoSanguineo(ETipoSanguineo.O)
                     .ComUfRG(EUF.MS)
                     .ComZonaEleitoral(123)
                     .ComPessoa(PessoaBuilder
                         .CriarUmaNovaPessoa()
                         .ComPessoaID(898)
                         .ComCpfCnpj("62751537170")
                         .ComEmail("email@gmail.com")
                         .ComNome("Efetivo")
                         .ComSituacao(ESituacaoPessoa.ATIVO)
                         .AdicionarTelefone(TelefoneBuilder.CriarUmNovoTelefone()
                             .ComSituacao(ESituacaoTelefone.ATIVO)
                             .ComTipoTelefone(ETipoTelefone.CELULAR)
                             .ComDDD("067")
                             .ComNumero("99998877")
                             .Criar())
                         .AdicionarEndereco(EnderecoBuilder
                             .CriarUmNovoEndereco()
                             .ComBairro("Bairro")
                             .ComCaixaPostal("123")
                             .ComCep("12345789")
                             .ComEnderecoID(1)
                             .ComLogradouro("Logradouro")
                             .ComMunicipio(MunicipioBuilder
                                 .CriarUmNovoMunicipio()
                                 .ComNome("Municipio")
                                 .ComMunicipioID(1)
                                 .ComUnidadeFederativa(UnidadeFederativaBuilder
                                     .CriarUmaNovaUnidadeFederativa()
                                     .ComConselhoRegionalID(EConselhoRegional.CREA___MS)
                                     .ComUf(EUF.MS.Descricao())
                                     .ComUnidadeFederativaID((int)EUF.MS)
                                     .Criar())
                                 .Criar())
                             .ComNumero("123")
                             .ComPaisID(1)
                             .ComSituacao(ESituacaoEndereco.ATIVO)
                             .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                             .Criar())
                         .Criar())
                     .Criar())
                 .AdicionarConselheiro(ProfissionalSistemaConselheiroBuilder
                     .CriarUmNovoConselheiro()
                     .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                     .ComArea(AreaBuilder.CriarUmaNovaArea()
                         .ComSituacao(ESituacaoArea.ATIVA)
                         .ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt16())
                         .ComDescricao(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.Descricao())
                         .AdicionarAreaCargo(AreaCargoBuilder
                             .CriarUmaNovaAreaCargo()
                             .ComCargo(CargoBuilder.CriarUmNovoCargo()
                                 .ComCargoEnum(ECargo.REPRESENTANTE_DAS_DEMAIS_CATEGORIAS)
                                 .ComSituacao(ESituacaoCargo.ATIVO)
                                 .ComTipoBeneficiarioDiaria(ETipoBeneficiario.Conselheiro)
                                 .PertenceEstruturaBasica()
                                 .Criar())
                             .ComSituacao(ESituacaoCargo.ATIVO)
                             .ComQtdMaximaCargo(1)
                             .Criar()
                         )
                         .Criar()
                     )
                     .Criar())
                 .Criar();
        }
    }
}
