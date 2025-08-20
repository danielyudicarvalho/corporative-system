namespace Test.Logic.Modules.Service.GestaoPessoal.Colaborador
{
    using Builders.Administracao;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.GestaoPessoal.Colaborador;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.GestaoPessoal;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class EditarColaboradorServiceTest : BaseColaboradorServiceTest
    {
        [Test]
        public void Dado_Colaborador_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Editar_Colaborador()
        {
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var colaborador = _service.Editar(ColaboradorTela(), _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Não_Esteja_Ativo_Não_Deve_Permitir_Editar_Colaborador()
        {
            var colaborador = ColaboradorValido();
            colaborador.SituacaoValorID = ESituacaoColaborador.INATIVO;
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Editar(ColaboradorTela(), _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Seja_Efetivo_E_Não_Tenha_Informado_Matrícula_Não_Deve_Permitir_Editar_Colaborador()
        {
            var colaborador = ColaboradorValido();
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.Efetivo = true;
            colaboradorTela.DataValidade = null;
            colaboradorTela.Matricula = null;
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Editar(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Matrícula_Já_Utilizada_Não_Deve_Permitir_Editar_Colaborador()
        {
            var colaborador = ColaboradorValido();
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.Matricula = 123456;
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Editar(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Não_Tenha_Informado_Lotação_Deve_Permitir_Editar_Colaborador()
        {
            var colaborador = ColaboradorValido();
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.PessoaFisica.PessoasAreas.Clear();
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Editar(colaboradorTela, _usuarioLogado);

            Assert.True(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        //[Test]
        //public void Dado_Colaborador_Que_Tenha_Informado_Lotação_Com_Área_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Editar_Colaborador()
        //{
        //    var colaborador = ColaboradorValido();
        //    var colaboradorTela = ColaboradorTela();
        //    var area = AreaBuilder
        //        .CriarUmaNovaArea()
        //        .ComAreaID((int)EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO)
        //        .ComDescricao(EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO.Descricao())
        //        .ComSituacao(ESituacaoArea.ATIVA)
        //        .Criar();

        //    colaboradorTela.PessoaFisica.PessoasAreas.Clear();
        //    colaboradorTela.PessoaFisica.PessoasAreas.Add(
        //        PessoaAreaBuilder.CriarUmaNovaPessoaArea()
        //        .ComArea(area)
        //        .ComDataInicio(Now.AddDays(-2))
        //        .ComCargoID((int)ECargo.PROGRAMADOR)
        //        .Criar());

       
        //    _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
        //    _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
        //    _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
        //    _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
        //    _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
        //    _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

        //    colaborador = _service.Editar(colaboradorTela, _usuarioLogado);

        //    Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        //}

        //[Test]
        //public void Dado_Colaborador_Que_Tenha_Informado_Lotação_Com_Área_Que_Não_Esteja_Ativa_Não_Deve_Permitir_Editar_Colaborador()
        //{
        //    var colaborador = ColaboradorValido();
        //    var colaboradorTela = ColaboradorTela();
        //    var area = AreaBuilder
        //        .CriarUmaNovaArea()
        //        .ComAreaID((int)EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO)
        //        .ComDescricao(EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO.Descricao())
        //        .ComSituacao(ESituacaoArea.ATIVA)
        //        .Criar();
        //    area.SituacaoValorID = ESituacaoArea.CANCELADA;
        //    var lotacao = ColaboradorAreaLotacaoBuilder
        //        .CriarUmNovaColaboradorAreaLotacao()
        //        .ComArea(area)
        //        .ComDataInicio(Today.AddYears(-3))
        //        .Criar();
        //    colaboradorTela.Lotacoes.Add(lotacao);
        //    _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
        //    _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);
        //    _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
        //    _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
        //    _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
        //    _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

        //    colaborador = _service.Editar(colaboradorTela, _usuarioLogado);

        //    Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        //}

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Lotação_Sem_Data_De_Início_Não_Deve_Permitir_Informar()
        {
            var colaborador = ColaboradorValido();
            var colaboradorTela = ColaboradorTela();

            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID((int)EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO)
                .ComDescricao(EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO.Descricao())
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();

            var lotacao =
                PessoaAreaBuilder.CriarUmaNovaPessoaArea()
                .ComArea(area)
                .ComCargoID((int)ECargo.PROGRAMADOR)
                .Criar();

            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.AtualizarInserirLotacao(1,lotacao, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Lotação_Com_Data_De_Início_Futura_Não_Deve_Permitir_Retornar_Quebra_De_Regra()
        {
            var colaborador = ColaboradorValido();
            var colaboradorTela = ColaboradorTela();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID((int)EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO)
                .ComDescricao(EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO.Descricao())
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();


            var lotacao = PessoaAreaBuilder.CriarUmaNovaPessoaArea()
                .ComArea(area)
                .ComDataInicio(Today.AddDays(1))
                .ComCargoID((int) ECargo.PROGRAMADOR)
                .Criar();
            

            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.AtualizarInserirLotacao(1,lotacao, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Lotação_Duplicada_Retornar_Quebra_De_Regra()
        {
            var colaborador = ColaboradorValido();
            var colaboradorTela = ColaboradorTela();
            var lotacao = colaboradorTela.PessoaFisica.PessoasAreas.First();
            lotacao.PessoaAreaID = 0;

            
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.AtualizarInserirLotacao(0,lotacao,_usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Ramal_Que_Pertenca_A_Area_Da_Lotação_Informada_Não_Deve_Permitir_Informar()
        {
            var colaborador = ColaboradorValido();

            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID((int)EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO)
                .ComDescricao(EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO.Descricao())
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();
            var ramal = ColaboradorAreaLotacaoRamalBuilder
                .CriarUmNovaColaboradorAreaLotacaoRamal()
                .ComPessoaAreaID(colaborador.PessoaFisica.PessoasAreas.FirstOrDefault()?.PessoaAreaID ?? 0)
                .ComRamal(123)
                .Criar();
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(true);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.InserirRamal(1,ramal, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Ramal_Duplicado_Não_Deve_Permitir_Informar()
        {
            var colaborador = ColaboradorValido();
            var pessoaAreaID = colaborador.PessoaFisica.PessoasAreas.First().PessoaAreaID;
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID((int)EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO)
                .ComDescricao(EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO.Descricao())
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();
            var ramal1 = ColaboradorAreaLotacaoRamalBuilder
                .CriarUmNovaColaboradorAreaLotacaoRamal()
                .ComRamal(123)
                .ComSituacao(ESituacaoColaboradorAreaLotacaoRamal.ATIVO)
                .ComPessoaAreaID(pessoaAreaID)
                .ComUsuarioCadastroID(15)
                .ComDataCadastro(Today)
                .Criar();
            var ramal2 = ColaboradorAreaLotacaoRamalBuilder
                .CriarUmNovaColaboradorAreaLotacaoRamal()
                .ComPessoaAreaID(pessoaAreaID)
                .ComRamal(123)
                .Criar();

            colaborador.PessoaFisica.PessoasAreas.First().Ramais.Add(ramal1);

            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.InserirRamal(1,ramal2, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
            Assert.AreEqual(1,colaborador.PessoaFisica.PessoasAreasValidas.First().Ramais.Count);
        }

        [Test]
        public void Dado_Colaborador_Que_Seja_Efetivo_E_Tenha_Informado_Data_De_Validade_Não_Deve_Permitir_Editar_Colaborador()
        {
            var colaborador = ColaboradorValido();
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.Efetivo = true;
            colaboradorTela.Matricula = 123456;
            colaboradorTela.DataValidade = Today.AddDays(10);
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Editar(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Não_Seja_Efetivo_E_Não_Tenha_Informado_Data_De_Validade_Não_Deve_Permitir_Editar_Colaborador()
        {
            var colaborador = ColaboradorValido();
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.DataValidade = null;
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Editar(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Não_Seja_Efetivo_E_Tenha_Informado_Data_De_Validade_Passada_Não_Deve_Permitir_Editar_Colaborador()
        {
            var colaborador = ColaboradorValido();
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.Efetivo = false;
            colaboradorTela.DataValidade = Today.AddDays(-1);
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Editar(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Enquadramento_Funcional_Com_Cargo_Que_Não_Necessite_De_Info_Sobre_Conselho_E_Tenha_Informado_O_Tipo_Do_Conselho_Não_Deve_Permitir_Editar_Colaborador()
        {
            var colaborador = ColaboradorValido();
            var colaboradorTela = ColaboradorTela();
            var cargo = Cargo();
            cargo.TiposConselho.Clear();
            var enquadramento = ColaboradorEnquadramentoFuncionalBuilder
                .CriarUmNovaColaboradorEnquadramentoFuncional()
                .ComDataInicio(Today.AddMonths(-5))
                .ComCargo(cargo)
                .Criar();
            colaboradorTela.TipoConselhoValorID = ETipoConselho.OAB;
            colaboradorTela.Enquadramentos.Add(enquadramento);
            colaboradorTela.ColaboradorEnquadramentoFuncionalID = null;
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(cargo);
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Editar(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Enquadramento_Funcional_Com_Cargo_Que_Não_Necessite_De_Info_Sobre_Conselho_E_Tenha_Informado_O_Número_Do_Conselho_Não_Deve_Permitir_Editar_Colaborador()
        {
            var colaborador = ColaboradorValido();
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.NumeroConselho = "OAB/123";
            var cargo = Cargo();
            cargo.TiposConselho.Clear();
            var enquadramento = ColaboradorEnquadramentoFuncionalBuilder
                .CriarUmNovaColaboradorEnquadramentoFuncional()
                .ComDataInicio(Today.AddMonths(-5))
                .ComCargo(cargo)
                .Criar();
            colaboradorTela.Enquadramentos.Add(enquadramento);
            colaboradorTela.ColaboradorEnquadramentoFuncionalID = null;
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(cargo);
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Editar(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Enquadramento_Funcional_Com_Cargo_Que_Necessite_De_Info_Sobre_Conselho_E_Não_Tenha_Informado_O_Tipo_Do_Conselho_Não_Deve_Permitir_Editar_Colaborador()
        {
            var colaborador = ColaboradorValido();
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.TipoConselhoValorID = null;
            colaboradorTela.NumeroConselho = "OAB/123";
            var enquadramento = ColaboradorEnquadramentoFuncionalBuilder
                .CriarUmNovaColaboradorEnquadramentoFuncional()
                .ComDataInicio(Today.AddMonths(-5))
                .ComCargo(Cargo())
                .Criar();
            colaboradorTela.Enquadramentos.Add(enquadramento);
            colaboradorTela.ColaboradorEnquadramentoFuncionalID = null;
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Editar(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Enquadramento_Funcional_Com_Cargo_Que_Necessite_De_Info_Sobre_Conselho_E_Não_Tenha_Informado_O_Número_Do_Conselho_Não_Deve_Permitir_Editar_Colaborador()
        {
            var colaborador = ColaboradorValido();
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.NumeroConselho = null;
            var enquadramento = ColaboradorEnquadramentoFuncionalBuilder
                .CriarUmNovaColaboradorEnquadramentoFuncional()
                .ComDataInicio(Today.AddMonths(-5))
                .ComCargo(Cargo())
                .Criar();
            colaboradorTela.TipoConselhoValorID = ETipoConselho.OAB;
            colaboradorTela.Enquadramentos.Add(enquadramento);
            colaboradorTela.ColaboradorEnquadramentoFuncionalID = null;
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Editar(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Enquadramento_Funcional_Sem_Data_De_Início_Não_Deve_Permitir_Editar_Colaborador()
        {
            var colaborador = ColaboradorValido();
            var colaboradorTela = ColaboradorTela();
            var enquadramento = ColaboradorEnquadramentoFuncionalBuilder
                .CriarUmNovaColaboradorEnquadramentoFuncional()
                .ComCargo(Cargo())
                .Criar();
            colaboradorTela.TipoConselhoValorID = ETipoConselho.OAB;
            colaboradorTela.Enquadramentos.Add(enquadramento);
            colaboradorTela.ColaboradorEnquadramentoFuncionalID = null;
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Editar(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Enquadramento_Funcional_Com_Data_De_Início_Futura_Não_Deve_Permitir_Editar_Colaborador()
        {
            var colaborador = ColaboradorValido();
            var colaboradorTela = ColaboradorTela();
            var enquadramento = ColaboradorEnquadramentoFuncionalBuilder
                .CriarUmNovaColaboradorEnquadramentoFuncional()
                .ComDataInicio(Today.AddDays(1))
                .ComCargo(Cargo())
                .Criar();
            colaboradorTela.TipoConselhoValorID = ETipoConselho.OAB;
            colaboradorTela.Enquadramentos.Add(enquadramento);
            colaboradorTela.ColaboradorEnquadramentoFuncionalID = null;
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Editar(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Enquadramento_Funcional_Com_Cargo_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Editar_Colaborador()
        {
            var colaborador = ColaboradorValido();
            var colaboradorTela = ColaboradorTela();
            var enquadramento = ColaboradorEnquadramentoFuncionalBuilder
                .CriarUmNovaColaboradorEnquadramentoFuncional()
                .ComDataInicio(Today.AddMonths(-5))
                .ComCargo(Cargo())
                .Criar();
            colaboradorTela.TipoConselhoValorID = ETipoConselho.OAB;
            colaboradorTela.Enquadramentos.Add(enquadramento);
            colaboradorTela.ColaboradorEnquadramentoFuncionalID = null;
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Editar(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Enquadramento_Funcional_Com_Cargo_Que_Não_Esteja_Ativo_Não_Deve_Permitir_Editar_Colaborador()
        {
            var colaborador = ColaboradorValido();
            var cargo = Cargo();
            cargo.SituacaoValorID = ESituacaoCargo.CANCELADO;
            var colaboradorTela = ColaboradorTela();
            var enquadramento = ColaboradorEnquadramentoFuncionalBuilder
                .CriarUmNovaColaboradorEnquadramentoFuncional()
                .ComDataInicio(Today.AddMonths(-5))
                .ComCargo(cargo)
                .Criar();
            colaboradorTela.TipoConselhoValorID = ETipoConselho.OAB;
            colaboradorTela.Enquadramentos.Add(enquadramento);
            colaboradorTela.ColaboradorEnquadramentoFuncionalID = null;
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(cargo);
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Editar(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Colaborador_Realizado_Os_Campos_Preennchidos_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var colaborador = ColaboradorValido();
            var lotacao = Area();
            var colaboradorTela = ColaboradorTela();
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(lotacao);
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Editar(colaboradorTela, _usuarioLogado);

            Assert.True(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
            Assert.AreEqual(colaboradorTela.Matricula, colaborador.Matricula);
            Assert.AreEqual(colaboradorTela.Efetivo, colaborador.Efetivo);
            Assert.AreEqual(colaboradorTela.DataValidade, colaborador.DataValidade);
            Assert.AreEqual(colaboradorTela.TipoConselhoValorID, colaborador.TipoConselhoValorID);
            Assert.AreEqual(colaboradorTela.NumeroConselho, colaborador.NumeroConselho);
            Assert.True(colaboradorTela.PessoaFisica.PessoasAreas.All(l => colaborador.PessoaFisica.PessoasAreas.Any(x => x.AreaID == l.AreaID && x.DataInicio == l.DataInicio && x.Ramais.Count == l.Ramais.Count)));
        }

        [Test]
        public void Dado_Editar_Colaborador_Realizado_O_Colaborador_Deve_Possuir_Histórico()
        {
            var colaborador = ColaboradorValido();
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Editar(ColaboradorTela(), _usuarioLogado);

            Assert.True(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
            Assert.True(colaborador.Historicos.Any());
        }

        [Test]
        public void Dado_Editar_Colaborador_Realizado_O_Colaborador_Deve_Possuir_Lotações_Ativas()
        {
            var colaborador = ColaboradorValido();
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Editar(ColaboradorTela(), _usuarioLogado);

            Assert.True(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
            Assert.True(colaborador.PessoaFisica.PessoasAreas.Any() && colaborador.PessoaFisica.PessoasAreasValidas.Any());
        }

        [Test]
        public void Ao_Finalizar_Uma_Lotação_O_Colaborador_Deve_Possuir_Lotações_Finalizada()
        {
            var colaborador = ColaboradorValido();
            
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID((int)EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO)
                .ComDescricao(EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO.Descricao())
                .Criar();

            var pessoaArea = PessoaAreaBuilder.CriarUmaNovaPessoaArea()
                .ComArea(area)
                .ComPessoaAreaID(99)
                .ComCargoID(8)
                .ComDataInicio(Today)
                .Criar();
            colaborador.PessoaFisica.PessoasAreas.Add(pessoaArea);

            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.FinalizarLotacao(1,99, _usuarioLogado);

            Assert.True(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
            Assert.True(colaborador.PessoaFisica.PessoasAreas.Any());
            Assert.True(colaborador.PessoaFisica.PessoasAreasValidas.Any());
            Assert.True(colaborador.PessoaFisica.PessoasAreas.Any(c => c.DataFinal.HasValue &&  c.DataFinal.Value.Date == Today));
        }

        [Test]
        public void Ao_Adicionado_Uma_Nova_Lotação_O_Colaborador_Deve_Possuir_O_Total_De_Lotações_Ativas_Anteriores_Mais_Uma()
        {
            var colaborador = ColaboradorValido();
            
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID((int)EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO)
                .ComDescricao(EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO.Descricao())
                .Criar();

            var pessoaArea = PessoaAreaBuilder.CriarUmaNovaPessoaArea()
                .ComArea(area)
                .ComCargoID(8)
                .ComDataInicio(Today)
                .Criar();

            
            var totalLotacoesAtivasFinal = colaborador.PessoaFisica.PessoasAreasValidas.Count() + 1;
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.AtualizarInserirLotacao(1,pessoaArea, _usuarioLogado);

            Assert.True(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
            Assert.AreEqual(totalLotacoesAtivasFinal, colaborador.PessoaFisica.PessoasAreasValidas.Count());
        }

        [Test]
        public void Dado_Editar_Colaborador_Realizado_O_Colaborador_Deve_Possuir_Enquadramento_Ativo()
        {
            var colaborador = ColaboradorValido();
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Editar(ColaboradorTela(), _usuarioLogado);

            Assert.True(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
            Assert.True(colaborador.Enquadramentos.Any() && colaborador.Enquadramentos.All(l => l.SituacaoValorID == ESituacaoColaboradorEnquadramentoFuncional.ATIVO));
            Assert.AreEqual(colaborador.EnquadramentosAtivos.Last(), colaborador.EnquadramentoFuncional);
        }

        [Test]
        public void Dado_Editar_Colaborador_Realizado_Em_Que_O_Enquadramento_Anterior_Tenha_Sido_Excluído_O_Colaborador_Deve_Possuir_Enquadramentos_Ativo_E_O_Anterior_Deve_Ser_Cancelado()
        {
            var colaborador = ColaboradorValido();
            var colaboradorEnquadramentoFuncionalID = colaborador.ColaboradorEnquadramentoFuncionalID;
            var colaboradorTela = ColaboradorTela();
            var enquadramento = ColaboradorEnquadramentoFuncionalBuilder
                .CriarUmNovaColaboradorEnquadramentoFuncional()
                .ComDataInicio(Today.AddMonths(-5))
                .ComCargo(Cargo())
                .Criar();
            colaboradorTela.Enquadramentos.Add(enquadramento);
            colaboradorTela.ColaboradorEnquadramentoFuncionalID = null;
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Editar(colaboradorTela, _usuarioLogado);

            Assert.True(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
            Assert.True(colaborador.EnquadramentosAtivos.Any());
            Assert.True(colaborador.Enquadramentos.Any(e => e.ColaboradorEnquadramentoFuncionalID == colaboradorEnquadramentoFuncionalID && e.SituacaoValorID == ESituacaoColaboradorEnquadramentoFuncional.CANCELADO));
            Assert.AreEqual(colaborador.EnquadramentosAtivos.Last(), colaborador.EnquadramentoFuncional);
        }

        [Test]
        public void Dado_Editar_Colaborador_Realizado_O_Colaborador_Deve_Possuir_Histórico_Valido()
        {
            var colaborador = ColaboradorValido();
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.Matricula = 258741;
            colaboradorTela.TipoConselhoValorID = ETipoConselho.OAB;
            colaboradorTela.NumeroConselho = "OAB/321";
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Editar(colaboradorTela, _usuarioLogado);

            Assert.True(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
            Assert.True(colaborador.Historicos.Any(h => h.AcaoValorID == EAcaoColaborador.Alterado
                && h.Matricula == colaboradorTela.Matricula
                && h.Efetivo == colaboradorTela.Efetivo
                && h.DataValidade == colaboradorTela.DataValidade
                && h.TipoConselhoValorID == colaboradorTela.TipoConselhoValorID
                && h.NumeroConselho == colaboradorTela.NumeroConselho));
        }

        private Colaborador ColaboradorTela()
        {
            var pessoaArea = PessoaAreaBuilder.CriarUmaNovaPessoaArea()
                .ComArea(Area())
                .ComCargo(Cargo())
                .ComPessoaAreaID(147)
                .ComDataInicio(Today.AddDays(-15))
                .ComUsuarioCadastroID(15)
                .ComDataCadastro(Now.AddDays(-15))
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(147)
                .ComCpfCnpj("99999999999")
                .ComNome("Pessoa Física")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();

            pessoaArea.Pessoa = pessoaFisica;


            return ColaboradorBuilder
                .CriarUmNovoColaborador()
                .ComMatricula(144421001)
                .ComPessoaFisica(pessoaFisica)
                .ComColaboradorEnquadramentoFuncionalID(ColaboradorValido().EnquadramentoFuncional.ColaboradorEnquadramentoFuncionalID)
                .ComDataValidade(Today.AddDays(10))
                .ComTipoConselho(ETipoConselho.CRC)
                .ComNumeroConselho("CRC/321")
                .Criar();
        }
        private Colaborador ColaboradorValido()
        {
            var pessoaArea = PessoaAreaBuilder.CriarUmaNovaPessoaArea()
                .ComArea(Area())
                .ComCargo(Cargo())
                .ComPessoaAreaID(147)
                .ComDataInicio(Today.AddDays(-15))
                .ComUsuarioCadastroID(15)
                .ComDataCadastro(Now.AddDays(-15))
                .Criar();

            var enquadramento = ColaboradorEnquadramentoFuncionalBuilder
                .CriarUmNovaColaboradorEnquadramentoFuncional()
                .ComColaboradorEnquadramentoFuncionalID(1574269)
                .ComDataInicio(Today.AddMonths(-5))
                .ComCargo(Cargo())
                .ComSituacao(ESituacaoColaboradorEnquadramentoFuncional.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(147)
                .ComCpfCnpj("99999999999")
                .ComNome("Pessoa Física")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .AdicionarPessoaArea(pessoaArea)
                .Criar();

            pessoaArea.Pessoa = pessoaFisica;

            return ColaboradorBuilder
                .CriarUmNovoColaborador()
                .ComColaboradorID(1)
                .ComPessoaFisica(pessoaFisica)
                .ComEnquadramentoFuncional(enquadramento)
                .AdicionarEnquadramentoFuncional(enquadramento)
                .SendoEfetivo()
                .ComMatricula(123)
                .ComTipoConselho(ETipoConselho.CRC)
                .ComNumeroConselho("321")
                .ComSituacao(ESituacaoColaborador.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
        }
        private Area Area()
        {
            return AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID((int)EArea.SETOR_DE_DESENVOLVIMENTO_DE_SISTEMAS)
                .ComDescricao(EArea.SETOR_DE_DESENVOLVIMENTO_DE_SISTEMAS.Descricao())
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();
        }
        private Cargo Cargo()
        {
            var tipoConselhoCRC = ValorBuilder
                .CriarUmNovoValor()
                .ComValorID((int)ETipoConselho.CRC)
                .ComDescricao(ETipoConselho.CRC.Descricao())
                .Criar();
            return CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoID((int)ECargo.CONTADOR)
                .ComNome(ECargo.CONTADOR.Descricao())
                .ComSituacao(ESituacaoCargo.ATIVO)
                .AdicionarTipoConselho(tipoConselhoCRC)
                .Criar();
        }
    }
}