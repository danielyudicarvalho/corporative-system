namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Test.Logic.Builders.Diaria;
    using Builders.Administracao;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoServiceTest
    {
        private const int LimiteMinimoDeslocamentoTerrestre = 25;
        private const decimal LimiteDiariaParticipacaoEventoConselheiro = 4.5m;

        [Test]
        public void Dado_Informar_Complemento_Em_Que_O_A_Solicitação_De_Diária_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());

            var solicitacao = _service.InformarComplemento(DiariaSolicitacaoPasso4Tela(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Informar_Complemento_Em_Que_A_Justificativa_Não_Tenha_Sido_Informada_E_A_Data_De_Início_Da_Permanência_Seja_Feriado_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoPasso4Valida();
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComDataHoraInicio(Now.AddHours(12))
                .ComMunicipioOrigemID(1)
                .ComDataHoraFim(Now.AddDays(14))
                .ComMunicipioDestinoID(2)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            solicitacao.Roteiros.Add(roteiroIda);
            var solicitacaoTela = DiariaSolicitacaoPasso4Tela();
            solicitacaoTela.Justificativa = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _feriadoRepository.Setup(_ => _.EhFeriado(It.IsAny<DateTime>())).Returns(true);
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());

            solicitacao = _service.InformarComplemento(solicitacaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Informar_Complemento_Em_Que_A_Justificativa_Não_Tenha_Sido_Informada_E_A_Configuração_De_Limite_De_Dias_Da_Solicitação_Não_Exista_No_Banco_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoPasso4Valida();
            var dataInicio = ObterDataProximoDiaDaSemana(EDiaSemana.SEGUNDA__FEIRA, 11);
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComDataHoraInicio(dataInicio)
                .ComMunicipioOrigemID(1)
                .ComDataHoraFim(dataInicio.AddDays(1))
                .ComMunicipioDestinoID(2)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            solicitacao.Roteiros.Add(roteiroIda);
            var solicitacaoTela = DiariaSolicitacaoPasso4Tela();
            solicitacaoTela.Justificativa = null;
            var configuracoes = ConfiguracoesModuloDiaria().AsQueryable();
            configuracoes = configuracoes.Where(c => c.TipoValorID != ETipoConfiguracaoModulo.Limite_início_permanência_solicitação).AsQueryable();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _feriadoRepository.Setup(_ => _.EhFeriado(It.IsAny<DateTime>())).Returns(false);
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(configuracoes);

            solicitacao = _service.InformarComplemento(solicitacaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Informar_Complemento_Em_Que_A_Justificativa_Não_Tenha_Sido_Informada_E_A_Data_De_Início_Da_Permanência_Seja_Inferior_A_10_Dias_Da_Solicitação_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoPasso4Valida();
            var dataInicio = ObterDataProximoDiaDaSemana(EDiaSemana.SEGUNDA__FEIRA);
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComDataHoraInicio(dataInicio)
                .ComMunicipioOrigemID(1)
                .ComDataHoraFim(dataInicio.AddDays(1))
                .ComMunicipioDestinoID(2)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            solicitacao.Roteiros.Add(roteiroIda);
            var solicitacaoTela = DiariaSolicitacaoPasso4Tela();
            solicitacaoTela.Justificativa = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _feriadoRepository.Setup(_ => _.EhFeriado(It.IsAny<DateTime>())).Returns(false);
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());

            solicitacao = _service.InformarComplemento(solicitacaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Informar_Complemento_Em_Que_A_Justificativa_Não_Tenha_Sido_Informada_E_Possua_Transporte_Aéreo_E_A_Configuração_Não_Exista_No_Banco_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoPasso4Valida();
            var dataInicio = ObterDataProximoDiaDaSemana(EDiaSemana.SEGUNDA__FEIRA, 16);
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComDataHoraInicio(dataInicio)
                .ComMunicipioOrigemID(1)
                .ComDataHoraFim(dataInicio.AddDays(1))
                .ComMunicipioDestinoID(2)
                .ComMeioTransporte(EMeioTransporte.Aéreo)
                .ComDataPrevisaoVoo(dataInicio)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            solicitacao.Roteiros.Add(roteiroIda);
            var solicitacaoTela = DiariaSolicitacaoPasso4Tela();
            solicitacaoTela.Justificativa = null;
            var configuracoes = ConfiguracoesModuloDiaria().AsQueryable();
            configuracoes = configuracoes.Where(c => c.TipoValorID != ETipoConfiguracaoModulo.Limite_data_previsão_voo).AsQueryable();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _feriadoRepository.Setup(_ => _.EhFeriado(It.IsAny<DateTime>())).Returns(false);
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(configuracoes);

            solicitacao = _service.InformarComplemento(solicitacaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Informar_Complemento_Em_Que_A_Justificativa_Não_Tenha_Sido_Informada_E_Possua_Transporte_Aéreo_E_A_Data_De_Previsão_Do_Voo_Seja_Inferior_A_15_Dias_Do_Dia_Atual_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoPasso4Valida();
            var dataInicio = ObterDataProximoDiaDaSemana(EDiaSemana.SEGUNDA__FEIRA);
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComDataHoraInicio(dataInicio)
                .ComMunicipioOrigemID(1)
                .ComDataHoraFim(dataInicio.AddDays(1))
                .ComMunicipioDestinoID(2)
                .ComMeioTransporte(EMeioTransporte.Aéreo)
                .ComDataPrevisaoVoo(dataInicio)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            solicitacao.Roteiros.Add(roteiroIda);
            var solicitacaoTela = DiariaSolicitacaoPasso4Tela();
            solicitacaoTela.Justificativa = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _feriadoRepository.Setup(_ => _.EhFeriado(It.IsAny<DateTime>())).Returns(false);
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());

            solicitacao = _service.InformarComplemento(solicitacaoTela, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informar_Complemento_Realizado_A_Última_Ação_Da_Solicitação_De_Diária_Deve_Ser_Passo_4_Complemento()
        {
            var solicitacao = DiariaSolicitacaoPasso4Valida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _feriadoRepository.Setup(_ => _.EhFeriado(It.IsAny<DateTime>())).Returns(false);
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());

            solicitacao = _service.InformarComplemento(DiariaSolicitacaoPasso4Tela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDiariaSolicitacao.Passo_4________Complemento, solicitacao.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Informar_Complemento_Realizado_Em_Que_Possua_Anexo_Marcado_Para_Ser_Cancelado_A_Solicitação_De_Diária_Deve_Possuir_Anexo_Do_Passo_4_Cancelado()
        {
            var solicitacao = DiariaSolicitacaoPasso4Valida();
            var anexo = DiariaSolicitacaoAnexoBuilder
                .CriarUmaNovaDiariaSolicitacaoAnexo()
                .ComSituacao(ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO)
                .ComSumarioAnexo(new SumarioAnexo())
                .ComoTipoAnexoSolicitacaoDiaria(ETipoAnexoSolicitacaoDiaria.Anexo)
                .SendoCancelado()
                .Criar();
            solicitacao.Anexos.Add(anexo);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _feriadoRepository.Setup(_ => _.EhFeriado(It.IsAny<DateTime>())).Returns(false);
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());

            solicitacao = _service.InformarComplemento(DiariaSolicitacaoPasso4Tela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Anexos.Any(a => a.TipoAnexoValorID == ETipoAnexoSolicitacaoDiaria.Anexo && a.Cancelado && a.SituacaoValorID == ESituacaoDiariaSolicitacaoSumarioAnexo.CANCELADO));
        }

        [Test]
        public void Dado_Informar_Complemento_Realizado_Em_Que_Possua_Anexo_Pendente_A_Solicitação_De_Diária_Deve_Possuir_Anexo_Do_Passo_4_Ativo()
        {
            var solicitacao = DiariaSolicitacaoPasso4Valida();
            var anexo = DiariaSolicitacaoAnexoBuilder
                .CriarUmaNovaDiariaSolicitacaoAnexo()
                .ComSituacao(ESituacaoDiariaSolicitacaoSumarioAnexo.PENDENTE)
                .ComoTipoAnexoSolicitacaoDiaria(ETipoAnexoSolicitacaoDiaria.Anexo)
                .Criar();
            solicitacao.Anexos.Add(anexo);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _feriadoRepository.Setup(_ => _.EhFeriado(It.IsAny<DateTime>())).Returns(false);
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());

            solicitacao = _service.InformarComplemento(DiariaSolicitacaoPasso4Tela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Anexos.Any(a => a.TipoAnexoValorID == ETipoAnexoSolicitacaoDiaria.Anexo && a.SituacaoValorID == ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO));
        }

        [Test]
        public void Dado_Informar_Complemento_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Do_Passo_4_Complemento()
        {
            var solicitacao = DiariaSolicitacaoPasso4Valida();
            var solicitacaoTela = DiariaSolicitacaoPasso4Tela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _feriadoRepository.Setup(_ => _.EhFeriado(It.IsAny<DateTime>())).Returns(false);
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());

            solicitacao = _service.InformarComplemento(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Passo_4________Complemento
                && h.Objetivo == solicitacaoTela.Objetivo
                && h.Justificativa == solicitacaoTela.Justificativa));
        }

        [Test]
        public void Dado_Informar_Complemento_Realizado_Os_Campos_De_Atualização_Da_Solicitação_De_Diária_Devem_Estar_Preenchidos_E_Devem_Ser_Válidos()
        {
            var solicitacao = DiariaSolicitacaoPasso4Valida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _feriadoRepository.Setup(_ => _.EhFeriado(It.IsAny<DateTime>())).Returns(false);
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());

            solicitacao = _service.InformarComplemento(DiariaSolicitacaoPasso4Tela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.UsuarioAtualizacaoID.HasValue);
            Assert.True(solicitacao.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, solicitacao.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacao.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Informar_Complemento_Realizado_Os_Campos_Da_Solicitação_De_Diária_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var solicitacao = DiariaSolicitacaoPasso4Valida();
            var solicitacaoTela = DiariaSolicitacaoPasso4Tela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _feriadoRepository.Setup(_ => _.EhFeriado(It.IsAny<DateTime>())).Returns(false);
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());

            solicitacao = _service.InformarComplemento(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(solicitacaoTela.Objetivo, solicitacao.Objetivo);
            Assert.AreEqual(solicitacaoTela.Justificativa, solicitacao.Justificativa);
        }

        private DiariaSolicitacao DiariaSolicitacaoPasso4Tela()
        {
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComObjetivo("Objetivo Tela")
                .ComJustificativa("Justificativa Tela")
                .Criar();
        }
        private DiariaSolicitacao DiariaSolicitacaoPasso4Valida()
        {
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.PENDENTE)
                .ComUltimaAcao(EAcaoDiariaSolicitacao.Passo_4________Complemento)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
        }
        private List<ConfiguracaoModulo> ConfiguracoesModuloDiaria()
        {
           
            var configuracaoLimiteMinimoDeslocamentoTerrestre = ConfiguracaoModuloBuilder
                .CriarUmaNovaConfiguracaoModulo()
                .ComInteiro(LimiteMinimoDeslocamentoTerrestre)
                .ComTipo(ETipoConfiguracaoModulo.Distância_mínima_de_deslocamento_terrestre)
                .Criar();

            var motivo = DiariaMotivoBuilder
                .CriarUmaNovaDiariaMotivo()
                .ComSituacao(ESituacaoDiariaMotivo.ATIVO)
                .ComTipoMotivo(ETipoDiariaMotivo.Bloqueio_solicitação_com_prazo_inferior_a_dez_dias)
                .ComDescricao("Bloqueio_solicitação_com_prazo_inferior_a_dez_dias")
                .ComDiariaMotivoID(12)
                .Criar();
            var configuracao10DiasSolicitacao = ConfiguracaoModuloBuilder
                .CriarUmaNovaConfiguracaoModulo()
                .ComInteiro(10)
                .ComTipo(ETipoConfiguracaoModulo.Limite_início_permanência_solicitação)
                .AdicionarMotivo(motivo)
                .Criar();
            var motivo2 = DiariaMotivoBuilder
                .CriarUmaNovaDiariaMotivo()
                .ComSituacao(ESituacaoDiariaMotivo.ATIVO)
                .ComTipoMotivo(ETipoDiariaMotivo.Bloqueio_solicitação_trecho_com_passagem_área_com_prazo_inferior_a_quinze_dias)
                .ComDescricao("Bloqueio_solicitação_trecho_com_passagem_área_com_prazo_inferior_a_quinze_dias")
                .ComDiariaMotivoID(13)
                .Criar();
            var configuracao15DiasPrevisaoVoo = ConfiguracaoModuloBuilder
                .CriarUmaNovaConfiguracaoModulo()
                .ComInteiro(15)
                .ComTipo(ETipoConfiguracaoModulo.Limite_data_previsão_voo)
                .AdicionarMotivo(motivo2)
                .Criar();

            var limiteQtdDiariaEventoConselheiro = ConfiguracaoModuloBuilder
                .CriarUmaNovaConfiguracaoModulo()
                .ComDecimal(LimiteDiariaParticipacaoEventoConselheiro)
                .ComTipo(ETipoConfiguracaoModulo.Limite_quantidade_de_diária_para_conselheiro_participar_de_evento)
                .Criar();


            return new List<ConfiguracaoModulo> { configuracao10DiasSolicitacao, configuracao15DiasPrevisaoVoo, configuracaoLimiteMinimoDeslocamentoTerrestre, limiteQtdDiariaEventoConselheiro };
        }
        private DateTime ObterDataProximoDiaDaSemana(EDiaSemana diaSemana, int? qtdDias = null)
        {
            var dia = qtdDias.HasValue ? Now.AddDays(qtdDias.Value) : Now;
            while ((EDiaSemana)dia.DayOfWeek != diaSemana)
            {
                dia = dia.AddDays(1);
            }

            return dia;
        }
    }
}