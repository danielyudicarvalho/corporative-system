namespace Test.Logic.Modules.Service.Diaria.Prestacao
{
    using Builders.Cadastro.Arquivo;
    using Builders.Diaria.Prestacao;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria.PrestacaoConta;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Test.Logic.Builders.Cadastro;
    using Test.Logic.Builders.Cadastro.PessoaFisica;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public partial class PrestacaoContaDiariaTest
    {
        [Test]
        public void Ao_Realizar_Uma_Prestacao_De_Contas_E_Não_Encontrar_A_Diária_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>()));

            var diaria = _service.Inserir(Guid.NewGuid(), PrestacaoContaTela(), nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Uma_Prestacao_De_Contas_E_A_Situação_Da_Diária_Não_For_AGUARDANDO_PRESTAÇÃO_DE_CONTAS_Ou_PRESTAÇÃO_DE_CONTAS_REJEITADA_Retornar_Quebra_De_Regra()
        {
            var diariaBD = ObterDiariaSolicitacao();
            diariaBD.SituacaoValorID = ESituacaoDiariaSolicitacao.BLOQUEADA;

            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(diariaBD);

            var diaria = _service.Inserir(Guid.NewGuid(), PrestacaoContaTela(), nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Uma_Prestacao_De_Contas_E_Não_For_Possível_Gerar_Protocolo_Retornar_Quebra_De_Regra()
        {
            protocoloService.Setup(x => x.GerarProtocolo(It.IsAny<ETipoProtocolo>()))
                .Returns(new Protocolo { EhValido = false });
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaSolicitacao());
            var prestacao = PrestacaoContaTela();
            prestacao.RelatorioPrestacao = null;

            var diaria = _service.Inserir(Guid.NewGuid(), prestacao, nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Uma_Prestacao_De_Contas_E_Não_Informar_O_Relatorio_Retornar_Quebra_De_Regra()
        {
            protocoloService.Setup(x => x.GerarProtocolo(It.IsAny<ETipoProtocolo>()))
                .Returns(ProtocoloBuilder.CriarUmNovoProtocolo().ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária).ComNumeroProtocolo("123").ComProtocoloID(87).Criar);
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaSolicitacao());
            var prestacao = PrestacaoContaTela();
            prestacao.RelatorioPrestacao = null;

            var diaria = _service.Inserir(Guid.NewGuid(), prestacao, nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Uma_Prestacao_De_Contas_E_Não_Informar_O_Anexo_Do_Relatorio_Retornar_Sucesso()
        {
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaSolicitacao());
            protocoloService.Setup(x => x.GerarProtocolo(It.IsAny<ETipoProtocolo>()))
                .Returns(ProtocoloBuilder.CriarUmNovoProtocolo().ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária).ComNumeroProtocolo("123").ComProtocoloID(87).Criar);
            var prestacao = PrestacaoContaTela();
            prestacao.Anexos.Clear();

            var diaria = _service.Inserir(Guid.NewGuid(), prestacao, nomeBanco, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Uma_Prestacao_De_Contas_De_Diária_Que_Tenha_Roteiro_Com_Passagem_De_Ônibus_Ou_Aerea_E_Não_Informar_O_Anexo_Do_Bilhete_Retornar_Quebra_De_Regra()
        {
            var solicitacaoBD = ObterDiariaSolicitacao();

            solicitacaoBD.Roteiros.Add(DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComMeioTransporte(EMeioTransporte.Aéreo)
                .ComDiariaDeslocamentoTerrestreID(5)
                .ComDiariaSolicitacaoRoteiroID(5)
                .Criar());

            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacaoBD);
            protocoloService.Setup(x => x.GerarProtocolo(It.IsAny<ETipoProtocolo>()))
                .Returns(ProtocoloBuilder.CriarUmNovoProtocolo().ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária).ComNumeroProtocolo("123").ComProtocoloID(87).Criar);
            var prestacao = PrestacaoContaTela();
            prestacao.Itens.Add(DiariaPrestacaoContaItemBuilder.CriarUmNovoItem().ComDiariaSolicitacaoRoteiroID(5).Criar());

            var diaria = _service.Inserir(Guid.NewGuid(), prestacao, nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Uma_Prestacao_De_Contas_De_Diária_Que_Tenha_Roteiro_Veiculo_Proprio_E_Não_Informar_O_Placa_Retornar_Quebra_De_Regra()
        {
            var solicitacaoBD = ObterDiariaSolicitacao();

            solicitacaoBD.Roteiros.Add(DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComMeioTransporte(EMeioTransporte.Veículo_Próprio)
                .ComDiariaDeslocamentoTerrestreID(5)
                .ComDiariaSolicitacaoRoteiroID(5)
                .Criar());

            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacaoBD);
            protocoloService.Setup(x => x.GerarProtocolo(It.IsAny<ETipoProtocolo>()))
                .Returns(ProtocoloBuilder.CriarUmNovoProtocolo().ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária).ComNumeroProtocolo("123").ComProtocoloID(87).Criar);
            var prestacao = PrestacaoContaTela();
            prestacao.Itens.Add(DiariaPrestacaoContaItemBuilder
                .CriarUmNovoItem()
                .ComDiariaSolicitacaoRoteiroID(5)
                .ComMarca("FORD")
                .ComModelo("FOCUS")
                .Criar());

            var diaria = _service.Inserir(Guid.NewGuid(), prestacao, nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Uma_Prestacao_De_Contas_De_Diária_Que_Tenha_Roteiro_Veiculo_Proprio_E_Não_Informar_O_Modelo_Retornar_Quebra_De_Regra()
        {
            var solicitacaoBD = ObterDiariaSolicitacao();

            solicitacaoBD.Roteiros.Add(DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComMeioTransporte(EMeioTransporte.Veículo_Próprio)
                .ComDiariaDeslocamentoTerrestreID(5)
                .ComDiariaSolicitacaoRoteiroID(5)
                .Criar());

            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacaoBD);
            protocoloService.Setup(x => x.GerarProtocolo(It.IsAny<ETipoProtocolo>()))
                .Returns(ProtocoloBuilder.CriarUmNovoProtocolo().ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária).ComNumeroProtocolo("123").ComProtocoloID(87).Criar);
            var prestacao = PrestacaoContaTela();
            prestacao.Itens.Add(DiariaPrestacaoContaItemBuilder
                .CriarUmNovoItem()
                .ComDiariaSolicitacaoRoteiroID(5)
                .ComMarca("FORD")
                .ComPlaca("QAD4565")
                .Criar());

            var diaria = _service.Inserir(Guid.NewGuid(), prestacao, nomeBanco, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Realizar_Uma_Prestacao_De_Contas_De_Diária_Que_Tenha_Roteiro_Veiculo_Proprio_Informar_Todos_Dados_Retornar_Sucesso()
        {
            var solicitacaoBD = ObterDiariaSolicitacao();

            solicitacaoBD.Roteiros.Add(DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComMeioTransporte(EMeioTransporte.Veículo_Próprio)
                .ComDiariaDeslocamentoTerrestreID(5)
                .ComDiariaSolicitacaoRoteiroID(5)
                .Criar());

            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacaoBD);
            protocoloService.Setup(x => x.GerarProtocolo(It.IsAny<ETipoProtocolo>()))
                .Returns(ProtocoloBuilder.CriarUmNovoProtocolo().ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária).ComNumeroProtocolo("123").ComProtocoloID(87).Criar);
            var prestacao = PrestacaoContaTela();
            prestacao.Itens.Add(DiariaPrestacaoContaItemBuilder
                .CriarUmNovoItem()
                .ComDiariaSolicitacaoRoteiroID(5)
                .ComMarca("FORD")
                .ComPlaca("QAD4565")
                .ComModelo("FOCUS")
                .Criar());

            var diaria = _service.Inserir(Guid.NewGuid(), prestacao, nomeBanco, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Realizar_Uma_Prestacao_De_Contas_Que_Satisfaca_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaSolicitacao());
            protocoloService.Setup(x => x.GerarProtocolo(It.IsAny<ETipoProtocolo>()))
                .Returns(ProtocoloBuilder.CriarUmNovoProtocolo().ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária).ComNumeroProtocolo("123").ComProtocoloID(87).Criar);
            var diaria = _service.Inserir(Guid.NewGuid(), PrestacaoContaTela(), nomeBanco, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Uma_Prestacao_De_Contas_A_Situação_Da_Mesma_Deve_Ser_AGUARDANDO_CONFIRMAÇÃO()
        {
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaSolicitacao());
            protocoloService.Setup(x => x.GerarProtocolo(It.IsAny<ETipoProtocolo>()))
                .Returns(ProtocoloBuilder.CriarUmNovoProtocolo().ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária).ComNumeroProtocolo("123").ComProtocoloID(87).Criar);
            var diaria = _service.Inserir(Guid.NewGuid(), PrestacaoContaTela(), nomeBanco, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_CONFIRMAÇÃO, diaria.SituacaoValorID);
        }

        [Test]
        public void Ao_Realizar_Uma_Prestacao_De_Contas_Deve_Possuir_O_Último_Histórico_Atualizar_Situação()
        {
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaSolicitacao());
            protocoloService.Setup(x => x.GerarProtocolo(It.IsAny<ETipoProtocolo>()))
                .Returns(ProtocoloBuilder.CriarUmNovoProtocolo().ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária).ComNumeroProtocolo("123").ComProtocoloID(87).Criar);
            var diaria = _service.Inserir(Guid.NewGuid(), PrestacaoContaTela(), nomeBanco, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDiariaSolicitacao.Atualizar_Situação, diaria.Historicos.Last().AcaoValorID);
            Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_CONFIRMAÇÃO, diaria.Historicos.Last().SituacaoValorID);
        }

        private DiariaPrestacaoConta PrestacaoContaTela()
        {

            return DiariaPrestacaoContaBuilder.CriarUmaNovaPrestacaoDeContas()
                .ComDiariaSolicitacaoID(5)
                .ComRelatorioPrestacao("Teste")
                .AdicionarAnexo(AnexoBuilder.CriarUmNovoAnexo()
                    .ComArquivo(new byte[5])
                    .ComSumarioAnexo(SumarioAnexoBuilder.CriarUmNovoAnexo().ComSumarioAnexoID(8).Criar())
                    .Criar())
                .Criar();
        }
        private DiariaSolicitacao ObterDiariaSolicitacao()
        {
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComTipoBeneficiario(ETipoBeneficiario.Empregado)
                .ComPessoaFisica(PessoaFisicaBuilder
                    .CriarUmaNovaPessoaFisica()
                    .ComPessoa(PessoaBuilder
                        .CriarUmaNovaPessoa()
                        .ComCpfCnpj("99999999999")
                        .ComNome("Pessoa Física")
                        .ComPessoaID(15)
                        .Criar()).Criar())
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_PRESTAÇÃO_DE_CONTAS)
                .ComDiariaSolicitacaoID(5)
                .Criar();
        }
    }
}