namespace Test.Logic.Modules.Service.Cadastro.Calendario
{
    using System;
    using global::Domain.Logic.ConstantTypes;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.Cadastro;
    public partial class CalendarioTest
    {
        [Test]
        public void Ao_Inserir_Um_Calendario_E_Ja_Existir_Um_Com_A_Situacao_Diferente_De_Cancelado_Para_O_Mesmo_Periodo_E_Tipo_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(true);

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario().ComDataInicio(DateTime.Today)
                .ComDataFim(DateTime.Today.AddDays(15)).ComTipoCalendarioValorID(ETipoCalendario.Permanente).Criar();

            var calendario = service.Inserir(calendarioView, usuarioLogado);

            Assert.False(calendario.EhValido,calendario.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Calendario_E_Nao_Informar_A_Descricao_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(false);

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario()
                .ComDataInicio(DateTime.Today)
                .ComDataFim(DateTime.Today.AddDays(15))
                .ComTipoCalendarioValorID(ETipoCalendario.Permanente).Criar();

            var calendario = service.Inserir(calendarioView, usuarioLogado);

            Assert.False(calendario.EhValido, calendario.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Calendario_E_Nao_Informar_A_Data_De_Inicio_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(false);

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario()
                .ComDescricao("Teste")
                .ComDataFim(DateTime.Today.AddDays(15))
                .ComTipoCalendarioValorID(ETipoCalendario.Permanente).Criar();

            var calendario = service.Inserir(calendarioView, usuarioLogado);

            Assert.False(calendario.EhValido, calendario.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Calendario_E_Nao_Informar_A_Data_De_Fim_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(false);

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario()
                .ComDescricao("Teste")
                .ComDataInicio(DateTime.Today.AddDays(15))
                .ComTipoCalendarioValorID(ETipoCalendario.Permanente).Criar();

            var calendario = service.Inserir(calendarioView, usuarioLogado);

            Assert.False(calendario.EhValido, calendario.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Calendario_E_A_Data_De_Inicio_For_Maior_Que_Data_De_Fim_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(false);

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario()
                .ComDescricao("Teste")
                .ComDataInicio(DateTime.Today.AddDays(15))
                .ComDataFim(DateTime.Today)
                .ComTipoCalendarioValorID(ETipoCalendario.Permanente).Criar();

            var calendario = service.Inserir(calendarioView, usuarioLogado);

            Assert.False(calendario.EhValido, calendario.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Calendario_E_Nao_Informar_O_Tipo_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(false);

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario()
                .ComDescricao("Teste")
                .ComDataInicio(DateTime.Today.AddDays(-15))
                .ComDataFim(DateTime.Today)
                .Criar();

            var calendario = service.Inserir(calendarioView, usuarioLogado);

            Assert.False(calendario.EhValido, calendario.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Inserir_Um_Calendario_Do_Tipo_Atualização_Cadastral_E_Nao_Informar_Nenhum_Perfil_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(false);

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario()
                .ComDescricao("Teste")
                .ComDataInicio(DateTime.Today.AddDays(-15))
                .ComDataFim(DateTime.Today)
                .ComTipoCalendarioValorID(ETipoCalendario.Atualização_Cadastral)
                .Criar();

            var calendario = service.Inserir(calendarioView, usuarioLogado);

            Assert.False(calendario.EhValido, calendario.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Calendario_Do_Tipo_Atualização_Cadastral_E_Informar_Perfil_Retornar_Sucesso()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(false);

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario()
                .ComDescricao("Teste")
                .ComDataInicio(DateTime.Today.AddDays(-15))
                .ComDataFim(DateTime.Today)
                .ComTipoCalendarioValorID(ETipoCalendario.Atualização_Cadastral)
                .AdicionarPerfil(1,5)
                .Criar();

            var calendario = service.Inserir(calendarioView, usuarioLogado);

            Assert.True(calendario.EhValido, calendario.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Inserir_Um_Calendario_Os_Valores_Devem_Corresponder_Aos_Informados()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(false);

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario()
                .ComDescricao("Teste")
                .ComDataInicio(DateTime.Today.AddDays(-15))
                .ComDataFim(DateTime.Today)
                .ComTipoCalendarioValorID(ETipoCalendario.Provisório)
                .Criar();

            var calendario = service.Inserir(calendarioView, usuarioLogado);

            Assert.True(calendario.EhValido, calendario.ObterMensagensPorExtenso());
            Assert.AreEqual(calendarioView.TipoCalendarioValorID, calendario.TipoCalendarioValorID);
            Assert.AreEqual(calendarioView.DataInicio, calendario.DataInicio);
            Assert.AreEqual(calendarioView.DataFim, calendario.DataFim);
            Assert.AreEqual(calendarioView.Descricao, calendario.Descricao);

        }

        [Test]
        public void Ao_Inserir_Um_Calendario_O_Mesmo_Deve_Ficar_Ativo()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(false);

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario()
                .ComDescricao("Teste")
                .ComDataInicio(DateTime.Today.AddDays(-15))
                .ComDataFim(DateTime.Today)
                .ComTipoCalendarioValorID(ETipoCalendario.Provisório)
                .Criar();

            var calendario = service.Inserir(calendarioView, usuarioLogado);

            Assert.True(calendario.EhValido, calendario.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCalendario.ATIVO, calendario.SituacaoValorID);
            Assert.AreEqual(usuarioLogado.UsuarioID, calendario.UsuarioCadastroID);
            Assert.AreEqual(DateTime.Today, calendario.DataCadastro.Date);
        }
    }
}
