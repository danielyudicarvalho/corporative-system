namespace Test.Logic.Modules.Domain.Diaria.Solicitacao
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Processo.AutoInfracao;
    using Builders.Reuniao.Agenda;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoTest
    {
        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Participacao_For_Evento_E_A_Data_Do_Inicio_Do_Evento_Não_Estiver_Preenchida_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            solicitacao.AlcadaAprovacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            solicitacao.DataFimEvento = Now.AddDays(15);
            solicitacao.ValorEvento = 500;
            solicitacao.DataInicioEvento = null;

            Assert.False(solicitacao.EstadoValido(), solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Participacao_For_Evento_E_A_Data_Do_Fim_Do_Evento_Não_Estiver_Preenchida_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            solicitacao.AlcadaAprovacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            solicitacao.DataInicioEvento = Now.AddDays(15);
            solicitacao.ValorEvento = 500;
            solicitacao.DataFimEvento = null;

            Assert.False(solicitacao.EstadoValido(), solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Participacao_For_Evento_E_A_Data_Do_Fim_For_Menor_Que_A_Data_De_Inicio_Do_Evento_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            solicitacao.AlcadaAprovacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            solicitacao.DataInicioEvento = Now.AddDays(15);
            solicitacao.ValorEvento = 500;
            solicitacao.DataFimEvento = Now.AddDays(5);

            Assert.False(solicitacao.EstadoValido(), solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Participacao_For_Evento_E_Valor_Do_Evento_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            solicitacao.AlcadaAprovacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            solicitacao.DataInicioEvento = Now;
            solicitacao.ValorEvento = null;
            solicitacao.DataFimEvento = Now.AddDays(5);

            Assert.False(solicitacao.EstadoValido(), solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Participacao_For_Evento_E_Beneficiario_For_Conselheiro_E_Estiver_Devendo_Anuidade_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();

            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .AdicionarPessoaFisica(solicitacao.PessoaFisica)
                .ComAnuidadeDoExercicioEmAberto(500, Today.Year - 1, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComAnuidadeDoExercicioEmAberto(945, Today.Year, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            solicitacao.PessoaFisica = profissional;
            solicitacao.TipoBeneficiarioValorID = ETipoBeneficiario.Conselheiro;
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            solicitacao.AlcadaAprovacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            solicitacao.DataInicioEvento = Now;
            solicitacao.ValorEvento = 500;
            solicitacao.DataFimEvento = Now.AddDays(5);


            Assert.False(solicitacao.EstadoValido(), solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Participacao_For_Evento_E_Beneficiario_For_Conselheiro_E_Estiver_Com_Processos_AI_Com_Mais_De_60_Dias_Aguardando_Relato_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarPessoaFisica(solicitacao.PessoaFisica)
                .ComAnuidadeDoExercicioQuitada(945, Today.Year, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            solicitacao.PessoaFisica = profissional;
            solicitacao.TipoBeneficiarioValorID = ETipoBeneficiario.Conselheiro;
            profissional.JulgamentosRelatores = new List<ProcessoAIJulgamentoRelator>
            {
                ProcessoAIJulgamentoRelatorBuilder
                    .CriarUmNovoProcessoAIJulgamentoRelator()
                    .ComProcessoAIJulgamentoID(15)
                    .ComJulgamento(ProcessoAIJulgamentoBuilder.CriarUmNovoProcessoAIJulgamento()
                    .ComProcessoAutoInfracao(ProcessoAutoInfracaoBuilder.CriarUmNovoProcessoAutoInfracao()
                    .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO)
                    .ComProcessoAIJulgamentoValidoID(15)
                    .Criar())
                    .Criar())
                    .ComDataCadastro(Now.AddDays(-62))
                    .Criar()
            };

            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            solicitacao.AlcadaAprovacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            solicitacao.DataInicioEvento = Now;
            solicitacao.ValorEvento = 500;
            solicitacao.DataFimEvento = Now.AddDays(5);

            Assert.False(solicitacao.EstadoValido(), solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Participacao_For_Evento_E_Beneficiario_For_Conselheiro_Que_Satisfaca_As_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var solicitacao = DiariaSolicitacaoValida();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComEnderecoDeCorrespondencia()
                .AdicionarPessoaFisica(solicitacao.PessoaFisica)
                .ComAnuidadeDoExercicioQuitada(945, Today.Year, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            solicitacao.PessoaFisica = profissional;
            solicitacao.TipoBeneficiarioValorID = solicitacao.PessoaFisica.ColaboradoresAtivos.Last().EnquadramentoFuncional.Cargo.TipoBeneficiarioDiariaValorID;
            profissional.JulgamentosRelatores = new List<ProcessoAIJulgamentoRelator>
            {
                ProcessoAIJulgamentoRelatorBuilder
                    .CriarUmNovoProcessoAIJulgamentoRelator()
                    .ComProcessoAIJulgamentoID(15)
                    .ComJulgamento(ProcessoAIJulgamentoBuilder.CriarUmNovoProcessoAIJulgamento()
                        .ComProcessoAutoInfracao(ProcessoAutoInfracaoBuilder.CriarUmNovoProcessoAutoInfracao()
                            .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO)
                            .ComProcessoAIJulgamentoValidoID(15)
                            .Criar())
                        .Criar())
                    .ComDataCadastro(Now.AddDays(-15))
                    .Criar()
            };

            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            solicitacao.AlcadaAprovacao.TipoParticipacaoValorID = ETipoParticipacao.Evento;
            solicitacao.DataInicioEvento = Now;
            solicitacao.ValorEvento = 500;
            solicitacao.DataFimEvento = Now.AddDays(5);

            Assert.True(solicitacao.EstadoValido(), solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Participacao_For_Sessão_plenária_E_A_Agenda_Não_Foi_Informada_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Sessão_plenária;
            solicitacao.AlcadaAprovacao.TipoParticipacaoValorID = ETipoParticipacao.Sessão_plenária;
            solicitacao.DataInicioEvento = null;
            solicitacao.ValorEvento = null;
            solicitacao.DataFimEvento = null;
            solicitacao.AgendaReuniaoID = 0;
            Assert.False(solicitacao.EstadoValido(), solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Participacao_For_Câmara_especializada_E_A_Agenda_Não_Foi_Informada_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Câmara_especializada;
            solicitacao.AlcadaAprovacao.TipoParticipacaoValorID = ETipoParticipacao.Câmara_especializada;
            solicitacao.DataInicioEvento = null;
            solicitacao.ValorEvento = null;
            solicitacao.DataFimEvento = null;
            solicitacao.AgendaReuniaoID = 0;
            Assert.False(solicitacao.EstadoValido(), solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Participacao_For_Comissões_E_A_Agenda_Não_Foi_Informada_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Comissões;
            solicitacao.AlcadaAprovacao.TipoParticipacaoValorID = ETipoParticipacao.Comissões;
            solicitacao.DataInicioEvento = null;
            solicitacao.ValorEvento = null;
            solicitacao.DataFimEvento = null;
            solicitacao.AgendaReuniaoID = 0;
            Assert.False(solicitacao.EstadoValido(), solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Participacao_For_Diretoria_E_A_Agenda_Não_Foi_Informada_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Diretoria;
            solicitacao.AlcadaAprovacao.TipoParticipacaoValorID = ETipoParticipacao.Diretoria;
            solicitacao.DataInicioEvento = null;
            solicitacao.ValorEvento = null;
            solicitacao.DataFimEvento = null;
            solicitacao.AgendaReuniaoID = 0;
            Assert.False(solicitacao.EstadoValido(), solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Em_Qualquer_Participacao_E_Beneficiario_For_Conselheiro_Com_Debito_Anuidade_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();

            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .AdicionarPessoaFisica(solicitacao.PessoaFisica)
                .ComAnuidadeDoExercicioEmAberto(500, Today.Year - 1, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComAnuidadeDoExercicioEmAberto(945, Today.Year, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            solicitacao.PessoaFisica = profissional;
            solicitacao.PessoaFisica.Colaboradores.Last().EnquadramentoFuncional.Cargo.TipoBeneficiarioDiariaValorID = ETipoBeneficiario.Conselheiro;

            solicitacao.TipoBeneficiarioValorID = ETipoBeneficiario.Conselheiro;
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Sessão_plenária;
            solicitacao.AlcadaAprovacao.TipoParticipacaoValorID = ETipoParticipacao.Sessão_plenária;
            solicitacao.DataInicioEvento = null;
            solicitacao.ValorEvento   = null;
            solicitacao.DataFimEvento = null;
            solicitacao.AgendaReuniaoID = 15;
            solicitacao.AgendaReuniao = AgendaReuniaoBuilder
                .CriarUmaNovaAgendaReuniao()
                .ComAgendaReuniaoID(15)
                .ComDataHoraInicio(solicitacao.RoteirosAtivos.First().DataHoraInicio)
                .ComSituacaoValorID(ESituacaoAgendaReuniao.ATIVO)
                .Criar();

            Assert.False(solicitacao.EstadoValido(), solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Em_Qualquer_Participacao_E_Beneficiario_For_Conselheiro_Com_Anuidade_Quite_Retornar_Sucesso()
        {
            var solicitacao = DiariaSolicitacaoValida();

            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .AdicionarPessoaFisica(solicitacao.PessoaFisica)
                .ComAnuidadeDoExercicioQuitada(Today.Year - 1, 500, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComAnuidadeDoExercicioQuitada(Today.Year, 500, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            solicitacao.PessoaFisica = profissional;
            solicitacao.PessoaFisica.Colaboradores.Last().EnquadramentoFuncional.Cargo.TipoBeneficiarioDiariaValorID = ETipoBeneficiario.Conselheiro;

            solicitacao.TipoBeneficiarioValorID = ETipoBeneficiario.Conselheiro;
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Sessão_plenária;
            solicitacao.AlcadaAprovacao.TipoParticipacaoValorID = ETipoParticipacao.Sessão_plenária;
            solicitacao.DataInicioEvento = null;
            solicitacao.ValorEvento = null;
            solicitacao.DataFimEvento = null;
            solicitacao.AgendaReuniaoID = 15;
            solicitacao.AgendaReuniao = AgendaReuniaoBuilder
                .CriarUmaNovaAgendaReuniao()
                .ComAgendaReuniaoID(15)
                .ComDataHoraInicio(solicitacao.RoteirosAtivos.First().DataHoraInicio)
                .ComSituacaoValorID(ESituacaoAgendaReuniao.ATIVO)
                .Criar();

            Assert.True(solicitacao.EstadoValido(), solicitacao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Participacao_For_Diretoria_E_A_Agenda_E_Satisfaca_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.TipoParticipacaoValorID = ETipoParticipacao.Diretoria;
            solicitacao.AlcadaAprovacao.TipoParticipacaoValorID = ETipoParticipacao.Diretoria;
            solicitacao.DataInicioEvento = null;
            solicitacao.ValorEvento = null;
            solicitacao.DataFimEvento = null;
            solicitacao.AgendaReuniaoID = 15;
            solicitacao.AgendaReuniao = AgendaReuniaoBuilder
                .CriarUmaNovaAgendaReuniao()
                .ComAgendaReuniaoID(15)
                .ComDataHoraInicio(solicitacao.RoteirosAtivos.First().DataHoraInicio)
                .ComSituacaoValorID(ESituacaoAgendaReuniao.ATIVO)
                .Criar();
            Assert.True(solicitacao.EstadoValido(), solicitacao.ObterMensagensPorExtenso());
        }
    }
}