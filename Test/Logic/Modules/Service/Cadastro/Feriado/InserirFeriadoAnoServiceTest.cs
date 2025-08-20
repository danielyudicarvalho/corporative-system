namespace Test.Logic.Modules.Service.Cadastro.Feriado
{
    using Builders.Cadastro;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Cadastro;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    public partial class FeriadoServiceTest
    {
        private readonly DateTime _dataNovoPontoFacultativo = new DateTime(2021, (int)EMes.NOVEMBRO, 1);
        private const string _justificativoNovoPontoFacultativo = "Teste";

        [Test]
        public void Dado_Inserir_Feriado_Ano_Em_Que_O_Feriado_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _repository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _repository.Setup(_ => _.EhFeriado(It.IsAny<DateTime>())).Returns(false);

            var feriado = _service.InserirFeriadoAno(1, _dataNovoPontoFacultativo, _justificativoNovoPontoFacultativo, _usuarioLogado);

            Assert.False(feriado.EhValido, feriado.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Feriado_Ano_Em_Que_O_Feriado_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var feriado = FeriadoValidoParaAdicionarFeriadoAno();
            feriado.SituacaoValorID = ESituacao.CANCELADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(feriado);
            _repository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _repository.Setup(_ => _.EhFeriado(It.IsAny<DateTime>())).Returns(false);

            feriado = _service.InserirFeriadoAno(feriado.FeriadoID, _dataNovoPontoFacultativo, _justificativoNovoPontoFacultativo, _usuarioLogado);

            Assert.False(feriado.EhValido, feriado.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Feriado_Ano_Em_Que_O_Feriado_Possua_Dia_Deve_Retornar_Quebra_De_Regra()
        {
            var feriado = FeriadoValidoParaAdicionarFeriadoAno();
            feriado.Dia = Today.Day;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(feriado);
            _repository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _repository.Setup(_ => _.EhFeriado(It.IsAny<DateTime>())).Returns(false);

            feriado = _service.InserirFeriadoAno(feriado.FeriadoID, _dataNovoPontoFacultativo, _justificativoNovoPontoFacultativo, _usuarioLogado);

            Assert.False(feriado.EhValido, feriado.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Feriado_Ano_Em_Que_O_Feriado_Possua_Mês_Deve_Retornar_Quebra_De_Regra()
        {
            var feriado = FeriadoValidoParaAdicionarFeriadoAno();
            feriado.Mes = (EMes)Today.Month;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(feriado);
            _repository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _repository.Setup(_ => _.EhFeriado(It.IsAny<DateTime>())).Returns(false);

            feriado = _service.InserirFeriadoAno(feriado.FeriadoID, _dataNovoPontoFacultativo, _justificativoNovoPontoFacultativo, _usuarioLogado);

            Assert.False(feriado.EhValido, feriado.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Feriado_Ano_Em_Que_A_Data_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(FeriadoValidoParaAdicionarFeriadoAno());
            _repository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _repository.Setup(_ => _.EhFeriado(It.IsAny<DateTime>())).Returns(false);

            var feriado = _service.InserirFeriadoAno(1, MinValue, _justificativoNovoPontoFacultativo, _usuarioLogado);

            Assert.False(feriado.EhValido, feriado.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Feriado_Ano_Em_Que_A_Data_Não_Seja_Dia_Útil_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(FeriadoValidoParaAdicionarFeriadoAno());
            _repository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(false);
            _repository.Setup(_ => _.EhFeriado(It.IsAny<DateTime>())).Returns(false);

            var feriado = _service.InserirFeriadoAno(1, _dataNovoPontoFacultativo, _justificativoNovoPontoFacultativo, _usuarioLogado);

            Assert.False(feriado.EhValido, feriado.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Feriado_Ano_Em_Que_A_Data_Seja_Feriado_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(FeriadoValidoParaAdicionarFeriadoAno());
            _repository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _repository.Setup(_ => _.EhFeriado(It.IsAny<DateTime>())).Returns(true);

            var feriado = _service.InserirFeriadoAno(1, _dataNovoPontoFacultativo, _justificativoNovoPontoFacultativo, _usuarioLogado);

            Assert.False(feriado.EhValido, feriado.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Feriado_Ano_Em_Que_O_Feriado_Já_Possua_Feriado_Ano_Ativo_Para_A_Data_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var feriado = FeriadoValidoParaAdicionarFeriadoAno();
            var feriadoAno = FeriadoAnoBuilder
                .CriarUmNovoFeriadoAno()
                .ComAno(_dataNovoPontoFacultativo.Year)
                .ComMes((EMes)_dataNovoPontoFacultativo.Month)
                .ComDia(_dataNovoPontoFacultativo.Day)
                .ComJustificativa("Teste")
                .ComSituacao(ESituacaoFeriadoAno.ATIVO)
                .Criar();
            feriado.FeriadosAno.Add(feriadoAno);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(feriado);
            _repository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _repository.Setup(_ => _.EhFeriado(It.IsAny<DateTime>())).Returns(false);

            feriado = _service.InserirFeriadoAno(feriado.FeriadoID, _dataNovoPontoFacultativo, _justificativoNovoPontoFacultativo, _usuarioLogado);

            Assert.False(feriado.EhValido, feriado.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Feriado_Ano_Em_Que_O_Feriado_Não_Possua_Feriado_Ano_Ativo_Para_A_Data_Informada_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var feriado = FeriadoValidoParaAdicionarFeriadoAno();
            var feriadoAno = FeriadoAnoBuilder
                .CriarUmNovoFeriadoAno()
                .ComAno(_dataNovoPontoFacultativo.Year)
                .ComMes((EMes)_dataNovoPontoFacultativo.Month)
                .ComDia(_dataNovoPontoFacultativo.Day)
                .ComJustificativa("Teste")
                .ComSituacao(ESituacaoFeriadoAno.CANCELADO)
                .Criar();
            feriado.FeriadosAno.Add(feriadoAno);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(feriado);
            _repository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _repository.Setup(_ => _.EhFeriado(It.IsAny<DateTime>())).Returns(false);

            feriado = _service.InserirFeriadoAno(feriado.FeriadoID, _dataNovoPontoFacultativo, _justificativoNovoPontoFacultativo, _usuarioLogado);

            Assert.True(feriado.EhValido, feriado.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Feriado_Ano_Em_Que_Todas_As_Regras_De_Negócio_Sejam_Atendidas_Não_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(FeriadoValidoParaAdicionarFeriadoAno());
            _repository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _repository.Setup(_ => _.EhFeriado(It.IsAny<DateTime>())).Returns(false);

            var feriado = _service.InserirFeriadoAno(1, _dataNovoPontoFacultativo, _justificativoNovoPontoFacultativo, _usuarioLogado);

            Assert.True(feriado.EhValido, feriado.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Feriado_Ano_Realizado_O_Feriado_Deve_Possuir_Feriado_Ano_Ativo_Para_A_Data_Informada()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(FeriadoValidoParaAdicionarFeriadoAno());
            _repository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _repository.Setup(_ => _.EhFeriado(It.IsAny<DateTime>())).Returns(false);

            var feriado = _service.InserirFeriadoAno(1, _dataNovoPontoFacultativo, _justificativoNovoPontoFacultativo, _usuarioLogado);

            Assert.True(feriado.EhValido, feriado.ObterMensagensPorExtenso());
            Assert.True(feriado.FeriadosAno.Any(f => f.SituacaoValorID == ESituacaoFeriadoAno.ATIVO && f.ObterData() == _dataNovoPontoFacultativo && f.Justificativa == _justificativoNovoPontoFacultativo));
        }

        private Feriado FeriadoValidoParaAdicionarFeriadoAno()
        {
            return FeriadoBuilder
                .CriarUmNovoFeriado()
                .ComFeriadoID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComTipo(EFeriado.SEM_EXPEDIENTE)
                .ComNome(EFeriado.SEM_EXPEDIENTE.Descricao())
                .Criar();
        }
    }
}