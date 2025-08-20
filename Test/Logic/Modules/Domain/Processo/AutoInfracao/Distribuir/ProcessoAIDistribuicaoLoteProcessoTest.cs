namespace Test.Logic.Modules.Domain.Processo.AutoInfracao.Distribuir
{
    using System;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Processo.AutoInfracao.Distribuicao;
    using NUnit.Framework;
    using Test.Logic.Builders.Processo.AutoInfracao.Distribuir;

    [TestFixture]
    public class ProcessoAIDistribuicaoLoteProcessoTest
    {

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_ProcessoAutoInfracaoID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var processo = ObterProcessoValido();
            processo.ProcessoAutoInfracaoID = 0;
            Assert.False(processo.EstadoValido(), processo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Invocar_O_EstadoValido_E_A_SituaçãoValorID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var processo = ObterProcessoValido();
            processo.SituacaoValorID = 0;
            Assert.False(processo.EstadoValido(), processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_UsuarioCadastroID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var processo = ObterProcessoValido();
            processo.UsuarioCadastroID = 0;
            Assert.False(processo.EstadoValido(), processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_A_DataCadastro_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var processo = ObterProcessoValido();
            processo.DataCadastro = DateTime.MinValue;
            Assert.False(processo.EstadoValido(), processo.ObterMensagensPorExtenso());
        }
        private ProcessoAIDistribuicaoLoteProcesso ObterProcessoValido()
        {
            return ProcessoAIDistribuicaoLoteProcessoBuilder.CriarUmNovoProcesso()
                .ComSituacaoValorID(ESituacaoProcessoAIDistribuicaoLoteProcesso.ATIVO)
                .ComUsuarioCadastroID(1)
                .ComDataCadastro()
                .ComProcessoAutoInfracaoID(15)
                .Criar();
        }
    }
}
