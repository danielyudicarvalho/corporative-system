namespace Test.Logic.Modules.Domain.Diaria.Reembolso
{
    using Builders.Cadastro;
    using Builders.Diaria;
    using Builders.Diaria.Reembolso;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria.Reembolso;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaReembolsoTest
    {
        [Test]
        public void Dado_Indeferir_Reembolso_Em_Que_O_Reembolso_Informado_Não_Esteja_Aguardando_Autorização_Deve_Retornar_Quebra_De_Regra()
        {
            var reembolso = ReembolsoValidoParaIndeferir();
            reembolso.SituacaoValorID = ESituacaoDiariaReembolso.REJEITADO;

            reembolso.Indeferir(DiariaAutorizador(), ReembolsoIndeferido(), _usuarioLogado.UsuarioID);

            Assert.False(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Indeferir_Reembolso_Em_Que_A_Justificativa_Do_Indeferimento_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var reembolso = ReembolsoValidoParaIndeferir();
            var indeferimento = ReembolsoIndeferido();
            indeferimento.JustificativaIndeferimento = null;

            reembolso.Indeferir(DiariaAutorizador(), indeferimento, _usuarioLogado.UsuarioID);

            Assert.False(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Indeferir_Reembolso_Em_Que_O_Motivo_Do_Indeferimento_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var reembolso = ReembolsoValidoParaIndeferir();
            var indeferimento = ReembolsoIndeferido();
            indeferimento.MotivoIndeferimento = null;

            reembolso.Indeferir(DiariaAutorizador(), indeferimento, _usuarioLogado.UsuarioID);

            Assert.False(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Indeferir_Reembolso_Em_Que_O_Motivo_Do_Indeferimento_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var reembolso = ReembolsoValidoParaIndeferir();
            var indeferimento = ReembolsoIndeferido();
            indeferimento.MotivoIndeferimento.SituacaoValorID = ESituacaoDiariaMotivo.CANCELADO;

            reembolso.Indeferir(DiariaAutorizador(), indeferimento, _usuarioLogado.UsuarioID);

            Assert.False(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Indeferir_Reembolso_Em_Que_O_Tipo_Do_Motivo_Do_Indeferimento_Não_Seja_De_Indeferimento_De_Reembolso_Deve_Retornar_Quebra_De_Regra()
        {
            var reembolso = ReembolsoValidoParaIndeferir();
            var indeferimento = ReembolsoIndeferido();
            indeferimento.MotivoIndeferimento.TipoMotivoValorID = ETipoDiariaMotivo.Altera_situação___Solicitação_de_Cotação_de_Passagem;

            reembolso.Indeferir(DiariaAutorizador(), indeferimento, _usuarioLogado.UsuarioID);

            Assert.False(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Indeferir_Reembolso_Realizado_A_Situação_De_Autorização_Do_Reembolso_Deve_Estar_Preenchida_E_Deve_Ser_Indeferido()
        {
            var reembolso = ReembolsoValidoParaIndeferir();

            reembolso.Indeferir(DiariaAutorizador(), ReembolsoIndeferido(), _usuarioLogado.UsuarioID);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.SituacaoAutorizacaoValorID.HasValue);
            Assert.AreEqual(ESituacaoDiariaReembolsoAutorizacao.INDEFERIDO, reembolso.SituacaoAutorizacaoValorID);
        }

        [Test]
        public void Dado_Indeferir_Reembolso_Realizado_A_Justificativa_Do_Indeferimento_Do_Reembolso_Deve_Estar_Preenchida_E_Deve_Corresponder_A_Informada_Pelo_Usuário()
        {
            var reembolso = ReembolsoValidoParaIndeferir();
            var indeferimento = ReembolsoIndeferido();

            reembolso.Indeferir(DiariaAutorizador(), indeferimento, _usuarioLogado.UsuarioID);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(reembolso.JustificativaIndeferimento));
            Assert.AreEqual(indeferimento.JustificativaIndeferimento, reembolso.JustificativaIndeferimento);
        }

        [Test]
        public void Dado_Indeferir_Reembolso_Realizado_O_Motivo_Do_Indeferimento_Do_Reembolso_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var reembolso = ReembolsoValidoParaIndeferir();
            var indeferimento = ReembolsoIndeferido();

            reembolso.Indeferir(DiariaAutorizador(), indeferimento, _usuarioLogado.UsuarioID);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.DiariaMotivoIndeferimentoID.HasValue);
            Assert.AreEqual(indeferimento.DiariaMotivoIndeferimentoID, reembolso.DiariaMotivoIndeferimentoID);
        }

        [Test]
        public void Dado_Indeferir_Reembolso_Realizado_A_Data_De_Autorização_Do_Reembolso_Deve_Estar_Preenchida_E_Deve_Ser_Valida()
        {
            var reembolso = ReembolsoValidoParaIndeferir();

            reembolso.Indeferir(DiariaAutorizador(), ReembolsoIndeferido(), _usuarioLogado.UsuarioID);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.DataAutorizacao.HasValue);
            Assert.AreEqual(Today, reembolso.DataAutorizacao.Value.Date);
        }

        [Test]
        public void Dado_Indeferir_Reembolso_Realizado_O_Usuário_Autorizador_Do_Reembolso_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var reembolso = ReembolsoValidoParaIndeferir();

            reembolso.Indeferir(DiariaAutorizador(), ReembolsoIndeferido(), _usuarioLogado.UsuarioID);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.UsuarioAutorizadorID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reembolso.UsuarioAutorizadorID);
        }

        [Test]
        public void Dado_Indeferir_Reembolso_Realizado_O_Autorizador_Do_Reembolso_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Autorizador_Informado()
        {
            var reembolso = ReembolsoValidoParaIndeferir();
            var autorizador = DiariaAutorizador();

            reembolso.Indeferir(autorizador, ReembolsoIndeferido(), _usuarioLogado.UsuarioID);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.DiariaAutorizadorID.HasValue);
            Assert.AreEqual(autorizador.DiariaAutorizadorID, reembolso.DiariaAutorizadorID);
        }

        [Test]
        public void Dado_Indeferir_Reembolso_Realizado_O_Reembolso_Deve_Possuir_Histórico_Valido()
        {
            var reembolso = ReembolsoValidoParaIndeferir();

            reembolso.Indeferir(DiariaAutorizador(), ReembolsoIndeferido(), _usuarioLogado.UsuarioID);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.Historicos.Any(h => h.SituacaoValorID == ESituacaoDiariaReembolso.INDEFERIDO));
        }

        [Test]
        public void Dado_Indeferir_Reembolso_Realizado_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var reembolso = ReembolsoValidoParaIndeferir();

            reembolso.Indeferir(DiariaAutorizador(), ReembolsoIndeferido(), _usuarioLogado.UsuarioID);

            Assert.True(reembolso.EhValido, reembolso.ObterMensagensPorExtenso());
            Assert.True(reembolso.UsuarioAtualizacaoID.HasValue);
            Assert.True(reembolso.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, reembolso.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reembolso.UsuarioAtualizacaoID);
        }

        private DiariaReembolso ReembolsoIndeferido()
        {
            var motivo = DiariaMotivoBuilder
                .CriarUmaNovaDiariaMotivo()
                .ComDiariaMotivoID(10)
                .ComSituacao(ESituacaoDiariaMotivo.ATIVO)
                .ComTipoMotivo(ETipoDiariaMotivo.Indeferir_solicitação_de_reembolso)
                .Criar();
            return DiariaReembolsoBuilder
                .CriarUmaNovaDiariaReembolso()
                .ComJustificativaIndeferimento("Justificativa")
                .ComMotivoIndeferimento(motivo)
                .Criar();
        }
        private DiariaReembolso ReembolsoValidoParaIndeferir()
        {
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .Criar();
            return DiariaReembolsoBuilder
                .CriarUmaNovaDiariaReembolso()
                .ComProtocolo(protocolo)
                .ComSituacao(ESituacaoDiariaReembolso.AGUARDANDO_AUTORIZAÇÃO)
                .Criar();
        }
    }
}