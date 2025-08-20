namespace Test.Logic.Modules.Domain.Reuniao
{
    using Builders.Reuniao.Agenda;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Reuniao.Agenda;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public class AgendaReuniaoTest
    {
        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_FinalidadeValorID_Não_Estiver_Preenchida_Retornar_Quebra_De_Regra()
        {
            var agendaReuniao = AgendaReuniaoValida();
            agendaReuniao.FinalidadeValorID = 0;

            Assert.False(agendaReuniao.EstadoValido(), agendaReuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Exercício_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var agendaReuniao = AgendaReuniaoValida();
            agendaReuniao.Exercicio = 0;

            Assert.False(agendaReuniao.EstadoValido(), agendaReuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_DataHoraInicio_Não_Estiver_Preenchida_Retornar_Quebra_De_Regra()
        {
            var agendaReuniao = AgendaReuniaoValida();
            agendaReuniao.DataHoraInicio = MinValue;

            Assert.False(agendaReuniao.EstadoValido(), agendaReuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_DataHoraInicio_Seja_Menor_Que_A_Data_Hora_Atual_Retornar_Quebra_De_Regra()
        {
            var agendaReuniao = AgendaReuniaoValida();
            agendaReuniao.DataHoraInicio = Now.AddMinutes(-1);

            Assert.False(agendaReuniao.EstadoValido(), agendaReuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_DataHoraPrevisaoFim_Não_Estiver_Preenchida_Retornar_Quebra_De_Regra()
        {
            var agendaReuniao = AgendaReuniaoValida();
            agendaReuniao.DataHoraPrevisaoFim = MinValue;

            Assert.False(agendaReuniao.EstadoValido(), agendaReuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_DataHoraPrevisaoFim_For_Menor_Que_Data_DataHoraInicio_Retornar_Quebra_De_Regra()
        {
            var agendaReuniao = AgendaReuniaoValida();
            agendaReuniao.DataHoraPrevisaoFim = Now.AddHours(-1);
            agendaReuniao.DataHoraInicio = Now;

            Assert.False(agendaReuniao.EstadoValido(), agendaReuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_UsuarioCadastroID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var agendaReuniao = AgendaReuniaoValida();
            agendaReuniao.UsuarioCadastroID = 0;

            Assert.False(agendaReuniao.EstadoValido(), agendaReuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_SituacaoValorID_Não_Estiver_Preenchida_Retornar_Quebra_De_Regra()
        {
            var agendaReuniao = AgendaReuniaoValida();
            agendaReuniao.SituacaoValorID = 0;

            Assert.False(agendaReuniao.EstadoValido(), agendaReuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_DataCadastro_Não_Estiver_Preenchida_Retornar_Quebra_De_Regra()
        {
            var agendaReuniao = AgendaReuniaoValida();
            agendaReuniao.DataCadastro = MinValue;

            Assert.False(agendaReuniao.EstadoValido(), agendaReuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Finalidade_For_Comissão_E_A_Area_Não_Estiver_Preenchida_Retornar_Quebra_De_Regra()
        {
            var agendaReuniao = AgendaReuniaoValida();
            agendaReuniao.AreaID = null;
            agendaReuniao.FinalidadeValorID = EFinalidadeReuniao.Comissão;

            Assert.False(agendaReuniao.EstadoValido(), agendaReuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Mesmo_Não_Possuir_Historico_Retornar_Quebra_De_Regra()
        {
            var agendaReuniao = AgendaReuniaoValida();
            agendaReuniao.Historicos.Clear();

            Assert.False(agendaReuniao.EstadoValido(), agendaReuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Finalidade_For_Câmara_Especializada_E_A_Area_Não_Estiver_Preenchida_Retornar_Quebra_De_Regra()
        {
            var agendaReuniao = AgendaReuniaoValida();
            agendaReuniao.AreaID = null;
            agendaReuniao.FinalidadeValorID = EFinalidadeReuniao.Câmara_especializada;

            Assert.False(agendaReuniao.EstadoValido(), agendaReuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Finalidade_For_Diferente_De_Comissão_E_Câmara_Especializada_E_A_Area_Não_Estiver_Preenchida_Retornar_Sucesso()
        {
            var agendaReuniao = AgendaReuniaoValida();
            agendaReuniao.AreaID = null;
            agendaReuniao.FinalidadeValorID = EFinalidadeReuniao.Diretoria;

            Assert.True(agendaReuniao.EstadoValido(), agendaReuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Finalidade_For_Comissão_E_O_TipoReuniaoValorID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var agendaReuniao = AgendaReuniaoValida();
            agendaReuniao.TipoReuniaoValorID = null;
            agendaReuniao.FinalidadeValorID = EFinalidadeReuniao.Comissão;

            Assert.False(agendaReuniao.EstadoValido(), agendaReuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Finalidade_For_Plenária_E_O_TipoReuniaoValorID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var agendaReuniao = AgendaReuniaoValida();
            agendaReuniao.TipoReuniaoValorID = null;
            agendaReuniao.FinalidadeValorID = EFinalidadeReuniao.Plenária;

            Assert.False(agendaReuniao.EstadoValido(), agendaReuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Finalidade_For_Câmara_Especializada_E_O_TipoReuniaoValorID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var agendaReuniao = AgendaReuniaoValida();
            agendaReuniao.TipoReuniaoValorID = null;
            agendaReuniao.FinalidadeValorID = EFinalidadeReuniao.Câmara_especializada;

            Assert.False(agendaReuniao.EstadoValido(), agendaReuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Finalidade_For_Diretoria_E_O_TipoReuniaoValorID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var agendaReuniao = AgendaReuniaoValida();
            agendaReuniao.TipoReuniaoValorID = null;
            agendaReuniao.FinalidadeValorID = EFinalidadeReuniao.Diretoria;

            Assert.False(agendaReuniao.EstadoValido(), agendaReuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Finalidade_For_Diferente_Comissão_Plenária_Diretoria_E_O_TipoReuniaoValorID_Não_Estiver_Preenchido_Retornar_Sucesso()
        {
            var agendaReuniao = AgendaReuniaoValida();
            agendaReuniao.TipoReuniaoValorID = null;
            agendaReuniao.FinalidadeValorID = EFinalidadeReuniao.Gerentes;

            Assert.True(agendaReuniao.EstadoValido(), agendaReuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_TipoReuniaoValorID_Estiver_Preenchido_E_O_Numero_Não_Estiver_Preenchido_Quebra_De_Regra()
        {
            var agendaReuniao = AgendaReuniaoValida();
            agendaReuniao.TipoReuniaoValorID = ETipoReuniao.Extraordinária;
            agendaReuniao.Numero = null;

            Assert.False(agendaReuniao.EstadoValido(), agendaReuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_TipoReuniaoValorID_Não_Estiver_Preenchida_Eo_Numero_Não_Estiver_Preenchido_Retornar_Sucesso()
        {
            var agendaReuniao = AgendaReuniaoValida();
            agendaReuniao.FinalidadeValorID = EFinalidadeReuniao.Gerentes;
            agendaReuniao.TipoReuniaoValorID = null;
            agendaReuniao.Numero = null;

            Assert.True(agendaReuniao.EstadoValido(), agendaReuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_Que_Satisfaca_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var agendaReuniao = AgendaReuniaoValida();

            Assert.True(agendaReuniao.EstadoValido(), agendaReuniao.ObterMensagensPorExtenso());
        }

        private AgendaReuniao AgendaReuniaoValida()
        {
            return AgendaReuniaoBuilder.CriarUmaNovaAgendaReuniao()
                 .ComFinalidadeValorID(EFinalidadeReuniao.Plenária)
                 .ComTipoReuniaoValorID(ETipoReuniao.Ordinária)
                 .ComNumero("1")
                 .ComAreaID(1)
                 .ComDataHoraInicio(Now.AddMinutes(5))
                 .ComDataHoraPrevisaoFim(Now.AddHours(3))
                 .ComSituacaoValorID(ESituacaoAgendaReuniao.ATIVO)
                 .ComUsuarioCadastroID(66)
                 .ComDataCadastro(Now)
                 .ComExercicio(Today.Year)
                 .AdicionarHistorico(AgendaReuniaoHistoricoBuilder.CriarUmaNovoHistorico().ComDataCadastro(Now).ComUsuarioCadastroID(66).Criar())
                 .Criar();
        }
    }
}