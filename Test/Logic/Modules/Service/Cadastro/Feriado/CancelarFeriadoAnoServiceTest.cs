namespace Test.Logic.Modules.Service.Cadastro.Feriado
{
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Cadastro;
    using Moq;
    using NUnit.Framework;
    using Builders.Cadastro;
    using static System.DateTime;
    using System.Linq;

    public partial class FeriadoServiceTest
    {
        private const int _feriAnoCancelarID = 10;

        [Test]
        public void Dado_Cancelar_Feriado_Ano_Em_Que_O_Feriado_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var feriado = _service.CancelarFeriadoAno(1, _feriAnoCancelarID, _usuarioLogado);

            Assert.False(feriado.EhValido, feriado.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Feriado_Ano_Em_Que_O_Feriado_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var feriado = FeriadoValidoParaCancelarFeriadoAno();
            feriado.SituacaoValorID = ESituacao.CANCELADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(feriado);

            feriado = _service.CancelarFeriadoAno(feriado.FeriadoID, _feriAnoCancelarID, _usuarioLogado);

            Assert.False(feriado.EhValido, feriado.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Feriado_Ano_Em_Que_O_Feriado_Possua_Dia_Deve_Retornar_Quebra_De_Regra()
        {
            var feriado = FeriadoValidoParaCancelarFeriadoAno();
            feriado.Dia = Today.Day;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(feriado);

            feriado = _service.CancelarFeriadoAno(feriado.FeriadoID, _feriAnoCancelarID, _usuarioLogado);

            Assert.False(feriado.EhValido, feriado.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Feriado_Ano_Em_Que_O_Feriado_Possua_Mês_Deve_Retornar_Quebra_De_Regra()
        {
            var feriado = FeriadoValidoParaCancelarFeriadoAno();
            feriado.Mes = (EMes)Today.Month;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(feriado);

            feriado = _service.CancelarFeriadoAno(feriado.FeriadoID, _feriAnoCancelarID, _usuarioLogado);

            Assert.False(feriado.EhValido, feriado.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Feriado_Ano_Em_Que_O_Feriado_Ano_Não_Seja_Do_Feriado_Deve_Retornar_Quebra_De_Regra()
        {
            var feriado = FeriadoValidoParaCancelarFeriadoAno();
            feriado.FeriadosAno.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(feriado);

            feriado = _service.CancelarFeriadoAno(feriado.FeriadoID, _feriAnoCancelarID, _usuarioLogado);

            Assert.False(feriado.EhValido, feriado.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Feriado_Ano_Em_Que_O_Feriado_Ano_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var feriado = FeriadoValidoParaCancelarFeriadoAno();
            feriado.FeriadosAno.First(f => f.FeriadoAnoID == _feriAnoCancelarID).SituacaoValorID = ESituacaoFeriadoAno.CANCELADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(feriado);

            feriado = _service.CancelarFeriadoAno(feriado.FeriadoID, _feriAnoCancelarID, _usuarioLogado);

            Assert.False(feriado.EhValido, feriado.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Feriado_Ano_Em_Que_Todas_As_Regras_De_Negócio_Sejam_Atendidas_Não_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(FeriadoValidoParaCancelarFeriadoAno());

            var feriado = _service.CancelarFeriadoAno(1, _feriAnoCancelarID, _usuarioLogado);

            Assert.True(feriado.EhValido, feriado.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelar_Feriado_Ano_Realizado_A_Situação_Do_Feriado_Ano_Deve_Ser_Cancelado()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(FeriadoValidoParaCancelarFeriadoAno());

            var feriado = _service.CancelarFeriadoAno(1, _feriAnoCancelarID, _usuarioLogado);

            Assert.True(feriado.EhValido, feriado.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoFeriadoAno.CANCELADO, feriado.FeriadosAno.First(f => f.FeriadoAnoID == _feriAnoCancelarID).SituacaoValorID);
        }

        [Test]
        public void Dado_Cancelar_Feriado_Ano_Realizado_Os_Campos_De_Atualização_Do_Feriado_Ano_Devem_Estar_Preenchidos()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(FeriadoValidoParaCancelarFeriadoAno());

            var feriado = _service.CancelarFeriadoAno(1, _feriAnoCancelarID, _usuarioLogado);

            var feriadoAno = feriado.FeriadosAno.First(f => f.FeriadoAnoID == _feriAnoCancelarID);
            Assert.True(feriado.EhValido, feriado.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, feriadoAno.DataAtualizacao?.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, feriadoAno.UsuarioAtualizacaoID);
        }

        private Feriado FeriadoValidoParaCancelarFeriadoAno()
        {
            var feriadoAno = FeriadoAnoBuilder
                .CriarUmNovoFeriadoAno()
                .ComFeriadoAnoID(_feriAnoCancelarID)
                .ComSituacao(ESituacaoFeriadoAno.ATIVO)
                .ComAno(Today.Year)
                .ComMes((EMes)Today.Month)
                .ComDia(Today.Day)
                .ComJustificativa("Teste")
                .Criar();
            return FeriadoBuilder
                .CriarUmNovoFeriado()
                .ComFeriadoID(1)
                .AdicionrFeriadoAno(feriadoAno)
                .ComSituacao(ESituacao.ATIVO)
                .ComTipo(EFeriado.SEM_EXPEDIENTE)
                .ComNome(EFeriado.SEM_EXPEDIENTE.Descricao())
                .Criar();
        }
    }
}