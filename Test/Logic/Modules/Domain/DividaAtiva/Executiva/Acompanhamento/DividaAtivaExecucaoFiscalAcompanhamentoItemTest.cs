namespace Test.Logic.Modules.Domain.DividaAtiva.Executiva.Acompanhamento
{
    using System;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva.Executiva.Acompanhamento;
    using NUnit.Framework;
    using Test.Logic.Builders.DividaAtiva.Executiva.Acompanhamento;

    [TestFixture]
    public class DividaAtivaExecucaoFiscalAcompanhamentoItemTest
    {
        [Test]
        public void Ao_Invocar_O_EstadoValido_E_O_Tipo_For_Data_E_A_Mesma_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var acompanhamento = AcompanhamentoItemValido();
            acompanhamento.Data = DateTime.MinValue;

            Assert.False(acompanhamento.EstadoValido(),acompanhamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_O_Tipo_For_Texto_E_A_Mesma_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var acompanhamento = AcompanhamentoItemValido();
            acompanhamento.Data = null;
            acompanhamento.Tipo.TipoMetadadoValorID = ETipoMetadado.Texto;

            Assert.False(acompanhamento.EstadoValido(), acompanhamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_O_Tipo_For_Valor_E_A_Mesma_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var acompanhamento = AcompanhamentoItemValido();
            acompanhamento.Data = null;
            acompanhamento.Tipo.TipoMetadadoValorID = ETipoMetadado.Decimal;

            Assert.False(acompanhamento.EstadoValido(), acompanhamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_Com_SituaçãoValorID_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var acompanhamento = AcompanhamentoItemValido();
            acompanhamento.SituacaoValorID = 0;

            Assert.False(acompanhamento.EstadoValido(), acompanhamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_Com_UsuarioCadastroID_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var acompanhamento = AcompanhamentoItemValido();
            acompanhamento.UsuarioCadastroID = 0;

            Assert.False(acompanhamento.EstadoValido(), acompanhamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_Com_DataCadastro_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var acompanhamento = AcompanhamentoItemValido();
            acompanhamento.DataCadastro = DateTime.MinValue;

            Assert.False(acompanhamento.EstadoValido(), acompanhamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_Não_Informar_Tipo_Retornar_Quebra_De_Regra()
        {
            var acompanhamento = AcompanhamentoItemValido();
            acompanhamento.Tipo = null;

            Assert.False(acompanhamento.EstadoValido(), acompanhamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_Atender_Todas_As_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var acompanhamento = AcompanhamentoItemValido();

            Assert.True(acompanhamento.EstadoValido(), acompanhamento.ObterMensagensPorExtenso());
        }


        private DividaAtivaExecucaoFiscalAcompanhamentoItem AcompanhamentoItemValido()
        {
            var data = ExecucaoFiscalAcompanhamentoTipoBuilder
                .CriarUmNovoExecucaoFiscalAcompanhamentoTipoBuilder()
                .ComExecucaoFiscalAcompanhamentoTipoID(1)
                .ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento.ATIVO)
                .ComTipoMetadadoValorID(ETipoMetadado.Data)
                .ComTipoAcompanhamentoValorID(ETipoAcompanhamentoAcaoExecucaoFiscal.Custas)
                .Obrigatorio()
                .Criar();

            return DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder
                .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoItemBuilder()
                .ComExecucaoFiscalAcompanhamentoTipoID(1)
                .ComData(DateTime.Today)
                .ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento.ATIVO)
                .ComUsuarioCadastroID(1)
                .ComDataCadastro(DateTime.Now)
                .ComTipo(data)
                .Criar();
        }
    }
}
