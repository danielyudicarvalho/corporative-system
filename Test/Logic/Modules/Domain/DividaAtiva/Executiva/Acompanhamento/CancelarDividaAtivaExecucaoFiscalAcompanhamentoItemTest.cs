namespace Test.Logic.Modules.Domain.DividaAtiva.Executiva.Acompanhamento
{
    using System;
    using System.Linq;
    using global::Domain.Logic.ConstantTypes;
    using NUnit.Framework;
    public partial class DividaAtivaExecucaoFiscalAcompanhamentoTest
    {
        [Test]
        public void Ao_Cancelar_O_Acomanhamento_E_Não_Informar_Uma_A_Justificativa_Retornar_Quebra_De_Regra()
        {
            var acompanhamento = AcompanhamentoValido();
            acompanhamento.Cancelar(string.Empty, 1);
            
            Assert.False(acompanhamento.EhValido,acompanhamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_O_Acomanhamento_E_Não_Informar_O_Usuario_Retornar_Quebra_De_Regra()
        {
            var acompanhamento = AcompanhamentoValido();
            acompanhamento.Cancelar("Teste", 0);

            Assert.False(acompanhamento.EhValido, acompanhamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_O_Acomanhamento_E_O_Mesmo_Não_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var acompanhamento = AcompanhamentoValido();
            acompanhamento.SituacaoValorID = ESituacaoExecucaoFiscalAcompanhamento.CANCELADA;
            acompanhamento.Cancelar("Teste", 1);

            Assert.False(acompanhamento.EhValido, acompanhamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_O_Acomanhamento_Retornar_Sucesso()
        {
            var usuarioID = 28;
            var justificativa = "Teste";
            var acompanhamento = AcompanhamentoValido();
            acompanhamento.Cancelar(justificativa, usuarioID);
            Assert.True(acompanhamento.EhValido, acompanhamento.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoExecucaoFiscalAcompanhamento.CANCELADA,acompanhamento.SituacaoValorID);
            Assert.AreEqual(justificativa, acompanhamento.Justificativa);
            Assert.AreEqual(usuarioID, acompanhamento.UsuarioAtualizacaoID);
            Assert.AreEqual(DateTime.Today, acompanhamento.DataAtualizacao.Value.Date);
            Assert.True(acompanhamento.Itens.All(x=>x.SituacaoValorID ==ESituacaoExecucaoFiscalAcompanhamento.CANCELADA));
        }
    }
}
