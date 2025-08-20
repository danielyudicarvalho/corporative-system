namespace Test.Logic.Modules.Domain.Diaria.Solicitacao
{
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoTest
    {
        [Test]
        public void Dado_Estado_Valido_Informar_Complemento_Em_Que_O_Objetivo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.Objetivo = null;

            solicitacao.EstadoValido();

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Informar_Complemento_Em_Que_A_Justificativa_Não_Tenha_Sido_Informada_E_A_Data_De_Início_Da_Permanência_Se_Inicie_Em_Uma_Sexta_Feira_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.Roteiros.Clear();
            var dataInicio = ObterDataProximoDiaDaSemana(EDiaSemana.SEXTA__FEIRA);
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComDataHoraInicio(dataInicio.AddHours(1))
                .ComMunicipioOrigemID(1)
                .ComDataHoraFim(dataInicio.AddDays(2))
                .ComMunicipioDestinoID(2)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            solicitacao.Roteiros.Add(roteiroIda);
            solicitacao.Justificativa = null;

            solicitacao.EstadoValido();

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Informar_Complemento_Em_Que_A_Justificativa_Não_Tenha_Sido_Informada_E_A_Data_De_Início_Da_Permanência_Se_Inicie_Em_Um_Sábado_Feira_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.Roteiros.Clear();
            var dataInicio = ObterDataProximoDiaDaSemana(EDiaSemana.SÁBADO);
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComDataHoraInicio(dataInicio.AddHours(1))
                .ComMunicipioOrigemID(1)
                .ComDataHoraFim(dataInicio.AddDays(2))
                .ComMunicipioDestinoID(2)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            solicitacao.Roteiros.Add(roteiroIda);
            solicitacao.Justificativa = null;

            solicitacao.EstadoValido();

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Informar_Complemento_Em_Que_A_Justificativa_Não_Tenha_Sido_Informada_E_A_Data_De_Início_Da_Permanência_Se_Inicie_Em_Um_Domingo_Feira_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.Roteiros.Clear();
            var dataInicio = ObterDataProximoDiaDaSemana(EDiaSemana.DOMINGO);
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComDataHoraInicio(dataInicio.AddHours(1))
                .ComMunicipioOrigemID(1)
                .ComDataHoraFim(dataInicio.AddDays(2))
                .ComMunicipioDestinoID(2)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            solicitacao.Roteiros.Add(roteiroIda);
            solicitacao.Justificativa = null;

            solicitacao.EstadoValido();

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Informar_Complemento_Em_Que_A_Solicitação_De_Diária_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();

            solicitacao.EstadoValido();

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Complemento_Em_Que_A_Situação_Da_Solicitação_De_Diária_Não_Seja_Pendente_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValida();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_CORREÇÃO;

            solicitacao.InformarComplemento(DiariaSolicitacaoPasso4Tela(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Complemento_Realizado_Em_Que_Possua_Anexo_Marcado_Para_Ser_Cancelado_A_Solicitação_De_Diária_Deve_Possuir_Anexo_Do_Passo_4_Cancelado()
        {
            var solicitacao = DiariaSolicitacaoValida();
            var anexo = DiariaSolicitacaoAnexoBuilder
                .CriarUmaNovaDiariaSolicitacaoAnexo()
                .ComSumarioAnexo(new SumarioAnexo { ArquivoID = Guid.NewGuid() })
                .ComSituacao(ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO)
                .ComoTipoAnexoSolicitacaoDiaria(ETipoAnexoSolicitacaoDiaria.Anexo)
                .SendoCancelado()
                .Criar();
            solicitacao.Anexos.Add(anexo);

            solicitacao.InformarComplemento(DiariaSolicitacaoPasso4Tela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Anexos.Any(a => a.TipoAnexoValorID == ETipoAnexoSolicitacaoDiaria.Anexo && a.Cancelado && a.SituacaoValorID == ESituacaoDiariaSolicitacaoSumarioAnexo.CANCELADO));
        }

        [Test]
        public void Dado_Informar_Complemento_Realizado_Em_Que_Possua_Anexo_Pendente_A_Solicitação_De_Diária_Deve_Possuir_Anexo_Do_Passo_4_Ativo()
        {
            var solicitacao = DiariaSolicitacaoValida();
            var anexo = DiariaSolicitacaoAnexoBuilder
                .CriarUmaNovaDiariaSolicitacaoAnexo()
                .ComSituacao(ESituacaoDiariaSolicitacaoSumarioAnexo.PENDENTE)
                .ComoTipoAnexoSolicitacaoDiaria(ETipoAnexoSolicitacaoDiaria.Anexo)
                .Criar();
            solicitacao.Anexos.Add(anexo);

            solicitacao.InformarComplemento(DiariaSolicitacaoPasso4Tela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Anexos.Any(a => a.TipoAnexoValorID == ETipoAnexoSolicitacaoDiaria.Anexo && a.SituacaoValorID == ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO));
        }

        [Test]
        public void Dado_Informar_Complemento_Realizado_A_Última_Ação_Da_Solicitação_De_Diária_Deve_Ser_Passo_4_Complemento()
        {
            var solicitacao = DiariaSolicitacaoValida();

            solicitacao.InformarComplemento(DiariaSolicitacaoPasso4Tela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDiariaSolicitacao.Passo_4________Complemento, solicitacao.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Informar_Complemento_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Do_Passo_4_Complemento()
        {
            var solicitacao = DiariaSolicitacaoValida();
            var solicitacaoTela = DiariaSolicitacaoPasso4Tela();

            solicitacao.InformarComplemento(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Passo_4________Complemento
                && h.Objetivo == solicitacaoTela.Objetivo
                && h.Justificativa == solicitacaoTela.Justificativa));
        }

        [Test]
        public void Dado_Informar_Complemento_Realizado_Os_Campos_De_Atualização_Da_Solicitação_De_Diária_Devem_Estar_Preenchidos_E_Devem_Ser_Válidos()
        {
            var solicitacao = DiariaSolicitacaoValida();

            solicitacao.InformarComplemento(DiariaSolicitacaoPasso4Tela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.UsuarioAtualizacaoID.HasValue);
            Assert.True(solicitacao.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, solicitacao.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacao.UsuarioAtualizacaoID);
        }

        private DiariaSolicitacao DiariaSolicitacaoPasso4Tela()
        {
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComObjetivo("Objetivo Tela")
                .ComJustificativa("Justificativa Tela")
                .Criar();
        }
        private DateTime ObterDataProximoDiaDaSemana(EDiaSemana diaSemana)
        {
            var dia = Now;
            while ((EDiaSemana)dia.DayOfWeek != diaSemana)
            {
                dia = dia.AddDays(1);
            }

            return dia;
        }
    }
}