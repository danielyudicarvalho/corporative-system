namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Cadastro;
    using Builders.Diaria;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Administracao.Notificacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Diaria.EspeciePagamento;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoServiceTest
    {
        [Test]
        public void Dado_Gerar_Cálculo_Roteiro_Realizado_De_Uma_Solicitação_De_Diária_Aéreo_Com_Auxílio_Traslado_O_Roteiro_Deve_Possuir_Cálculo_Ativo_De_Auxílio_Traslado()
        {
            var solicitacao = DiariaSolicitacaoPasso6Valida(ETipoBeneficiario.Presidente);
            solicitacao.Roteiros.Clear();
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
                .ComDataHoraFim(Now.AddDays(3))
                .ComMunicipioDestino(municipioDestino)
                .ComMeioTransporte(EMeioTransporte.Aéreo)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComAuxilioTraslado()
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            var roteiroVolta = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(roteiroIda.Numero + 1)
                .ComDataHoraInicio(roteiroIda.DataHoraFim)
                .ComMunicipioOrigem(municipioDestino)
                .ComDataHoraFim(roteiroIda.DataHoraFim.AddHours(5))
                .ComMunicipioDestino(municipioOrigem)
                .ComMeioTransporte(EMeioTransporte.Aéreo)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComRetorno()
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            solicitacao.Roteiros.Add(roteiroIda);
            solicitacao.Roteiros.Add(roteiroVolta);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaDiaria(It.IsAny<ETipoBeneficiario>(), It.IsAny<EUF>())).Returns(EspeciePagamentoDiaria((EUF)municipioDestino.UnidadeFederativaID, solicitacao.TipoBeneficiarioValorID, 100));
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaPorEspecie(It.IsAny<EEspeciePagamento>())).Returns(EspeciePagamentoAuxilioTraslado(100));
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao());
            _usuarioRepository.Setup(_ => _.ObterUsuariosLotadosNaAreaPorCargo(It.IsAny<EArea>(), It.IsAny<ECargo>())).Returns(UsuariosAprovadores());
            _notificacaoService.Setup(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>())).Returns(new Notificacao());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.GerarCalculoRoteiro(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.RoteirosAtivos.Any(r => r.CalculosAtivos.Any(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Auxílio_Traslado)));
            Assert.AreEqual(1, solicitacao.RoteirosAtivos.Count(r => r.CalculosAtivos.Any(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Auxílio_Traslado)));
        }

        [Test]
        public void Dado_Informar_Demonstrativo_De_Despesa_Realizado_De_Uma_Solicitação_De_Diária_Aéreo_Com_Auxílio_Traslado_O_Roteiro_Deve_Possuir_Cálculo_Ativo_De_Auxílio_Traslado()
        {
            var solicitacao = DiariaSolicitacaoPasso6Valida(ETipoBeneficiario.Presidente);
            solicitacao.Roteiros.Clear();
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
                .ComDataHoraFim(Now.AddDays(3))
                .ComMunicipioDestino(municipioDestino)
                .ComMeioTransporte(EMeioTransporte.Aéreo)
                .ComDataPrevisaoVoo(Now.AddHours(1))
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComAuxilioTraslado()
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            var roteiroVolta = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(roteiroIda.Numero + 1)
                .ComDataHoraInicio(roteiroIda.DataHoraFim)
                .ComMunicipioOrigem(municipioDestino)
                .ComDataHoraFim(roteiroIda.DataHoraFim.AddHours(5))
                .ComMunicipioDestino(municipioOrigem)
                .ComMeioTransporte(EMeioTransporte.Aéreo)
                .ComDataPrevisaoVoo(roteiroIda.DataHoraFim)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComRetorno()
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            solicitacao.Roteiros.Add(roteiroIda);
            solicitacao.Roteiros.Add(roteiroVolta);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaDiaria(It.IsAny<ETipoBeneficiario>(), It.IsAny<EUF>())).Returns(EspeciePagamentoDiaria((EUF)municipioDestino.UnidadeFederativaID, solicitacao.TipoBeneficiarioValorID, 100));
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaPorEspecie(It.IsAny<EEspeciePagamento>())).Returns(EspeciePagamentoAuxilioTraslado(100));
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.InformarDemonstrativoDespesa(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.RoteirosAtivos.Any(r => r.CalculosAtivos.Any(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Auxílio_Traslado)));
            Assert.AreEqual(1, solicitacao.RoteirosAtivos.Count(r => r.CalculosAtivos.Any(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Auxílio_Traslado)));
        }

        private DiariaEspeciePagamento EspeciePagamentoAuxilioTraslado(decimal valor)
        {
            return DiariaEspeciePagamentoBuilder
                .CriarUmaNovaEspeciePagamento()
                .ComDiariaEspeciePagamentoID(1)
                .ComEspecie(EEspeciePagamento.Auxílio_Traslado)
                .ComValor(valor)
                .ComSituacao(ESituacaoDiariaEspeciePagamento.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
        }
    }
}