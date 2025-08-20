namespace Test.Logic.Modules.Service.Reuniao.Votacao
{
    using Builders.Reuniao.Votacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Reuniao;
    using global::Domain.Logic.Entities.Reuniao.Votacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;
    public partial class ReuniaoServiceTest
    {
        [Test]
        public void Ao_Cancelar_Um_Item_Da_Votacao_E_Nao_Encontrar_A_Reuniao_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));

            var reuniao = _service.CancelarItemVotacao(codigo, 0, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Um_Item_Da_Votacao_E_A_Reuniao_Nao_Estiver_Em_Andamento_Retornar_Quebra_De_Regra()
        {

            var reuiniaoBD = ReuniaoValidaParaCancelarItemVotacao();
            reuiniaoBD.SituacaoValorID = ESituacaoReuniao.INICIADA;

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.CancelarItemVotacao(codigo, 1, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Cancelar_Um_Item_Da_Votacao_E_A_Votacao_Nao_Estiver_Com_A_Situacao_Aguardando_Votacao_Retornar_Quebra_De_Regra()
        {

            var reuiniaoBD = ReuniaoValidaParaCancelarItemVotacao();
            reuiniaoBD.Votacoes.Last().SituacaoValorID = ESituacaoReuniaoVotacao.EM_VOTAÇÃO;

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.CancelarItemVotacao(codigo, 1, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Cancelar_Um_Item_Da_Votacao_E_Nao_Encontrar_O_Item_A_Ser_Cancelado_Retornar_Quebra_De_Regra()
        {

            var reuiniaoBD = ReuniaoValidaParaCancelarItemVotacao();

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.CancelarItemVotacao(codigo, 0, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Um_Item_Da_Votacao_E_O_Item_Ja_Estiver_Cancelado_Retornar_Quebra_De_Regra()
        {

            var reuiniaoBD = ReuniaoValidaParaCancelarItemVotacao();
            reuiniaoBD.Votacoes.Last().ItensVotacao.First(x => x.ReuniaoVotacaoItemID == 1).SituacaoValorID =
                ESituacaoReuniaoVotacaoItem.CANCELADO;

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.CancelarItemVotacao(codigo, 1, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Um_Item_Da_Votacao_E_O_Item_A_Ser_Votado_Nao_Estiver_Com_A_Situação_Aguardando_Votacao_Retornar_Quebra_De_Regra()
        {

            var reuiniaoBD = ReuniaoValidaParaCancelarItemVotacao();
            reuiniaoBD.Votacoes.Last().ItensVotacao.First(x => x.ReuniaoVotacaoItemID == 1).Item.SituacaoValorID =
                ESituacaoReuniaoItem.ENCERRADO;

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.CancelarItemVotacao(codigo, 1, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Um_Item_Da_Votacao_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {

            var reuiniaoBD = ReuniaoValidaParaCancelarItemVotacao();

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.CancelarItemVotacao(codigo, 1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Cancelar_Um_Item_Da_Votacao_O_Mesmo_Deve_Ficar_Com_A_Situacao_Cancelado()
        {

            var reuiniaoBD = ReuniaoValidaParaCancelarItemVotacao();

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.CancelarItemVotacao(codigo, 1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoVotacaoItem.CANCELADO, reuniao.Votacoes.Last().ItensVotacao.First(x=>x.ReuniaoVotacaoItemID == 1).SituacaoValorID);
        }

        [Test]
        public void Ao_Cancelar_Um_Item_Da_Votacao_O_Item_A_Ser_Votado_Devem_Ficar_Com_A_Situacao_Ativo()
        {

            var reuiniaoBD = ReuniaoValidaParaCancelarItemVotacao();

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.CancelarItemVotacao(codigo, 1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoItem.ATIVO, reuniao.Votacoes.Last().ItensVotacao.First(x => x.ReuniaoVotacaoItemID == 1).Item.SituacaoValorID);
        }

        private Reuniao ReuniaoValidaParaCancelarItemVotacao()
        {
            var item = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComReuniaoItemID(1)
                .ComSituacaoValorID(ESituacaoReuniaoItem.AGUARDANDO_VOTAÇÃO)
                .ComUsuarioCadastroID(1)
                .ComDataCadastro()
                .ComResumo("teste")
                .ComOrdem(1)
                .ComNivel(1)
                .ComHistorico()
                .Criar();

            var item2 = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComReuniaoItemID(2)
                .ComSituacaoValorID(ESituacaoReuniaoItem.AGUARDANDO_VOTAÇÃO)
                .ComUsuarioCadastroID(1)
                .ComDataCadastro()
                .ComResumo("teste")
                .ComOrdem(2)
                .ComNivel(1)
                .ComHistorico()
                .Criar();

            return ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.EM_ANDAMENTO)
                .ComCodigo(codigo)

                .AdicionarVotacao(ReuniaoVotacaoBuilder
                    .CriarUmaNovaVotacao()
                    .ComReuniaoVotacaoID(1)
                    .ComDataInicio(Today)
                    .ComSituacao(ESituacaoReuniaoVotacao.AGUARDANDO_VOTAÇÃO)
                    .AdicionarItem(ReuniaoVotacaoItemBuilder.CriarUmNovoItemVotacao()
                        .ComItem(item)
                        .ComReuniaoVotacaoItemID(1)
                        .ComSituacao(ESituacaoReuniaoVotacaoItem.ATIVO)
                        .Criar())
                    .AdicionarItem(ReuniaoVotacaoItemBuilder.CriarUmNovoItemVotacao()
                        .ComItem(item2)
                        .ComReuniaoVotacaoItemID(2)
                        .ComSituacao(ESituacaoReuniaoVotacaoItem.ATIVO)
                        .Criar())
                    .Criar())

                .AdicionarItem(item)
                .AdicionarItem(item2)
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
