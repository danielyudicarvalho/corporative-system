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
        public void Ao_Cancelar_Votacao_E_Nao_Encontrar_A_Reuniao_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));

            var reuniao = _service.CancelarVotacao(codigo, 0, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Votacao_E_A_Reuniao_Nao_Estiver_Em_Andamento_Retornar_Quebra_De_Regra()
        {

            var reuiniaoBD = ReuniaoValidaParaCancelarVotacao();
            reuiniaoBD.SituacaoValorID = ESituacaoReuniao.INICIADA;

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.CancelarVotacao(codigo, 1, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Cancelar_Votacao_E_Nao_Encontrar_A_Votacao_Retornar_Quebra_De_Regra()
        {

            var reuiniaoBD = ReuniaoValidaParaCancelarVotacao();

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.CancelarVotacao(codigo, 0, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Cancelar_Votacao_E_A_Votacao_Ja_Estiver_Cancelada_Retornar_Quebra_De_Regra()
        {

            var reuiniaoBD = ReuniaoValidaParaCancelarVotacao();
            reuiniaoBD.Votacoes.Last().SituacaoValorID = ESituacaoReuniaoVotacao.CANCELADA;

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.CancelarVotacao(codigo, 1, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Votacao_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {

            var reuiniaoBD = ReuniaoValidaParaCancelarVotacao();

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.CancelarVotacao(codigo, 1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Cancelar_Votacao_A_Mesma_Deve_Ficar_Com_A_Situacao_Cancelada()
        {

            var reuiniaoBD = ReuniaoValidaParaCancelarVotacao();

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.CancelarVotacao(codigo, 1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoVotacao.CANCELADA,reuniao.Votacoes.Last(x=>x.ReuniaoVotacaoID == 1).SituacaoValorID);
        }

        [Test]
        public void Ao_Cancelar_Votacao_Os_Itens_Devem_Ficar_Com_A_Situacao_Ativo()
        {

            var reuiniaoBD = ReuniaoValidaParaCancelarVotacao();

            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuiniaoBD);

            var reuniao = _service.CancelarVotacao(codigo, 1, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Votacoes.Last(x => x.ReuniaoVotacaoID == 1).ItensVotacao.All(v=>v.Item.SituacaoValorID == ESituacaoReuniaoItem.ATIVO));
        }




        private Reuniao ReuniaoValidaParaCancelarVotacao()
        {
            var item = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComReuniaoItemID(1)
                .ComSituacaoValorID(ESituacaoReuniaoItem.EM_VOTAÇÃO)
                .ComUsuarioCadastroID(1)
                .ComDataCadastro()
                .ComResumo("teste")
                .ComOrdem(1)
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
                    .ComSituacao(ESituacaoReuniaoVotacao.EM_VOTAÇÃO)
                    .AdicionarItem(ReuniaoVotacaoItemBuilder.CriarUmNovoItemVotacao()
                        .ComItem(item)
                        .ComSituacao(ESituacaoReuniaoVotacaoItem.ATIVO)
                        .Criar())
                    .Criar())

                .AdicionarItem(item)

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
