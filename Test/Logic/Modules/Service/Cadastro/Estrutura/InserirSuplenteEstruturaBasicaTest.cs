namespace Test.Logic.Modules.Service.Cadastro.Estrutura
{
    using Moq;
    using System.Linq;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using Test.Logic.Builders.GestaoPessoal.Colaborador;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Cadastro.Estrutura;
    using NUnit.Framework;
    using Test.Logic.Builders.Administracao;
    using Test.Logic.Builders.Cadastro;
    using Test.Logic.Builders.Cadastro.PessoaFisica;
    using Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Test.Logic.Builders.Cadastro.Estrutura;
    using static System.DateTime;

    [TestFixture]
    public partial class InserirEstruturaBasicaTest
    {
        [Test]
        public void Ao_Inserir_Um_Suplente_Na_Estrutura_Basica_E_Nao_Encontrala_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var estrutura = service.InserirIntegranteSuplente(1, 1, 1, numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Suplente_Na_Estrutura_Basica_E_O_Efetivo_Nao_For_Encontratdo_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaParaSuplenteValida();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValido());

            var estrutura = service.InserirIntegranteSuplente(1, 1, 0, numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Suplente_Na_Estrutura_Basica_E_O_Efetivo_Nao_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaParaSuplenteValida();
            estruturaBD.Integrantes.Last().SituacaoValorID = ESituacaoEstruturaBasicaPessoa.FINALIZADO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValido());

            var estrutura = service.InserirIntegranteSuplente(1, 1, 1, numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Inserir_Um_Suplente_Na_Estrutura_Basica_E_O_Efetivo_Ja_Possuir_Um_Suplente_Ativo_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaParaSuplenteValida();
            estruturaBD.Integrantes.Last().Suplentes.Add(EstruturaBasicaPessoaBuilder.CriarUmNovoIntegrante()
                .ComSituacaoValorID(ESituacaoEstruturaBasicaPessoa.ATIVO)
                .Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValido());

            var estrutura = service.InserirIntegranteSuplente(1, 1, 1, numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Suplente_Na_Estrutura_Basica_E_O_Cargo_Do_Efetivo_Nao_Permitir_Um_Suplente_Ativo_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaParaSuplenteValida();
            estruturaBD.Integrantes.Last().PessoaArea.Cargo.Areas.First().Filhos.Clear();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValido());

            var estrutura = service.InserirIntegranteSuplente(1, 1, 1, numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Suplente_Na_Estrutura_Basica_E_O_Mesmo_Ja_For_Suplente_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaParaSuplenteValida();
            estruturaBD.Integrantes.Last().EstruturaBasicaPessoaEfetivaID = 5;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValido());

            var estrutura = service.InserirIntegranteSuplente(1, 1, 1, numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Inserir_Um_Suplente_Na_Estrutura_Basica_E_A_Estrutura_Nao_Estiver_Ativa_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaParaSuplenteValida();
            estruturaBD.SituacaoValorID = ESituacaoEstruturaBasica.CANCELADA;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValido());

            var estrutura = service.InserirIntegranteSuplente(1, 1, 1, numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Inserir_Um_Suplente_Na_Estrutura_Basica_E_Nao_For_Possivel_Obter_O_Profissional_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EstruturaBasicaParaSuplenteValida());
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var estrutura = service.InserirIntegranteSuplente(1, 1, 1, numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Inserir_Um_Suplente_Na_Estrutura_Basica_E_O_Profissional_Nao_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EstruturaBasicaParaSuplenteValida());


            var profssionlal = ProfissionalValido();
            profssionlal.SituacaoProfissionalValorID = ESituacaoProfissionalSistema.INATIVO;
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profssionlal);

            var estrutura = service.InserirIntegranteSuplente(1, 1, 1, numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Suplente_Na_Estrutura_Basica_E_O_Profissional_Estiver_Com_O_Cadastro_Incompleto_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EstruturaBasicaParaSuplenteValida());


            var profssionlal = ProfissionalValido();
            profssionlal.Telefones.Clear();
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profssionlal);

            var estrutura = service.InserirIntegranteSuplente(1, 1, 1, numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Suplente_Na_Estrutura_Basica_E_O_Profissional_Ja_Foi_Adicionado_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaParaSuplenteValida();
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

            var estrutura = service.InserirIntegranteSuplente(1, 1, 1, numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Suplente_Na_Estrutura_Basica_E_A_Quantidade_De_Pessoas_Ja_Esta_Completa_Para_O_Cargo_Informado_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaParaSuplenteValida();
            estruturaBD.Integrantes
                .Add(EstruturaBasicaPessoaBuilder
                    .CriarUmNovoIntegrante()
                    .ComSituacaoValorID(ESituacaoEstruturaBasicaPessoa.ATIVO)
                    .ComPessoaArea(
                    PessoaAreaBuilder.CriarUmaNovaPessoaArea()
                .ComPessoaID(9898)
                .ComCargoID(ECargo.CONSELHEIRO_SUPLENTE.ToInt16())
                .ComDataInicio(Today.Date.AddDays(-5))
                .Criar()).Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValido());

            var estrutura = service.InserirIntegranteSuplente(1, 1, 1, numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Inserir_Um_Suplente_Na_Estrutura_Basica_E_O_Cargo_Exija_Que_Seja_Profissional_Do_Sistema_E_Mesmo_Nao_For_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaParaSuplenteValida();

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

            var estrutura = service.InserirIntegranteSuplente(1, 1, 1, numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Suplente_Na_Estrutura_Basica_E_O_Mesmo_Nao_For_Colaborador_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaParaSuplenteValida();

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

            var estrutura = service.InserirIntegranteSuplente(1, 1, 1, numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Suplente_Na_Estrutura_Basica_Para_O_Cargo_Que_Exija_Possuir_Registro_De_Conselheiro_Ativo_E_O_Mesmo_Nao_Possuir_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaParaSuplenteValida();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);

            var profissional = ProfissionalValido();
            profissional.Conselheiros.First().SituacaoValorID = ESituacaoProfissionalSistemaConselheiro.ENCERRADO;

            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);

            var estrutura = service.InserirIntegranteSuplente(1, 1, 1, numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Suplente_Na_Estrutura_Basica_Para_O_Cargo_Que_Exija_Possuir_Registro_De_Conselheiro_Ativo_E_O_Mesmo_For_Suplente_E_Seu_Efetivo_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaParaSuplenteValida();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);

            var profissional = ProfissionalValido();
            profissional.Conselheiros.First().ProfissionalSistemaConselheiroEfetivoID = 15;
            profissional.Conselheiros.First().ConselheiroEfetivo = ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO).Criar();

            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);

            var estrutura = service.InserirIntegranteSuplente(1, 1, 1, numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Suplente_Na_Estrutura_Basica_Para_O_Cargo_Que_Exija_Possuir_Registro_De_Conselheiro_Ativo_E_O_Mesmo_For_Suplente_E_Seu_Efetivo_Nao_Estiver_Ativo_Retornar_Sucesso()
        {
            var estruturaBD = EstruturaBasicaParaSuplenteValida();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);

            var profissional = ProfissionalValido();
            profissional.Conselheiros.First().ProfissionalSistemaConselheiroEfetivoID = 15;
            profissional.Conselheiros.First().ConselheiroEfetivo = ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro().ComSituacao(ESituacaoProfissionalSistemaConselheiro.LICENCIADO).Criar();

            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);

            var estrutura = service.InserirIntegranteSuplente(1, 1, 1, numeroDecisao, usuarioLogado);

            Assert.True(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Suplente_Na_Estrutura_Basica_E_O_Cargo_Nao_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaParaSuplenteValida();
            estruturaBD.Area.Cargos.First(x => x.Cargo.CargoID == ECargo.CONSELHEIRO_SUPLENTE.ToInt16()).SituacaoValorID = ESituacaoCargo.CANCELADO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValido());

            var estrutura = service.InserirIntegranteSuplente(1, 1, 1, numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Suplente_Na_Estrutura_Basica_E_O_Cargo_Nao_Pertencer_A_Estrutura_Basica_Retornar_Quebra_De_Regra()
        {
            var estruturaBD = EstruturaBasicaParaSuplenteValida();
            estruturaBD.Area.Cargos.First(x => x.Cargo.CargoID == ECargo.CONSELHEIRO_SUPLENTE.ToInt16()).Cargo.PertenceEstruturaBasica = false;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValido());

            var estrutura = service.InserirIntegranteSuplente(1, 1, ECargo.CONSELHEIRO.ToInt16(), numeroDecisao, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Suplente_Na_Estrutura_Basica_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var estruturaBD = EstruturaBasicaParaSuplenteValida();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValido());

            var estrutura = service.InserirIntegranteSuplente(1, 1, 1, numeroDecisao, usuarioLogado);

            Assert.True(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Suplente_Na_Estrutura_Basica_Os_Campos_Data_E_Usuario_De_Atualizacao_Devem_Ser_Preenchidos()
        {
            var estruturaBD = EstruturaBasicaParaSuplenteValida();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValido());

            var estrutura = service.InserirIntegranteSuplente(1, 1, 1, numeroDecisao, usuarioLogado);

            Assert.True(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());
            Assert.AreEqual(usuarioLogado.UsuarioID, estrutura.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, estrutura.DataAtualizacao.Value.Date);

        }

        [Test]
        public void Ao_Inserir_Um_Suplente_Na_Estrutura_Basica_O_Profissional_Deve_Estar_Vinculado_A_Pessoa_Area()
        {
            var estruturaBD = EstruturaBasicaParaSuplenteValida();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(estruturaBD);
            pessoaFisicaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalValido());

            var estrutura = service.InserirIntegranteSuplente(1, 1, 1, numeroDecisao, usuarioLogado);

            Assert.True(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());
            Assert.AreEqual(estruturaBD.AreaID, estrutura.Integrantes.Last().PessoaArea.AreaID);
            Assert.AreEqual(estruturaBD.Calendario.DataInicio, estrutura.Integrantes.Last().PessoaArea.DataInicio);
            Assert.AreEqual(ECargo.CONSELHEIRO_SUPLENTE.ToInt32(), estrutura.Integrantes.Last().PessoaArea.CargoID);

        }

        public EstruturaBasica EstruturaBasicaParaSuplenteValida()
        {

            var estrutuara = EstruturaBasicaValida();

            var area = AreaBuilder.CriarUmaNovaArea()
                .ComAreaID(EArea.PLENÁRIO.ToInt32())
                .ComDescricao(EArea.PLENÁRIO.Descricao())
                .ComSituacao(ESituacaoArea.ATIVA)
                .ComSigla("PL")
                .Criar();

            var cargo = CargoBuilder.CriarUmNovoCargo()
                .ComCargoEnum(ECargo.CONSELHEIRO)
                .ComSituacao(ESituacaoCargo.ATIVO)
                .PertenceEstruturaBasica()
                .ComTipoBeneficiarioDiaria(ETipoBeneficiario.Conselheiro)
                .Criar();


            var areaCargoFilha = AreaCargoBuilder
                .CriarUmaNovaAreaCargo()
                .ComArea(area)
                .ComSituacao(ESituacaoCargo.ATIVO)
                .ComCargo(CargoBuilder.CriarUmNovoCargo()
                    .ComCargoEnum(ECargo.CONSELHEIRO_SUPLENTE)
                    .PertenceEstruturaBasica()
                    .ComTipoBeneficiarioDiaria(ETipoBeneficiario.Conselheiro)
                    .Criar())
                .Criar();


            var areaCargo = AreaCargoBuilder.CriarUmaNovaAreaCargo()
                .ComCargoID(66)
                .ComCargo(cargo)
                .ComArea(area)
                .ComSituacao(ESituacaoCargo.ATIVO)
                .AdicionarFilho(areaCargoFilha)
                .Criar();

            cargo.Areas.Add(areaCargo);

            estrutuara.Integrantes.Add(EstruturaBasicaPessoaBuilder
                .CriarUmNovoIntegrante()
                .ComEstruturaBasicaPessoaID(1)
                .ComSituacaoValorID(ESituacaoEstruturaBasicaPessoa.ATIVO)
                .ComPessoaArea(PessoaAreaBuilder.CriarUmaNovaPessoaArea()
                    .ComArea(area)
                    .ComCargo(cargo)
                    .ComDataInicio(Today)
                    .ComPessoa(PessoaFisicaBuilder
                        .CriarUmaNovaPessoaFisica()
                        .ComPessoa(PessoaBuilder.CriarUmaNovaPessoa()
                            .ComSituacao(ESituacaoPessoa.ATIVO)
                            .ComPessoaID(1)
                            .ComCpfCnpj("29594470690")
                            .ComNome("Efetivo")
                            .Criar())
                        .Criar())

                    .Criar()
                )
                .Criar());

            return estrutuara;

        }

    }
}
