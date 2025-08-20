namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Cadastro;
    using Builders.Diaria;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoServiceTest
    {
        [Test]
        public void Dado_Informar_Roteiro_Em_Que_O_A_Solicitação_De_Diária_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var solicitacao = _service.InformarRoteiro(1, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Roteiro_Em_Que_O_A_Solicitação_De_Diária_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoPasso3Valida();
            var roteiro = solicitacao.Roteiros.First();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _municipioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(roteiro.MunicipioOrigem).Returns(roteiro.MunicipioDestino);

            solicitacao = _service.AdicionarRoteiro(roteiro, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Adicionar_Roteiro_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Roteiro_Pendente()
        {
            var solicitacao = DiariaSolicitacaoPasso3Valida();
            var roteiro = solicitacao.Roteiros.First();
            roteiro.Numero = 0;
            solicitacao.Roteiros.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _municipioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(roteiro.MunicipioOrigem).Returns(roteiro.MunicipioDestino);

            solicitacao = _service.AdicionarRoteiro(roteiro, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacaoRoteiro.PENDENTE, solicitacao.Roteiros.First().SituacaoValorID);
        }

        [Test]
        public void Dado_Adicionar_Roteiro_Realizado_O_Número_Do_Roteiro_Da_Solicitação_De_Diária_Deve_Ser_O_Último_Número_Do_Roteiro_Mais_Um()
        {
            var solicitacao = DiariaSolicitacaoPasso3Valida();
            var roteiro = solicitacao.Roteiros.Last();
            roteiro.Numero = 0;
            solicitacao.Roteiros.Remove(roteiro);
            var numero = solicitacao.Roteiros.First().Numero + 1;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _municipioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(roteiro.MunicipioOrigem).Returns(roteiro.MunicipioDestino);

            solicitacao = _service.AdicionarRoteiro(roteiro, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(numero, solicitacao.Roteiros.Last().Numero);
        }

        [Test]
        public void Dado_Adicionar_Roteiro_Realizado_O_Roteiro_Da_Solicitação_De_Diária_Deve_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var solicitacao = DiariaSolicitacaoPasso3Valida();
            var roteiro = solicitacao.Roteiros.First();
            solicitacao.Roteiros.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _municipioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(roteiro.MunicipioOrigem).Returns(roteiro.MunicipioDestino);

            solicitacao = _service.AdicionarRoteiro(roteiro, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(roteiro.DataHoraInicio, solicitacao.Roteiros.First().DataHoraInicio);
            Assert.AreEqual(roteiro.MunicipioOrigemID, solicitacao.Roteiros.First().MunicipioOrigemID);
            Assert.AreEqual(roteiro.DataHoraFim, solicitacao.Roteiros.First().DataHoraFim);
            Assert.AreEqual(roteiro.MunicipioDestinoID, solicitacao.Roteiros.First().MunicipioDestinoID);
            Assert.AreEqual(roteiro.MeioTransporteValorID, solicitacao.Roteiros.First().MeioTransporteValorID);
            Assert.AreEqual(roteiro.DataPrevisaoVoo, solicitacao.Roteiros.First().DataPrevisaoVoo);
            Assert.AreEqual(roteiro.ComDeslocamentoTerrestre, solicitacao.Roteiros.First().ComDeslocamentoTerrestre);
            Assert.AreEqual(roteiro.DiariaDeslocamentoTerrestreID, solicitacao.Roteiros.First().DiariaDeslocamentoTerrestreID);
            Assert.AreEqual(roteiro.Retorno, solicitacao.Roteiros.First().Retorno);
            Assert.AreEqual(roteiro.Justificativa, solicitacao.Roteiros.First().Justificativa);
        }

        [Test]
        public void Dado_Alterar_Roteiro_Em_Que_O_A_Solicitação_De_Diária_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoPasso3Valida();
            var roteiro = solicitacao.Roteiros.First();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _municipioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(roteiro.MunicipioOrigem).Returns(roteiro.MunicipioDestino);

            solicitacao = _service.AlterarRoteiro(roteiro, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Roteiro_Realizado_O_Roteiro_Da_Solicitação_De_Diária_Deve_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var solicitacao = DiariaSolicitacaoPasso3Valida();
            var roteiro = solicitacao.Roteiros.First();
            roteiro.DataHoraInicio = roteiro.DataHoraInicio.AddMinutes(10);
            roteiro.DataHoraFim = roteiro.DataHoraFim.AddMinutes(10);
            roteiro.MunicipioOrigemID = roteiro.MunicipioDestinoID;
            roteiro.MunicipioDestinoID = roteiro.MunicipioOrigemID + 10;
            roteiro.MeioTransporteValorID = EMeioTransporte.Ônibus;
            solicitacao.Roteiros.Remove(solicitacao.Roteiros.Last());
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _municipioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(roteiro.MunicipioOrigem).Returns(roteiro.MunicipioDestino);

            solicitacao = _service.AlterarRoteiro(roteiro, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(roteiro.DataHoraInicio, solicitacao.Roteiros.First().DataHoraInicio);
            Assert.AreEqual(roteiro.MunicipioOrigemID, solicitacao.Roteiros.First().MunicipioOrigemID);
            Assert.AreEqual(roteiro.DataHoraFim, solicitacao.Roteiros.First().DataHoraFim);
            Assert.AreEqual(roteiro.MunicipioDestinoID, solicitacao.Roteiros.First().MunicipioDestinoID);
            Assert.AreEqual(roteiro.MeioTransporteValorID, solicitacao.Roteiros.First().MeioTransporteValorID);
            Assert.AreEqual(roteiro.DataPrevisaoVoo, solicitacao.Roteiros.First().DataPrevisaoVoo);
            Assert.AreEqual(roteiro.ComDeslocamentoTerrestre, solicitacao.Roteiros.First().ComDeslocamentoTerrestre);
            Assert.AreEqual(roteiro.DiariaDeslocamentoTerrestreID, solicitacao.Roteiros.First().DiariaDeslocamentoTerrestreID);
            Assert.AreEqual(roteiro.Retorno, solicitacao.Roteiros.First().Retorno);
            Assert.AreEqual(roteiro.Justificativa, solicitacao.Roteiros.First().Justificativa);
        }

        [Test]
        public void Dado_Alterar_Roteiro_Realizado_A_Situação_Do_Roteiro_Da_Solicitação_De_Diária_Deve_Ser_Pendente()
        {
            var solicitacao = DiariaSolicitacaoPasso3Valida();
            var roteiro = solicitacao.Roteiros.First();
            roteiro.DataHoraInicio = roteiro.DataHoraInicio.AddMinutes(10);
            roteiro.DataHoraFim = roteiro.DataHoraFim.AddMinutes(10);
            roteiro.MunicipioOrigemID = roteiro.MunicipioDestinoID;
            roteiro.MunicipioDestinoID = roteiro.MunicipioOrigemID + 10;
            roteiro.MeioTransporteValorID = EMeioTransporte.Ônibus;
            solicitacao.Roteiros.Remove(solicitacao.Roteiros.Last());
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _municipioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(roteiro.MunicipioOrigem).Returns(roteiro.MunicipioDestino);

            solicitacao = _service.AlterarRoteiro(roteiro, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacaoRoteiro.PENDENTE, solicitacao.Roteiros.First().SituacaoValorID);
        }

        [Test]
        public void Dado_Adicionar_Roteiro_Realizado_Em_Que_O_Roteiro_Possua_Deslocamento_Terrestre_O_Roteiro_Da_Solicitação_De_Diária_Deve_Possuir_Deslocamento_Terrestre_Preenchido()
        {
            var solicitacao = DiariaSolicitacaoPasso3Valida();
            var roteiro = solicitacao.Roteiros.First();
            roteiro.ComDeslocamentoTerrestre = true;
            solicitacao.Roteiros.Clear();
            var deslocamentoTerrestre = DiariaDeslocamentoTerrestreBuilder
                .CriarUmaNovaDiariaDeslocamentoTerrestre()
                .ComDiariaDeslocamentoTerrestreID(1)
                .ComQuilometro(10)
                .ComSituacao(ESituacaoDiariaDeslocamentoTerrestre.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _deslocamentoTerrestreRepository.Setup(_ => _.ObterDeslocamentoTerrestreAtivo(It.IsAny<int>(), It.IsAny<int>())).Returns(deslocamentoTerrestre);
            _municipioRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(roteiro.MunicipioOrigem).Returns(roteiro.MunicipioDestino);

            solicitacao = _service.AdicionarRoteiro(roteiro, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, solicitacao.Roteiros.First().DeslocamentoTerrestre);
            Assert.AreEqual(deslocamentoTerrestre.DiariaDeslocamentoTerrestreID, solicitacao.Roteiros.First().DiariaDeslocamentoTerrestreID);
        }

        [Test]
        public void Dado_Marcar_Roteiro_Para_Ser_Cancelado_Em_Que_O_A_Solicitação_De_Diária_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var solicitacao = _service.MarcarRoteiroParaSerCancelado(1, 1, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Marcar_Roteiro_Para_Ser_Cancelado_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Roteiro_Marcado_Para_Ser_Cancelado()
        {
            var solicitacao = DiariaSolicitacaoPasso3Valida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);

            solicitacao = _service.MarcarRoteiroParaSerCancelado(solicitacao.DiariaSolicitacaoID, solicitacao.Roteiros.First().Numero, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Roteiros.Any(r => r.Cancelado && r.SituacaoValorID == ESituacaoDiariaSolicitacaoRoteiro.ATIVO));
        }

        [Test]
        public void Dado_Informar_Roteiro_Realizado_A_Solicitação_Deve_Possuir_Roteiros_Ativos()
        {
            var solicitacao = DiariaSolicitacaoPasso3Valida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);

            solicitacao = _service.InformarRoteiro(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.RoteirosAtivos.Any());
        }

        [Test]
        public void Dado_Informar_Roteiro_Realizado_A_Última_Ação_Da_Solicitação_De_Diária_Deve_Ser_Passo_3_Roteiro()
        {
            var solicitacao = DiariaSolicitacaoPasso3Valida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);

            solicitacao = _service.InformarRoteiro(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDiariaSolicitacao.Passo_3________Roteiro, solicitacao.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Informar_Roteiro_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Do_Passo_3_Roteiro()
        {
            var solicitacao = DiariaSolicitacaoPasso3Valida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);

            solicitacao = _service.InformarRoteiro(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Passo_3________Roteiro));
        }

        [Test]
        public void Dado_Informar_Roteiro_Realizado_Os_Campos_De_Atualização_Da_Solicitação_De_Diária_Devem_Estar_Preenchidos_E_Devem_Ser_Válidos()
        {
            var solicitacao = DiariaSolicitacaoPasso3Valida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);

            solicitacao = _service.InformarRoteiro(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.UsuarioAtualizacaoID.HasValue);
            Assert.True(solicitacao.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, solicitacao.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacao.UsuarioAtualizacaoID);
        }

        private DiariaSolicitacao DiariaSolicitacaoPasso3Valida()
        {
            var municipioOrigem = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(1)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipioDestino = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(2)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
                .ComDataHoraInicio(Now.AddHours(1))
                .ComMunicipioOrigem(municipioOrigem)
                .ComDataHoraFim(Now.AddDays(1))
                .ComMunicipioDestino(municipioDestino)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComAuxilioTraslado()
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            var horaInicioVolta = roteiroIda.DataHoraFim;
            var horaFimVolta = horaInicioVolta.AddDays(1);
            var roteiroVolta = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(roteiroIda.Numero + 1)
                .ComDataHoraInicio(horaInicioVolta)
                .ComMunicipioOrigem(municipioDestino)
                .ComDataHoraFim(horaFimVolta)
                .ComMunicipioDestino(municipioOrigem)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            var solicitacao = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.PENDENTE)
                .AdicionarRoteiro(roteiroIda)
                .AdicionarRoteiro(roteiroVolta)
                .ComUltimaAcao(EAcaoDiariaSolicitacao.Passo_2________Tipo_da_Participação)
                .Criar();

            roteiroIda.Solicitacao = solicitacao;
            roteiroVolta.Solicitacao = solicitacao;
            return solicitacao;
        }
    }
}