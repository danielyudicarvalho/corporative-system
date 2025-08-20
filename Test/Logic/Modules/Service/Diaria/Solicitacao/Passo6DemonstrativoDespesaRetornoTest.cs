namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Cadastro;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Administracao.Notificacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoServiceTest
    {
        [Test]
        public void Dado_Gerar_Cálculo_Roteiro_Realizado_De_Uma_Solicitação_De_Diária_Em_Que_O_Roteiro_Seja_De_Retorno_No_Mesmo_Dia_O_Roteiro_De_Retorno_Deve_Possuir_Cálculo_Ativo_De_Meia_Diária_Com_Metade_Do_Valor_Da_Diária_Inteira()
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
                .ComDataHoraFim(Now.AddHours(3))
                .ComMunicipioDestino(municipioDestino)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            var roteiroVolta = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(roteiroIda.Numero + 1)
                .ComDataHoraInicio(roteiroIda.DataHoraFim.AddHours(1))
                .ComMunicipioOrigem(municipioDestino)
                .ComDataHoraFim(roteiroIda.DataHoraFim.AddHours(3))
                .ComMunicipioDestino(municipioOrigem)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComRetorno()
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            solicitacao.Roteiros.Add(roteiroIda);
            solicitacao.Roteiros.Add(roteiroVolta);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaDiaria(It.IsAny<ETipoBeneficiario>(), It.IsAny<EUF>())).Returns(EspeciePagamentoDiaria((EUF)municipioOrigem.UnidadeFederativaID, solicitacao.TipoBeneficiarioValorID, 100));
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao());
            _usuarioRepository.Setup(_ => _.ObterUsuariosLotadosNaAreaPorCargo(It.IsAny<EArea>(), It.IsAny<ECargo>())).Returns(UsuariosAprovadores());
            _notificacaoService.Setup(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>())).Returns(new Notificacao());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.GerarCalculoRoteiro(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.RoteirosAtivos.Any(r => r.Retorno && r.CalculosAtivos.Any()));
            Assert.True(solicitacao.RoteirosAtivos.Any(r => r.Retorno && r.CalculosAtivos.All(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Diária && c.MeiaDiaria)));
            Assert.AreEqual(new decimal(0.5), solicitacao.RoteirosAtivos.Last(r => r.Retorno).CalculosAtivos.First(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Diária && c.MeiaDiaria).Quantidade);
        }

        [Test]
        public void Dado_Gerar_Cálculo_Roteiro_Realizado_De_Uma_Solicitação_De_Diária_Em_Que_O_Roteiro_Seja_De_Retorno_Com_Pernoite_O_Roteiro_De_Retorno_Deve_Possuir_Cálculo_Ativo_De_Meia_Diária_Com_Metade_Do_Valor_Da_Diária_Inteira_Mais_Cálculo_Ativo_De_Diária_Inteira()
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
                .ComDataHoraFim(Now.AddHours(3))
                .ComMunicipioDestino(municipioDestino)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            var dataVolta = roteiroIda.DataHoraFim.AddHours(1);
            var roteiroVolta = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(roteiroIda.Numero + 1)
                .ComDataHoraInicio(dataVolta)
                .ComMunicipioOrigem(municipioDestino)
                .ComDataHoraFim(dataVolta.AddDays(3))
                .ComMunicipioDestino(municipioOrigem)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComRetorno()
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            solicitacao.Roteiros.Add(roteiroIda);
            solicitacao.Roteiros.Add(roteiroVolta);
            var valorDiariaInteira = new decimal(100.99);
            var valorMeiaDiaria = decimal.Round(valorDiariaInteira / 2, 2);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacao);
            _especiePagamentoRepository.Setup(_ => _.ObterEspecieAtivaDiaria(It.IsAny<ETipoBeneficiario>(), It.IsAny<EUF>())).Returns(EspeciePagamentoDiaria((EUF)municipioOrigem.UnidadeFederativaID, solicitacao.TipoBeneficiarioValorID, valorDiariaInteira));
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracoesAtivasPorModulo(It.IsAny<EModulo>())).Returns(ConfiguracoesModuloDiaria().AsQueryable());
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao());
            _usuarioRepository.Setup(_ => _.ObterUsuariosLotadosNaAreaPorCargo(It.IsAny<EArea>(), It.IsAny<ECargo>())).Returns(UsuariosAprovadores());
            _notificacaoService.Setup(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>())).Returns(new Notificacao());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            solicitacao = _service.GerarCalculoRoteiro(solicitacao.DiariaSolicitacaoID, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.RoteirosAtivos.Any(r => r.Retorno && r.CalculosAtivos.Any()));
            Assert.True(solicitacao.RoteirosAtivos.Any(r => r.Retorno && r.CalculosAtivos.Any(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Diária && c.MeiaDiaria && c.ValorUnitario == valorDiariaInteira && c.ValorTotal == valorMeiaDiaria)));
            Assert.AreEqual(new decimal(0.5), solicitacao.RoteirosAtivos.Last(r => r.Retorno).CalculosAtivos.First(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Diária && c.MeiaDiaria).Quantidade);
            Assert.AreEqual(roteiroVolta.ObterTotalDiasEntrePeriodo(null), solicitacao.RoteirosAtivos.Last(r => r.Retorno).CalculosAtivos.First(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Diária && !c.MeiaDiaria).Quantidade);
        }
    }
}