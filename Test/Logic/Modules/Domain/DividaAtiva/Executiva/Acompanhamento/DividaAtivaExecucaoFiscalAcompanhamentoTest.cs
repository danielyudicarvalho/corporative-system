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
    public partial class DividaAtivaExecucaoFiscalAcompanhamentoTest
    {
        [Test]
        public void Ao_Invocar_O_EstadoValido_Com_TipoAcompanhamentoValorID_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var acompanhamento = AcompanhamentoValido();
            acompanhamento.TipoAcompanhamentoValorID = 0;

            Assert.False(acompanhamento.EstadoValido(),acompanhamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_Com_SituaçãoValorID_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var acompanhamento = AcompanhamentoValido();
            acompanhamento.SituacaoValorID = 0;

            Assert.False(acompanhamento.EstadoValido(), acompanhamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_Com_UsuarioCadastroID_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var acompanhamento = AcompanhamentoValido();
            acompanhamento.UsuarioCadastroID = 0;

            Assert.False(acompanhamento.EstadoValido(), acompanhamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_Com_DataCadastro_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var acompanhamento = AcompanhamentoValido();
            acompanhamento.DataCadastro = DateTime.MinValue;

            Assert.False(acompanhamento.EstadoValido(), acompanhamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_Não_Informa_Valore_Retornar_Quebra_De_Regra()
        {
            var acompanhamento = AcompanhamentoValido();
            acompanhamento.Itens.Clear();

            Assert.False(acompanhamento.EstadoValido(), acompanhamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_Atender_Todas_As_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var acompanhamento = AcompanhamentoValido();

            Assert.True(acompanhamento.EstadoValido(), acompanhamento.ObterMensagensPorExtenso());
        }


        private DividaAtivaExecucaoFiscalAcompanhamento AcompanhamentoValido()
        {
            var data = ExecucaoFiscalAcompanhamentoTipoBuilder
                .CriarUmNovoExecucaoFiscalAcompanhamentoTipoBuilder()
                .ComExecucaoFiscalAcompanhamentoTipoID(1)
                .ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento.ATIVO)
                .ComTipoMetadadoValorID(ETipoMetadado.Data)
                .ComTipoAcompanhamentoValorID(ETipoAcompanhamentoAcaoExecucaoFiscal.Custas)
                .Obrigatorio()
                .Criar();

            var item = DividaAtivaExecucaoFiscalAcompanhamentoItemBuilder
                .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoItemBuilder()
                .ComExecucaoFiscalAcompanhamentoTipoID(1)
                .ComData(DateTime.Today)
                .ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento.ATIVO)
                .ComUsuarioCadastroID(1)
                .ComDataCadastro(DateTime.Now)
                .ComTipo(data)
                .Criar();
            return DividaAtivaExecucaoFiscalAcompanhamentoBuilder
                .CriarUmaNovaDividaAtivaExecucaoFiscalAcompanhamentoBuilder()
                .ComTipoAcompanhamentoValorID(ETipoAcompanhamentoAcaoExecucaoFiscal.Custas)
                .ComSituacaoValorID(ESituacaoExecucaoFiscalAcompanhamento.ATIVO)
                .ComUsuarioCadastroID(1)
                .ComDataCadastro(DateTime.Now)
                .AdicionarItem(item)
                .Criar();
        }
    }
}
