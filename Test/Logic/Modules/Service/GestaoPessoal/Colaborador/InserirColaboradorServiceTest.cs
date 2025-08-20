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
    using global::Domain.Logic.Entities.Cadastro.PF;
    using global::Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class InserirColaboradorServiceTest : BaseColaboradorServiceTest
    {
        [Test]
        public void Dado_Colaborador_Que_Não_Tenha_Informado_Pessoa_Física_Não_Deve_Permitir_Inserir_Colaborador()
        {
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.PessoaFisicaID = 0;
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Seja_Efetivo_E_Não_Tenha_Informado_Matrícula_Não_Deve_Permitir_Inserir_Colaborador()
        {
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.Efetivo = true;
            colaboradorTela.DataValidade = null;
            colaboradorTela.Matricula = null;
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Matrícula_Já_Utilizada_Não_Deve_Permitir_Inserir_Colaborador()
        {
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.Matricula = 12574;
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            var colaborador = _service.Inserir(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Não_Tenha_Informado_Lotação_Não_Deve_Permitir_Inserir_Colaborador()
        {
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.PessoaFisica.PessoasAreas.Clear();
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        //[Test]
        //public void Dado_Colaborador_Que_Tenha_Informado_Lotação_Com_Área_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Inserir_Colaborador()
        //{
        //    _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
        //    _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
        //    _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
        //    _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
        //    _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
        //    _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

        //    var colaborador = _service.Inserir(ColaboradorTela(), _usuarioLogado);

        //    Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        //}

        //[Test]
        //public void Dado_Colaborador_Que_Tenha_Informado_Lotação_Com_Área_Que_Não_Esteja_Ativa_Não_Deve_Permitir_Inserir_Colaborador()
        //{
        //    var area = Area();
        //    area.SituacaoValorID = ESituacaoArea.CANCELADA;
        //    _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
        //    _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);
        //    _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
        //    _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
        //    _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
        //    _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

        //    var colaborador = _service.Inserir(ColaboradorTela(), _usuarioLogado);

        //    Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        //}

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Lotação_Sem_Data_De_Início_Não_Deve_Permitir_Inserir_Colaborador()
        {
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.PessoaFisica.PessoasAreas.First().DataInicio = MinValue;
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Lotação_Com_Data_De_Início_Futura_Não_Deve_Permitir_Inserir_Colaborador()
        {
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.PessoaFisica.PessoasAreas.First().DataInicio = Today.AddDays(1);
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Lotação_Duplicada_Não_Deve_Permitir_Inserir_Colaborador()
        {
            var colaboradorTela = ColaboradorTela();
            var lotacao = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComCargoID(ECargo.PROGRAMADOR.ToInt16())
                .ComAreaID((int)EArea.SETOR_DE_DESENVOLVIMENTO_DE_SISTEMAS)
                .ComDataInicio(Today.AddYears(-1))
                .Criar();
            colaboradorTela.PessoaFisica.PessoasAreas.Add(lotacao);
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Ramal_Que_Pertenca_A_Area_Da_Lotação_Informada_Não_Deve_Permitir_Inserir_Colaborador()
        {
            var lotacao = Area();
            var colaboradorTela = ColaboradorTela();
            var ramal = ColaboradorAreaLotacaoRamalBuilder
                .CriarUmNovaColaboradorAreaLotacaoRamal()
                .ComRamal(123)
                .Criar();
            colaboradorTela.PessoaFisica.PessoasAreas.First().Ramais.Add(ramal);
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(true);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(lotacao);
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Ramal_Duplicado_Não_Deve_Permitir_Inserir_Duplicado()
        {
            var colaboradorTela = ColaboradorTela();
            var ramal1 = ColaboradorAreaLotacaoRamalBuilder
                .CriarUmNovaColaboradorAreaLotacaoRamal()
                .ComRamal(123)
                .Criar();
            var ramal2 = ColaboradorAreaLotacaoRamalBuilder
                .CriarUmNovaColaboradorAreaLotacaoRamal()
                .ComRamal(123)
                .Criar();
            colaboradorTela.PessoaFisica.PessoasAreas.First().Ramais.Add(ramal1);
            colaboradorTela.PessoaFisica.PessoasAreas.First().Ramais.Add(ramal2);
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
            
        }

        [Test]
        public void Dado_Colaborador_Que_Seja_Efetivo_E_Tenha_Informado_Data_De_Validade_Não_Deve_Permitir_Inserir_Colaborador()
        {
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.Efetivo = true;
            colaboradorTela.Matricula = 159753;
            colaboradorTela.DataValidade = Today.AddDays(10);
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Não_Seja_Efetivo_E_Não_Tenha_Informado_Data_De_Validade_Não_Deve_Permitir_Inserir_Colaborador()
        {
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.DataValidade = null;
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Não_Seja_Efetivo_E_Tenha_Informado_Data_De_Validade_Passada_Não_Deve_Permitir_Inserir_Colaborador()
        {
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.DataValidade = Today.AddDays(-1);
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Enquadramento_Funcional_Com_Cargo_Que_Não_Necessite_De_Info_Sobre_Conselho_E_Tenha_Informado_O_Tipo_Do_Conselho_Não_Deve_Permitir_Inserir_Colaborador()
        {
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.Enquadramentos.Last().CargoID = (int)ECargo.ADVOGADO;
            colaboradorTela.TipoConselhoValorID = ETipoConselho.CRC;
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Enquadramento_Funcional_Com_Cargo_Que_Não_Necessite_De_Info_Sobre_Conselho_E_Tenha_Informado_O_Número_Do_Conselho_Não_Deve_Permitir_Inserir_Colaborador()
        {
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.Enquadramentos.Last().CargoID = (int)ECargo.ADVOGADO;
            colaboradorTela.NumeroConselho = "OAB/123";
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Enquadramento_Funcional_Com_Cargo_Que_Necessite_De_Info_Sobre_Conselho_E_Não_Tenha_Informado_O_Tipo_Do_Conselho_Não_Deve_Permitir_Inserir_Colaborador()
        {
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.Enquadramentos.Last().CargoID = (int)ECargo.ADVOGADO;
            colaboradorTela.NumeroConselho = "OAB/123";
            var tipoConselhoCRC = ValorBuilder
                .CriarUmNovoValor()
                .ComValorID((int)ETipoConselho.CRC)
                .ComDescricao(ETipoConselho.CRC.Descricao())
                .Criar();
            var cargo = Cargo();
            cargo.TiposConselho.Add(tipoConselhoCRC);
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(cargo);
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Enquadramento_Funcional_Com_Cargo_Que_Necessite_De_Info_Sobre_Conselho_E_Não_Tenha_Informado_O_Número_Do_Conselho_Não_Deve_Permitir_Inserir_Colaborador()
        {
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.Enquadramentos.Last().CargoID = (int)ECargo.ADVOGADO;
            colaboradorTela.TipoConselhoValorID = ETipoConselho.OAB;
            colaboradorTela.NumeroConselho = null;
            var tipoConselhoCRC = ValorBuilder
                .CriarUmNovoValor()
                .ComValorID((int)ETipoConselho.CRC)
                .ComDescricao(ETipoConselho.CRC.Descricao())
                .Criar();
            var cargo = Cargo();
            cargo.TiposConselho.Add(tipoConselhoCRC);
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(cargo);
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Enquadramento_Funcional_Sem_Data_De_Início_Não_Deve_Permitir_Inserir_Colaborador()
        {
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.Enquadramentos.Last().DataInicio = MinValue;
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Enquadramento_Funcional_Com_Data_De_Início_Futura_Não_Deve_Permitir_Inserir_Colaborador()
        {
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.Enquadramentos.Last().DataInicio = Today.AddDays(1);
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(colaboradorTela, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Enquadramento_Funcional_Com_Cargo_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Inserir_Colaborador()
        {
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(ColaboradorTela(), _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Enquadramento_Funcional_Com_Cargo_Que_Não_Esteja_Ativo_Não_Deve_Permitir_Inserir_Colaborador()
        {
            var cargo = Cargo();
            cargo.SituacaoValorID = ESituacaoCargo.CANCELADO;
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(cargo);
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(ColaboradorTela(), _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Tenha_Informado_Pessoa_Física_Já_Cadastrada_Como_Colaborador_Não_Deve_Permitir_Inserir_Colaborador()
        {
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(ColaboradorTela(), _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Colaborador_Realizado_O_Campo_SituaçãoValorID_Deve_Ser_Ativo()
        {
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(ColaboradorTela(), _usuarioLogado);

            Assert.True(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoColaborador.ATIVO, colaborador.SituacaoValorID);
        }

        [Test]
        public void Dado_Inserir_Colaborador_Realizado_Os_Campos_Preennchidos_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.Enquadramentos.Last().CargoID = (int)ECargo.ADVOGADO;
            colaboradorTela.TipoConselhoValorID = ETipoConselho.OAB;
            colaboradorTela.NumeroConselho = "OAB/123";
            colaboradorTela.Efetivo = false;
            colaboradorTela.DataValidade = Today.AddDays(10);
            var tipoConselhoOAB = ValorBuilder
                .CriarUmNovoValor()
                .ComValorID((int)ETipoConselho.OAB)
                .ComDescricao(ETipoConselho.OAB.Descricao())
                .Criar();
            var cargo = Cargo();
            cargo.TiposConselho.Add(tipoConselhoOAB);
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(cargo);
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(colaboradorTela, _usuarioLogado);

            Assert.True(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
            Assert.AreEqual(colaboradorTela.PessoaFisicaID, colaborador.PessoaFisicaID);
            Assert.AreEqual(colaboradorTela.Matricula, colaborador.Matricula);
            Assert.AreEqual(colaboradorTela.Efetivo, colaborador.Efetivo);
            Assert.AreEqual(colaboradorTela.DataValidade, colaborador.DataValidade);
            Assert.AreEqual(colaboradorTela.TipoConselhoValorID, colaborador.TipoConselhoValorID);
            Assert.AreEqual(colaboradorTela.NumeroConselho, colaborador.NumeroConselho);
            Assert.True(colaboradorTela.PessoaFisica.PessoasAreas.All(l => colaborador.PessoaFisica.PessoasAreasValidas.Any(x => x.AreaID == l.AreaID && x.DataInicio == l.DataInicio && x.Ramais.Count == l.Ramais.Count)));
        }

        [Test]
        public void Dado_Inserir_Colaborador_Realizado_O_Colaborador_Deve_Possuir_Histórico()
        {
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(ColaboradorTela(), _usuarioLogado);

            Assert.True(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
            Assert.True(colaborador.Historicos.Any());
        }

        [Test]
        public void Ao_Inserir_Colaborador_Cuja_Pessoa_Fisica_Nao_Estiver_Ativa_A_Mesma_Deve_Ser_Ativada()
        {
            var pessoaBD = PessoaFisica();
            pessoaBD.SituacaoValorID = ESituacaoPessoa.PENDENTE;

            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaBD);
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(ColaboradorTela(), _usuarioLogado);

            Assert.True(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoPessoa.ATIVO,colaborador.PessoaFisica.SituacaoValorID);
            Assert.True(colaborador.Historicos.Any());
        }


        [Test]
        public void Dado_Inserir_Colaborador_Realizado_O_Colaborador_Deve_Possuir_Lotações_Ativas()
        {
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(ColaboradorTela(), _usuarioLogado);

            Assert.True(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
            Assert.True(colaborador.PessoaFisica.PessoasAreas.Any() && colaborador.PessoaFisica.PessoasAreasValidas.Any());
        }

        [Test]
        public void Dado_Inserir_Colaborador_Realizado_O_Colaborador_Deve_Possuir_Enquadramentos_Ativos()
        {
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(ColaboradorTela(), _usuarioLogado);

            Assert.True(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
            Assert.True(colaborador.Enquadramentos.Any() && colaborador.Enquadramentos.All(l => l.SituacaoValorID == ESituacaoColaboradorEnquadramentoFuncional.ATIVO));
            Assert.AreEqual(colaborador.EnquadramentosAtivos.Last(), colaborador.EnquadramentoFuncional);
        }

        [Test]
        public void Dado_Inserir_Colaborador_Realizado_O_Colaborador_Deve_Possuir_Histórico_Valido()
        {
            var colaboradorTela = ColaboradorTela();
            colaboradorTela.Enquadramentos.Last().CargoID = (int)ECargo.ADVOGADO;
            colaboradorTela.TipoConselhoValorID = ETipoConselho.OAB;
            colaboradorTela.NumeroConselho = "OAB/123";
            colaboradorTela.Efetivo = false;
            colaboradorTela.DataValidade = Today.AddDays(10);
            var tipoConselhoOAB = ValorBuilder
                .CriarUmNovoValor()
                .ComValorID((int)ETipoConselho.OAB)
                .ComDescricao(ETipoConselho.OAB.Descricao())
                .Criar();
            var cargo = Cargo();
            cargo.TiposConselho.Add(tipoConselhoOAB);
            _areaRepository.Setup(_ => _.ExisteAreaAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Area());
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(cargo);
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.ColaboradorJaFoiCadastrado(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _repository.Setup(_ => _.MatriculaJaFoiUtilizada(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var colaborador = _service.Inserir(colaboradorTela, _usuarioLogado);

            Assert.True(colaborador.Historicos.Any(h => h.AcaoValorID == EAcaoColaborador.Novo
                && h.PessoaFisicaID == colaborador.PessoaFisicaID
                && h.Matricula == colaborador.Matricula
                && h.Efetivo == colaborador.Efetivo
                && h.DataValidade == colaborador.DataValidade
                && h.TipoConselhoValorID == colaborador.TipoConselhoValorID
                && h.NumeroConselho == colaborador.NumeroConselho
                && h.SituacaoValorID == colaborador.SituacaoValorID));
        }

        private Colaborador ColaboradorTela()
        {
            var lotacao = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComCargoID(ECargo.PROGRAMADOR.ToInt16())
                .ComAreaID((int)EArea.SETOR_DE_DESENVOLVIMENTO_DE_SISTEMAS)
                .ComDataInicio(Today.AddYears(-1))
                .Criar();
            var enquadramento = ColaboradorEnquadramentoFuncionalBuilder
                .CriarUmNovaColaboradorEnquadramentoFuncional()
                .ComDataInicio(Today.AddMonths(-5))
                .ComCargoID((int)ECargo.SUPERVISOR)
                .Criar();

            var pf = PessoaFisicaBuilder.CriarUmaNovaPessoaFisica()
                .ComPessoa(PessoaBuilder.CriarUmaNovaPessoa().ComPessoaID(159).Criar())
                .AdicionarPessoaArea(lotacao)
                .Criar();

            return ColaboradorBuilder
                .CriarUmNovoColaborador()
                .ComPessoaFisica(pf)
                .ComDataValidade(Today.AddDays(10))
                .AdicionarEnquadramentoFuncional(enquadramento)
                .Criar();
        }
        private PessoaFisica PessoaFisica()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(147)
                .ComCpfCnpj("99999999999")
                .ComNome("Pessoa Física")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            return PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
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
            return CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoID((int)ECargo.SUPERVISOR)
                .ComNome(ECargo.SUPERVISOR.Descricao())
                .ComSituacao(ESituacaoCargo.ATIVO)
                .Criar();
        }
    }
}