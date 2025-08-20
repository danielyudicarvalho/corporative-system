namespace Test.Logic.Modules.Domain.Diaria.Solicitacao.Roteiro
{
    using Builders.Cadastro;
    using Builders.Diaria;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria.EspeciePagamento;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoRoteiroTest
    {
        [Test]
        public void Dado_Gerar_Cálculo_De_Auxílio_Traslado_Em_Que_A_Espécie_De_Pagamento_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroAuxilioTraslado();

            roteiro.GerarCalculoAuxilioTraslado(null, _usuarioLogado.UsuarioID);

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cálculo_De_Auxílio_Traslado_Realizado_O_Roteiro_Deve_Possuir_Cálculos_Ativos()
        {
            var roteiro = RoteiroAuxilioTraslado();

            roteiro.GerarCalculoAuxilioTraslado(EspeciePagamentoAuxilioTraslado(50), _usuarioLogado.UsuarioID);

            Assert.True(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
            Assert.True(roteiro.CalculosAtivos.Any());
        }

        [Test]
        public void Dado_Gerar_Cálculo_De_Auxílio_Traslado_Realizado_A_Quantidade_De_Cálculos_Do_Roteiro_Deve_Ser_Um()
        {
            var roteiro = RoteiroAuxilioTraslado();

            roteiro.GerarCalculoAuxilioTraslado(EspeciePagamentoAuxilioTraslado(50), _usuarioLogado.UsuarioID);

            Assert.True(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
            Assert.True(roteiro.CalculosAtivos.Any());
            Assert.AreEqual(1, roteiro.CalculosAtivos.Count());
        }

        [Test]
        public void Dado_Gerar_Cálculo_De_Auxílio_Traslado_Realizado_Os_Cálculos_Do_Roteiro_Devem_Estar_Válidos()
        {
            var roteiro = RoteiroAuxilioTraslado();
            var valor = new decimal(50.79);

            roteiro.GerarCalculoAuxilioTraslado(EspeciePagamentoAuxilioTraslado(valor), _usuarioLogado.UsuarioID);

            Assert.True(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
            Assert.True(roteiro.CalculosAtivos.Any());
            Assert.True(roteiro.CalculosAtivos.All(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Auxílio_Traslado && c.ValorTotal == valor && c.Quantidade == 1));
        }

        private DiariaSolicitacaoRoteiro RoteiroAuxilioTraslado()
        {
            var municipioOrigem = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(1)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipioDestino = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(2)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            return DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
                .ComDataHoraInicio(Now.AddHours(1))
                .ComMunicipioOrigem(municipioOrigem)
                .ComDataHoraFim(Now.AddDays(5))
                .ComMunicipioDestino(municipioDestino)
                .ComMeioTransporte(EMeioTransporte.Aéreo)
                .ComAuxilioTraslado()
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
        }
        private DiariaEspeciePagamento EspeciePagamentoAuxilioTraslado(decimal valor)
        {
            return DiariaEspeciePagamentoBuilder
                .CriarUmaNovaEspeciePagamento()
                .ComDiariaEspeciePagamentoID(1)
                .ComEspecie(EEspeciePagamento.Auxílio_Traslado)
                .ComValor(valor)
                .ComSituacao(ESituacaoDiariaEspeciePagamento.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
        }
    }
}