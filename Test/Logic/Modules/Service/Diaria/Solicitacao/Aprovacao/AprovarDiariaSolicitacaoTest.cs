namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Diaria.AlcadaAprovacao;
    using Builders.Diaria.Solicitacao;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Administracao.Notificacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoServiceTest
    {
        [Test]
        public void Dado_Aprovar_Solicitação_De_Diária_Em_Que_Nenhuma_Solicitação_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacoes = _service.Aprovar(new List<string>(), _usuarioLogado);

            Assert.False(solicitacoes.First().EhValido, solicitacoes.First().ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Aprovar_Solicitação_De_Diária_Em_Que_A_Solicitação_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorProtocolo(It.IsAny<string>()));

            var solicitacoes = _service.Aprovar(new List<string> { $"{Today.Year}123456" }, _usuarioLogado);

            Assert.False(solicitacoes.First().EhValido, solicitacoes.First().ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Aprovar_Solicitação_De_Diária_Realizada_A_Solicitação_De_Diária_Deve_Possuir_Aprovação_Válida()
        {
            var solicitacao = DiariaSolicitacaoValidaParaAprovacao();
            _repository.Setup(_ => _.ObterPorProtocolo(It.IsAny<string>())).Returns(solicitacao);
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao());
            _notificacaoService.Setup(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>())).Returns(new Notificacao());

            var solicitacoes = _service.Aprovar(new List<string> { $"{Today.Year}123456" }, _usuarioLogado);

            Assert.True(solicitacoes.First().EhValido, solicitacoes.First().ObterMensagensPorExtenso());
            Assert.True(solicitacoes.First().Aprovacoes.Any(a => a.SituacaoDecisaoValorID == ESituacaoDiariaSolicitacaoAprovacao.DEFERIDA
                                                                 && a.DataDecisao.Date == Today && a.UsuarioDecisaoID == _usuarioLogado.UsuarioID));
        }

        [Test]
        public void Dado_Aprovar_Solicitação_De_Diária_Realizada_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var solicitacao = DiariaSolicitacaoValidaParaAprovacao();
            _repository.Setup(_ => _.ObterPorProtocolo(It.IsAny<string>())).Returns(solicitacao);
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao());
            _notificacaoService.Setup(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>())).Returns(new Notificacao());

            var solicitacoes = _service.Aprovar(new List<string> { $"{Today.Year}123456" }, _usuarioLogado);

            Assert.True(solicitacoes.First().EhValido, solicitacoes.First().ObterMensagensPorExtenso());
            Assert.True(solicitacoes.First().DataAtualizacao.HasValue);
            Assert.True(solicitacoes.First().UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacoes.First().UsuarioAtualizacaoID);
            Assert.AreEqual(Today, solicitacoes.First().DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Aprovar_Solicitação_De_Diária_Realizada_Em_Que_A_Alçada_De_Aprovação_Possua_Mais_Aprovadores_Pendentes_De_Aprovação_A_Situação_Da_Solicitação_De_Diária_Não_Deve_Sofrer_Alteração()
        {
            var solicitacao = DiariaSolicitacaoValidaParaAprovacao();
            var cargo = CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoID((int)ECargo.GERENTE)
                .ComNome(ECargo.GERENTE.Descricao())
                .ComSituacao(ESituacaoCargo.ATIVO)
                .Criar();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID((int)EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO)
                .ComDescricao(EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO.Descricao())
                .ComSituacao(ESituacaoArea.ATIVA)
                .AdicionarCargo(cargo)
                .Criar();
            var aprovador = DiariaAlcadaAprovacaoAprovadorBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComOrdem(solicitacao.AlcadaAprovacao.AprovadoresAtivos.Min(a => a.Ordem) + 1)
                .ComSituacao(ESituacaoDiariaAlcadaAprovacaoAprovador.ATIVO)
                .ComCargo(cargo)
                .ComArea(area)
                .Criar();
            solicitacao.AlcadaAprovacao.Aprovadores.Add(aprovador);
            var situacao = solicitacao.SituacaoValorID;
            _repository.Setup(_ => _.ObterPorProtocolo(It.IsAny<string>())).Returns(solicitacao);
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao());
            _usuarioRepository.Setup(_ => _.ObterUsuariosLotadosNaAreaPorCargo(It.IsAny<EArea>(), It.IsAny<ECargo>())).Returns(UsuariosAprovadores());
            _notificacaoService.Setup(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>())).Returns(new Notificacao());

            var solicitacoes = _service.Aprovar(new List<string> { $"{Today.Year}123456" }, _usuarioLogado);

            Assert.True(solicitacoes.First().EhValido, solicitacoes.First().ObterMensagensPorExtenso());
            Assert.AreEqual(situacao, solicitacoes.First().SituacaoValorID);
        }

        [Test]
        public void Dado_Aprovar_Solicitação_De_Diária_Realizada_Em_Que_A_Alçada_De_Aprovação_Possua_Mais_Aprovadores_Pendentes_De_Aprovação_A_Ordem_Atual_De_Aprovação_Deve_Ser_A_Próxima_Ordem_Da_Alçada_De_Aprovação()
        {
            var solicitacao = DiariaSolicitacaoValidaParaAprovacao();
            var cargo = CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoID((int)ECargo.GERENTE)
                .ComNome(ECargo.GERENTE.Descricao())
                .ComSituacao(ESituacaoCargo.ATIVO)
                .Criar();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID((int)EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO)
                .ComDescricao(EArea.DEPARTAMENTO_DE_TECNOLOGIA_DA_INFORMAÇÃO.Descricao())
                .ComSituacao(ESituacaoArea.ATIVA)
                .AdicionarCargo(cargo)
                .Criar();
            var aprovador = DiariaAlcadaAprovacaoAprovadorBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComOrdem(solicitacao.AlcadaAprovacao.AprovadoresAtivos.Min(a => a.Ordem) + 1)
                .ComSituacao(ESituacaoDiariaAlcadaAprovacaoAprovador.ATIVO)
                .ComCargo(cargo)
                .ComArea(area)
                .Criar();
            solicitacao.AlcadaAprovacao.Aprovadores.Add(aprovador);
            _repository.Setup(_ => _.ObterPorProtocolo(It.IsAny<string>())).Returns(solicitacao);
            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao());
            _usuarioRepository.Setup(_ => _.ObterUsuariosLotadosNaAreaPorCargo(It.IsAny<EArea>(), It.IsAny<ECargo>())).Returns(UsuariosAprovadores());
            _notificacaoService.Setup(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>())).Returns(new Notificacao());

            var solicitacoes = _service.Aprovar(new List<string> { $"{Today.Year}123456" }, _usuarioLogado);

            Assert.True(solicitacoes.First().EhValido, solicitacoes.First().ObterMensagensPorExtenso());
            Assert.AreEqual(aprovador.Ordem, solicitacoes.First().OrdemAprovadorAtual);
        }

        [Test]
        public void Dado_Aprovar_Solicitação_De_Diária_Realizada_Em_Que_Não_Possua_Meio_De_Transporte_Aéreo_E_Ônibus_E_A_Alçada_De_Aprovação_Não_Possua_Mais_Aprovadores_Pendentes_De_Aprovação_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Aguardando_Disponibilidade_Orçamentária()
        {
            var solicitacao = DiariaSolicitacaoValidaParaAprovacao();
            _repository.Setup(_ => _.ObterPorProtocolo(It.IsAny<string>())).Returns(solicitacao);

            var solicitacoes = _service.Aprovar(new List<string> { $"{Today.Year}123456" }, _usuarioLogado);

            Assert.True(solicitacoes.First().EhValido, solicitacoes.First().ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_DISPONIBILIDADE_ORÇAMENTÁRIA, solicitacoes.First().SituacaoValorID);
        }

        //[Test]
        //public void Dado_Aprovar_Solicitação_De_Diária_Realizada_Em_Que_Possua_Meio_De_Transporte_Aéreo_E_A_Alçada_De_Aprovação_Não_Possua_Mais_Aprovadores_Pendentes_De_Aprovação_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Aguardando_Cotação()
        //{
        //    var solicitacao = DiariaSolicitacaoValidaParaAprovacao();
        //    solicitacao.RoteirosAtivos.First().MeioTransporteValorID = EMeioTransporte.Aéreo;
        //    _repository.Setup(_ => _.ObterPorProtocolo(It.IsAny<string>())).Returns(solicitacao);
        //    _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao());
        //    _notificacaoService.Setup(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>())).Returns(new Notificacao());

        //    var solicitacoes = _service.Aprovar(new List<string> { $"{Today.Year}123456" }, _usuarioLogado);

        //    Assert.True(solicitacoes.First().EhValido, solicitacoes.First().ObterMensagensPorExtenso());
        //    Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_COTAÇÃO, solicitacoes.First().SituacaoValorID);
        //}

        //[Test]
        //public void Dado_Aprovar_Solicitação_De_Diária_Realizada_Em_Que_Possua_Meio_De_Transporte_Ônibus_E_A_Alçada_De_Aprovação_Não_Possua_Mais_Aprovadores_Pendentes_De_Aprovação_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Aguardando_Cotação()
        //{
        //    var solicitacao = DiariaSolicitacaoValidaParaAprovacao();
        //    solicitacao.RoteirosAtivos.First().MeioTransporteValorID = EMeioTransporte.Ônibus;
        //    _repository.Setup(_ => _.ObterPorProtocolo(It.IsAny<string>())).Returns(solicitacao);
        //    _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(new MensagemPadrao());
        //    _notificacaoService.Setup(_ => _.Inserir(It.IsAny<Notificacao>(), It.IsAny<UsuarioLogado>())).Returns(new Notificacao());

        //    var solicitacoes = _service.Aprovar(new List<string> { $"{Today.Year}123456" }, _usuarioLogado);

        //    Assert.True(solicitacoes.First().EhValido, solicitacoes.First().ObterMensagensPorExtenso());
        //    Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_COTAÇÃO, solicitacoes.First().SituacaoValorID);
        //}

        private DiariaSolicitacao DiariaSolicitacaoValidaParaAprovacao()
        {
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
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
                .ComDiariaAlcadaAprovacaoID(1)
                .AdicionarAprovador(aprovador)
                .Criar();
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComNumeroProtocolo($"{Today.Year}123456")
                .ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária)
                .Criar();
            var usuarioCadastro = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("99999999999")
                .ComNome("Pessoa Física")
                .ComPessoaID(_usuarioLogado.PessoaID)
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .ComUsuario()
                .Criar();
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_APROVAÇÃO)
                .ComPessoaFisica(pessoaFisica)
                .AdicionarRoteiro(roteiroIda)
                .ComProtocolo(protocolo)
                .ComOrdemAprovadorAtual(aprovador.Ordem)
                .ComAlcadaAprovacao(alcadaAprovacao)
                .ComUsuarioCadastro(usuarioCadastro)
                .Criar();
        }
    }
}