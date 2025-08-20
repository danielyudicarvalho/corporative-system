namespace Test.Logic.Modules.Service.Reuniao.Votacao
{
    using Builders.Reuniao.Votacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Reuniao;
    using global::Domain.Logic.Entities.Reuniao.Votacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    public partial class ReuniaoServiceTest
    {
        [Test]
        public void Ao_Colocar_Itens_Em_Votacao_E_Nao_Encontrar_Reuniao_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));

            var reuniao = _service.ColocarEmVotacao(codigo, ETipoVotacaoReuniao.Maioria_Simples, new List<int>(), _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Colocar_Itens_Em_Votacao_E_Nao_Informar_Nenhum_Item_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaColocarEmVotacao());

            var reuniao = _service.ColocarEmVotacao(codigo, ETipoVotacaoReuniao.Maioria_Simples, new List<int>(), _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Colocar_Itens_Em_Votacao_E_Nao_A_Reuniao_Nao_Estiver_Com_A_Situacao_Em_Andamento_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ReuniaoValidaParaColocarEmVotacao();
            reuniaoBD.SituacaoValorID = ESituacaoReuniao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = _service.ColocarEmVotacao(codigo, ETipoVotacaoReuniao.Maioria_Simples, new List<int> { 1 }, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Colocar_Itens_Em_Votacao_E_Ja_Possuir_Item_Em_Votacao_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ReuniaoValidaParaColocarEmVotacao();
            reuniaoBD.Votacoes.Add(ReuniaoVotacaoBuilder.CriarUmaNovaVotacao().ComSituacao(ESituacaoReuniaoVotacao.EM_VOTAÇÃO).Criar());
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = _service.ColocarEmVotacao(codigo, ETipoVotacaoReuniao.Maioria_Simples, new List<int> { 1 }, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Colocar_Itens_Em_Votacao_E_Ja_Possuir_Item_AGUARDANDO_VOTAÇÃO_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ReuniaoValidaParaColocarEmVotacao();
            reuniaoBD.Votacoes.Add(ReuniaoVotacaoBuilder.CriarUmaNovaVotacao().ComSituacao(ESituacaoReuniaoVotacao.AGUARDANDO_VOTAÇÃO).Criar());
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = _service.ColocarEmVotacao(codigo, ETipoVotacaoReuniao.Maioria_Simples, new List<int> { 1 }, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colocar_Em_Votação_Em_Que_A_Reunião_Possua_Votação_Encerrada_Aguardando_Desempate_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaColocarEmVotacao();
            var votacao = ReuniaoVotacaoBuilder
                .CriarUmaNovaVotacao()
                .ComSituacao(ESituacaoReuniaoVotacao.ENCERRADA)
                .ComResultado(EResultadoVotacao.Empate)
                .Criar();
            reuniao.Votacoes.Add(votacao);
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.ColocarEmVotacao(codigo, ETipoVotacaoReuniao.Maioria_Simples, new List<int> { 1 }, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Colocar_Itens_Em_Votacao_E_Nao_Informar_O_Tipo_Da_Votacao_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ReuniaoValidaParaColocarEmVotacao();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = _service.ColocarEmVotacao(codigo, 0, new List<int> { 1 }, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Colocar_Itens_Em_Votacao_E_E_O_Item_Informado_Nao_Estiver_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            var reuniaoBD = ReuniaoValidaParaColocarEmVotacao();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = _service.ColocarEmVotacao(codigo, ETipoVotacaoReuniao.Maioria_Simples, new List<int> { 0 }, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Colocar_Itens_Em_Votacao_E_Nao_Possuir_Participante_Apto_A_Votar_Retornar_Sucesso()
        {
            var reuniaoBD = ReuniaoValidaParaColocarEmVotacao();
            reuniaoBD.Participantes.First().AcaoValorID = EAcaoParticipanteReuniao.Não_Vota;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = _service.ColocarEmVotacao(codigo, ETipoVotacaoReuniao.Maioria_Simples, new List<int> { 1 }, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Colocar_Itens_Em_Votacao_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var reuniaoBD = ReuniaoValidaParaColocarEmVotacao();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);

            var reuniao = _service.ColocarEmVotacao(codigo, ETipoVotacaoReuniao.Maioria_Simples, new List<int> { 1 }, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Colocar_Itens_Em_Votacao_O_Tipo_E_Os_Itens_Devem_Corresponder_Ao_Informados()
        {
            var reuniaoBD = ReuniaoValidaParaColocarEmVotacao();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);
            var tipoVotacao = ETipoVotacaoReuniao.Maioria_Simples;
            var itensIDs = new List<int> { 1 };

            var reuniao = _service.ColocarEmVotacao(codigo, tipoVotacao, itensIDs, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(tipoVotacao, reuniao.Votacoes.Last().TipoVotacaoValorID);
            Assert.AreEqual(itensIDs, reuniao.Votacoes.Last().ItensVotacao.Select(x => x.ReuniaoItemID).ToList());
        }

        [Test]
        public void Ao_Colocar_Itens_Em_Votacao_A_Situacao_Da_Votacao_E_Seus_Itens_Deve_Ser_AGUARDANDO_VOTAÇÃO()
        {
            var reuniaoBD = ReuniaoValidaParaColocarEmVotacao();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniaoBD);
            var tipoVotacao = ETipoVotacaoReuniao.Maioria_Simples;
            var itensIDs = new List<int> { 1 };

            var reuniao = _service.ColocarEmVotacao(codigo, tipoVotacao, itensIDs, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoVotacao.AGUARDANDO_VOTAÇÃO, reuniao.Votacoes.Last().SituacaoValorID);
            Assert.True(reuniao.Votacoes.Last().ItensVotacao.All(x => x.Item.SituacaoValorID == ESituacaoReuniaoItem.AGUARDANDO_VOTAÇÃO));
        }

        private Reuniao ReuniaoValidaParaColocarEmVotacao()
        {
            return ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.EM_ANDAMENTO)
                .ComCodigo(codigo)
                .AdicionarItem(ReuniaoItemBuilder
                    .CriarUmNovoItem()
                    .ComReuniaoItemID(1)
                    .ComSituacaoValorID(ESituacaoReuniaoItem.ATIVO)
                    .ComUsuarioCadastroID(1)
                    .ComDataCadastro()
                    .ComResumo("teste")
                    .ComOrdem(1)
                    .ComNivel(1)
                    .ComHistorico()
                    .Criar())
                .AdicionarParticipante(ReuniaoParticipanteBuilder
                    .CriarUmNovoParticipanteReuniao()
                    .SendoEfetivo()
                    .ComReuniaoParticipanteID(6)
                    .ComAcao(EAcaoParticipanteReuniao.Vota)
                    .ComCodigo(Guid.NewGuid())
                    .ComUsuarioID(_usuarioLogado.UsuarioID)
                    .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                    .Criar())
                .Criar();
        }
    }
}