namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Administracao;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Diaria.AlcadaAprovacao;
    using Builders.Diaria.Solicitacao;
    using Builders.Financeiro;
    using Builders.GestaoPessoal.Colaborador;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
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
        public void Dado_Substituir_Para_Corrigir_Em_Que_A_Solicitação_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var solicitacao = _service.SubstituirParaCorrigir(1, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Substituir_Para_Corrigir_Realizado_A_Situação_Da_Solicitação_De_Diária_Pai_Deve_Ser_Substituída()
        {
            var solicitacao = SolicitacaoAguardandoCorrecao();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);

            var novaSolicitacao = _service.SubstituirParaCorrigir(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(novaSolicitacao.EhValido, novaSolicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.SUBSTITUÍDA, novaSolicitacao.SolicitacaoPai.SituacaoValorID);
        }

        [Test]
        public void Dado_Substituir_Para_Corrigir_Realizado_Os_Campos_De_Atualização_Da_Solicitação_De_Diária_Pai_Devem_Estar_Preenchidos_E_Devem_Ser_Válidos()
        {
            var solicitacao = SolicitacaoAguardandoCorrecao();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);

            var novaSolicitacao = _service.SubstituirParaCorrigir(1, _usuarioLogado);

            Assert.True(novaSolicitacao.EhValido, novaSolicitacao.ObterMensagensPorExtenso());
            Assert.True(novaSolicitacao.SolicitacaoPai.UsuarioAtualizacaoID.HasValue);
            Assert.True(novaSolicitacao.SolicitacaoPai.DataAtualizacao.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, novaSolicitacao.SolicitacaoPai.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, novaSolicitacao.SolicitacaoPai.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Substituir_Para_Corrigir_Realizado_A_Solicitação_De_Diária_Pai_Deve_Possuir_Histórico_Válido()
        {
            var solicitacao = SolicitacaoAguardandoCorrecao();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);

            var novaSolicitacao = _service.SubstituirParaCorrigir(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(novaSolicitacao.EhValido, novaSolicitacao.ObterMensagensPorExtenso());
            Assert.True(novaSolicitacao.SolicitacaoPai.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação && h.SituacaoValorID == ESituacaoDiariaSolicitacao.SUBSTITUÍDA));
        }

        [Test]
        public void Dado_Substituir_Para_Corrigir_Realizado_A_Solicitação_De_Diária_Deve_Ser_A_Cópia_Da_Solicitação_De_Diária_Pai()
        {
            var solicitacao = SolicitacaoAguardandoCorrecao();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);

            var novaSolicitacao = _service.SubstituirParaCorrigir(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(novaSolicitacao.EhValido, novaSolicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(solicitacao.DiariaSolicitacaoID, novaSolicitacao.DiariaSolicitacaoPaiID);
            Assert.AreEqual(solicitacao.PessoaFisicaID, novaSolicitacao.PessoaFisicaID);
            Assert.AreEqual(solicitacao.Nome, novaSolicitacao.Nome);
            Assert.AreEqual(solicitacao.TipoBeneficiarioValorID, novaSolicitacao.TipoBeneficiarioValorID);
            Assert.AreEqual(solicitacao.TipoParticipacaoValorID, novaSolicitacao.TipoParticipacaoValorID);
            Assert.AreEqual(solicitacao.DataInicioEvento, novaSolicitacao.DataInicioEvento);
            Assert.AreEqual(solicitacao.DataFimEvento, novaSolicitacao.DataFimEvento);
            Assert.AreEqual(solicitacao.ValorEvento, novaSolicitacao.ValorEvento);
            Assert.AreEqual(solicitacao.ValorEventoPagoCrea, novaSolicitacao.ValorEventoPagoCrea);
            Assert.AreEqual(solicitacao.AgendaReuniaoID, novaSolicitacao.AgendaReuniaoID);
            Assert.AreEqual(solicitacao.Objetivo, novaSolicitacao.Objetivo);
            Assert.AreEqual(solicitacao.Justificativa, novaSolicitacao.Justificativa);
            Assert.AreEqual(solicitacao.DiariaAlcadaAprovacaoID, novaSolicitacao.DiariaAlcadaAprovacaoID);
            Assert.AreEqual(solicitacao.DiariaAutorizadorID, novaSolicitacao.DiariaAutorizadorID);
            Assert.AreEqual(solicitacao.RoteirosAtivos.Count(), novaSolicitacao.Roteiros.Count);
            Assert.AreEqual(solicitacao.AnexosAtivos.Count(a => a.TipoAnexoValorID == ETipoAnexoSolicitacaoDiaria.Anexo), novaSolicitacao.Anexos.Count);
        }

        [Test]
        public void Dado_Substituir_Para_Corrigir_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Válido()
        {
            var solicitacao = SolicitacaoAguardandoCorrecao();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);

            var novaSolicitacao = _service.SubstituirParaCorrigir(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(novaSolicitacao.EhValido, novaSolicitacao.ObterMensagensPorExtenso());
            Assert.True(novaSolicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Passo_1________Dados_Beneficiário
                && h.Nome == solicitacao.Nome
                && h.PessoaFisicaID == solicitacao.PessoaFisicaID
                && h.TipoBeneficiarioValorID == solicitacao.TipoBeneficiarioValorID
                && h.TipoParticipacaoValorID == solicitacao.TipoParticipacaoValorID
                && h.SituacaoValorID == ESituacaoDiariaSolicitacao.PENDENTE));
        }

        private DiariaSolicitacao SolicitacaoAguardandoCorrecao()
        {
            var pessoa = PessoaBuilder
               .CriarUmaNovaPessoa()
               .ComCpfCnpj("99999999999")
               .ComNome("Pessoa Física")
               .ComPessoaID(15)
               .Criar();
            var cargo = CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoID((int)ECargo.PRESIDENTE)
                .ComNome(ECargo.PRESIDENTE.Descricao())
                .ComSituacao(ESituacaoCargo.ATIVO)
                .ComTipoBeneficiarioDiaria(ETipoBeneficiario.Presidente)
                .Criar();
            var enquadramento = ColaboradorEnquadramentoFuncionalBuilder
                .CriarUmNovaColaboradorEnquadramentoFuncional()
                .ComColaboradorEnquadramentoFuncionalID(1574269)
                .ComDataInicio(Today.AddMonths(-5))
                .ComCargo(cargo)
                .ComSituacao(ESituacaoColaboradorEnquadramentoFuncional.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            var colaborador = ColaboradorBuilder
                .CriarUmNovoColaborador()
                .ComEnquadramentoFuncional(enquadramento)
                .AdicionarEnquadramentoFuncional(enquadramento)
                .ComSituacao(ESituacaoColaborador.ATIVO)
                .Criar();
            var contaBancaria = ContaBancariaBuilder
                .CriarUmaNovaContaBancaria()
                .ComSituacao(ESituacaoContaBancaria.ATIVA)
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .AdicionarColaborador(colaborador)
                .AdicionarContaBancaria(contaBancaria)
                .Criar();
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
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComAuxilioTraslado()
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            var horaInicioVolta = roteiroIda.DataHoraFim;
            var horaFimVolta = horaInicioVolta.AddHours(1);
            var roteiroVolta = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(roteiroIda.Numero + 1)
                .ComDataHoraInicio(horaInicioVolta)
                .ComMunicipioOrigem(roteiroIda.MunicipioDestino)
                .ComDataHoraFim(horaFimVolta)
                .ComMunicipioDestino(roteiroIda.MunicipioOrigem)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComRetorno()
                .Criar();
            var aprovador = DiariaAlcadaAprovacaoAprovadorBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComDiariaAlcadaAprovacaoAprovadorID(1)
                .ComOrdem(1)
                .ComSituacao(ESituacaoDiariaAlcadaAprovacaoAprovador.ATIVO)
                .ComCargoID(_usuarioLogado.PessoaAreas.Last().CargoID ?? 0)
                .ComAreaID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .Criar();
            var alcadaAprovacao = DiariaAlcadaAprovacaoBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComAreaID((int)EArea.PRESIDÊNCIA)
                .ComDiariaAlcadaAprovacaoID(15)
                .ComSituacao(ESituacaoDiariaAlcadaAprovacao.ATIVA)
                .ComUsuarioCadastroID(22)
                .AdicionarAprovador(aprovador)
                .ComDataCadastro(Now.AddDays(-6))
                .ComTipoParticipacao(ETipoParticipacao.Evento)
                .Criar();
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComNumeroProtocolo($"{Today.Year}123456")
                .ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária)
                .Criar();
            var anexo = DiariaSolicitacaoAnexoBuilder
                .CriarUmaNovaDiariaSolicitacaoAnexo()
                .ComoTipoAnexoSolicitacaoDiaria(ETipoAnexoSolicitacaoDiaria.Anexo)
                .ComSituacao(ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO)
                .Criar();
            var solicitacao = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComPessoaFisica(pessoaFisica)
                .ComNome("Pessoa Física")
                .ComTipoBeneficiario(pessoaFisica.ColaboradoresAtivos.Last().EnquadramentoFuncional.Cargo.TipoBeneficiarioDiariaValorID)
                .ComTipoParticipacao(ETipoParticipacao.Evento)
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_CORREÇÃO)
                .ComDataInicioEvento(Now)
                .ComDataFimEvento(Now.AddDays(5))
                .ComValorEvento(1500)
                .ComObjetivo("Objetivo")
                .ComJustificativa("Justificativa")
                .AdicionarRoteiro(roteiroIda)
                .AdicionarRoteiro(roteiroVolta)
                .ComProtocolo(protocolo)
                .ComAlcadaAprovacao(alcadaAprovacao)
                .AdicionarAnexo(anexo)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();

            roteiroIda.Solicitacao = solicitacao;
            roteiroVolta.Solicitacao = solicitacao;
            return solicitacao;
        }
    }
}