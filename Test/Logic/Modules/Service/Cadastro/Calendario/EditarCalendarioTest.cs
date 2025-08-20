using System.Linq;

namespace Test.Logic.Modules.Service.Cadastro.Calendario
{
    using System;
    using global::Domain.Logic.ConstantTypes;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.Calendario;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Cadastro;
    using Test.Logic.Builders.Cadastro.Estrutura;
    public partial class CalendarioTest
    {
        [Test]
        public void Ao_Editar_Um_Calendario_E_Ja_Existir_Um_Com_A_Situacao_Diferente_De_Cancelado_Para_O_Mesmo_Periodo_E_Tipo_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(true);

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario().ComDataInicio(DateTime.Today)
                .ComDataFim(DateTime.Today.AddDays(15)).ComTipoCalendarioValorID(ETipoCalendario.Permanente).Criar();

            var calendario = service.Editar(calendarioView, usuarioLogado);

            Assert.False(calendario.EhValido,calendario.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Um_Calendario_E_Nao_For_Possivel_Obtelo_Na_Base_De_Dados_Quebra_De_Regra()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(false);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario().ComDataInicio(DateTime.Today)
                .ComDataFim(DateTime.Today.AddDays(15)).ComTipoCalendarioValorID(ETipoCalendario.Permanente).Criar();

            var calendario = service.Editar(calendarioView, usuarioLogado);

            Assert.False(calendario.EhValido, calendario.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Um_Calendario_E_O_Mesmo_Estiver_Cancelado_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(false);


            var calendarioBD = CalendarioValido();
            calendarioBD.SituacaoValorID = ESituacaoCalendario.CANCELADO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(calendarioBD);

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario()
                .ComDataInicio(DateTime.Today)
                .ComDataFim(DateTime.Today.AddDays(15))
                .ComTipoCalendarioValorID(ETipoCalendario.Permanente).Criar();

            var calendario = service.Editar(calendarioView, usuarioLogado);

            Assert.False(calendario.EhValido, calendario.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Um_Calendario_E_O_Mesmo_Nao_Estiver_Vigente_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(false);


            var calendarioBD = CalendarioValido();
            calendarioBD.DataFim = DateTime.Today.AddDays(-1);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(calendarioBD);

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario()
                .ComDataInicio(DateTime.Today)
                .ComDataFim(DateTime.Today.AddDays(15))
                .ComTipoCalendarioValorID(ETipoCalendario.Permanente).Criar();

            var calendario = service.Editar(calendarioView, usuarioLogado);

            Assert.False(calendario.EhValido, calendario.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Um_Calendario_E_O_Mesmo_Estiver_Vinculado_A_Atualizacao_Cadastral_Ativa_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(false);


            var calendarioBD = CalendarioValido();
            calendarioBD.AtualizacoesCadastrais.Add(new PessoaAtualizacaoCadastral{SituacaoValorID =  ESituacaoAtualizacaoCadastral.ATIVO});

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(calendarioBD);

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario()
                .ComDataInicio(DateTime.Today)
                .ComDataFim(DateTime.Today.AddDays(15))
                .ComTipoCalendarioValorID(ETipoCalendario.Permanente).Criar();

            var calendario = service.Editar(calendarioView, usuarioLogado);

            Assert.False(calendario.EhValido, calendario.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Um_Calendario_E_O_Mesmo_Estiver_Vinculado_A_Estrutura_Basica_Ativa_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(false);


            var calendarioBD = CalendarioValido();
            calendarioBD.EstruturasBasicasBasicas.Add(EstruturaBasicaBuilder.CriarUmaNovaEstruturaBasica().ComSituacaoValorID(ESituacaoEstruturaBasica.ATIVO).Criar());

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(calendarioBD);

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario()
                .ComDataInicio(DateTime.Today)
                .ComDataFim(DateTime.Today.AddDays(15))
                .ComTipoCalendarioValorID(ETipoCalendario.Permanente).Criar();

            var calendario = service.Editar(calendarioView, usuarioLogado);

            Assert.False(calendario.EhValido, calendario.ObterMensagensPorExtenso());

        }



        [Test]
        public void Ao_Editar_Um_Calendario_E_Nao_Informar_A_Descricao_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(false);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario()
                .ComDataInicio(DateTime.Today)
                .ComDataFim(DateTime.Today.AddDays(15))
                .ComTipoCalendarioValorID(ETipoCalendario.Permanente).Criar();

            var calendario = service.Editar(calendarioView, usuarioLogado);

            Assert.False(calendario.EhValido, calendario.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Um_Calendario_E_Nao_Informar_A_Data_De_Inicio_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(false);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario()
                .ComDescricao("Teste")
                .ComDataFim(DateTime.Today.AddDays(15))
                .ComTipoCalendarioValorID(ETipoCalendario.Permanente).Criar();

            var calendario = service.Editar(calendarioView, usuarioLogado);

            Assert.False(calendario.EhValido, calendario.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Um_Calendario_E_Nao_Informar_A_Data_De_Fim_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(false);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario()
                .ComDescricao("Teste")
                .ComDataInicio(DateTime.Today.AddDays(15))
                .ComTipoCalendarioValorID(ETipoCalendario.Permanente).Criar();

            var calendario = service.Editar(calendarioView, usuarioLogado);

            Assert.False(calendario.EhValido, calendario.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Um_Calendario_E_A_Data_De_Inicio_For_Maior_Que_Data_De_Fim_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(false);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario()
                .ComDescricao("Teste")
                .ComDataInicio(DateTime.Today.AddDays(15))
                .ComDataFim(DateTime.Today)
                .ComTipoCalendarioValorID(ETipoCalendario.Permanente).Criar();

            var calendario = service.Editar(calendarioView, usuarioLogado);

            Assert.False(calendario.EhValido, calendario.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Um_Calendario_E_Nao_Informar_O_Tipo_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(false);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario()
                .ComDescricao("Teste")
                .ComDataInicio(DateTime.Today.AddDays(-15))
                .ComDataFim(DateTime.Today)
                .Criar();

            var calendario = service.Editar(calendarioView, usuarioLogado);

            Assert.False(calendario.EhValido, calendario.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Editar_Um_Calendario_Do_Tipo_Atualização_Cadastral_E_Nao_Informar_Nenhum_Perfil_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(false);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario()
                .ComDescricao("Teste")
                .ComDataInicio(DateTime.Today.AddDays(-15))
                .ComDataFim(DateTime.Today)
                .ComTipoCalendarioValorID(ETipoCalendario.Atualização_Cadastral)
                .Criar();

            var calendario = service.Editar(calendarioView, usuarioLogado);

            Assert.False(calendario.EhValido, calendario.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Um_Calendario_Do_Tipo_Atualização_Cadastral_E_Informar_Perfil_Diferente_O_Anterior_Deve_Ser_Cancelado()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(false);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario()
                .ComDescricao("Teste")
                .ComDataInicio(DateTime.Today.AddDays(-15))
                .ComDataFim(DateTime.Today)
                .ComTipoCalendarioValorID(ETipoCalendario.Atualização_Cadastral)
                .AdicionarPerfil(EPerfil.ATENDIMENTO.ToInt32(), 5)
                .Criar();

            var calendario = service.Editar(calendarioView, usuarioLogado);

            Assert.True(calendario.EhValido, calendario.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCalendario.ATIVO, calendario.Perfis.First(x=>x.PerfilID == EPerfil.ATENDIMENTO.ToInt32()).SituacaoValorID);
            Assert.AreEqual(ESituacaoCalendario.CANCELADO, calendario.Perfis.First(x => x.PerfilID == EPerfil.PROFISSIONAL_DO_SISTEMA.ToInt32()).SituacaoValorID);

        }

        [Test]
        public void Ao_Editar_Um_Calendario_Os_Valores_Devem_Corresponder_Aos_Informados()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(false);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario()
                .ComDescricao("Teste")
                .ComDataInicio(DateTime.Today.AddDays(-15))
                .ComDataFim(DateTime.Today)
                .ComTipoCalendarioValorID(ETipoCalendario.Provisório)
                .Criar();

            var calendario = service.Editar(calendarioView, usuarioLogado);

            Assert.True(calendario.EhValido, calendario.ObterMensagensPorExtenso());
            Assert.AreEqual(calendarioView.TipoCalendarioValorID, calendario.TipoCalendarioValorID);
            Assert.AreEqual(calendarioView.DataInicio, calendario.DataInicio);
            Assert.AreEqual(calendarioView.DataFim, calendario.DataFim);
            Assert.AreEqual(calendarioView.Descricao, calendario.Descricao);

        }

        [Test]
        public void Ao_Editar_Um_Calendario_O_Mesmo_Deve_Ficar_Ativo()
        {
            repository.Setup(x =>
                x.ExisteDiferenteDeCanceladoPorTipoEPeriodo(It.IsAny<int>(), It.IsAny<ETipoCalendario>(), It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).Returns(false);

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(CalendarioValido());

            var calendarioView = CalendarioBuilder.CriarUmNovoCalendario()
                .ComDescricao("Teste")
                .ComDataInicio(DateTime.Today.AddDays(-15))
                .ComDataFim(DateTime.Today)
                .ComTipoCalendarioValorID(ETipoCalendario.Provisório)
                .Criar();

            var calendario = service.Editar(calendarioView, usuarioLogado);
            

            Assert.True(calendario.EhValido, calendario.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCalendario.ATIVO, calendario.SituacaoValorID);
            Assert.AreEqual(usuarioLogado.UsuarioID, calendario.UsuarioAtualizacaoID);
            Assert.AreEqual(DateTime.Today, calendario.DataAtualizacao.Value.Date);
        }

        public Calendario CalendarioValido()
        {
            return CalendarioBuilder.CriarUmNovoCalendario()
                    .ComCalendarioID(1)
                    .ComDescricao("Teste")
                    .ComDataInicio(DateTime.Today.AddDays(-15))
                    .ComDataFim(DateTime.Today.AddDays(15))
                    .ComSituacaoValorID(ESituacaoCalendario.ATIVO)
                    .ComTipoCalendarioValorID(ETipoCalendario.Atualização_Cadastral)
                    .AdicionarPerfil(EPerfil.PROFISSIONAL_DO_SISTEMA.ToInt32(),5)
                    .ComDataCadastro(DateTime.Today.AddDays(-15))
                    .ComUsuarioCadastroID(1)
                    .Criar();
        }
    }
}
