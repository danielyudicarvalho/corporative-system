namespace Test.Logic.Modules.Domain.Diaria.Solicitacao.Roteiro
{
    using global::Domain.Logic.ConstantTypes.Diaria;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class DiariaSolicitacaoRoteiroTest
    {
        [Test]
        public void Dado_Gerar_Cálculo_De_Meia_Diária_Em_Que_A_Espécie_De_Pagamento_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.DataHoraFim = roteiro.DataHoraInicio.AddHours(3);

            roteiro.GerarCalculoMeiaDiaria(null, _usuarioLogado.UsuarioID);

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cálculo_De_Meia_Diária_Realizado_O_Roteiro_Deve_Possuir_Cálculos_Ativos()
        {
            var roteiro = RoteiroDiaria();
            roteiro.DataHoraFim = roteiro.DataHoraInicio.AddHours(3);

            roteiro.GerarCalculoMeiaDiaria(EspeciePagamentoDiaria(100), _usuarioLogado.UsuarioID);

            Assert.True(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
            Assert.True(roteiro.CalculosAtivos.Any());
        }

        [Test]
        public void Dado_Gerar_Cálculo_De_Meia_Diária_Realizado_A_Quantidade_De_Cálculos_Do_Roteiro_Deve_Ser_1()
        {
            var roteiro = RoteiroDiaria();
            roteiro.DataHoraFim = roteiro.DataHoraInicio.AddHours(3);
            roteiro.GerarCalculoMeiaDiaria(EspeciePagamentoDiaria(100), _usuarioLogado.UsuarioID);

            Assert.True(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
            Assert.True(roteiro.CalculosAtivos.Any());
            Assert.AreEqual(new decimal(0.5), roteiro.CalculosAtivos.First(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Diária && c.MeiaDiaria).Quantidade);
        }

        [Test]
        public void Dado_Gerar_Cálculo_De_Meia_Diária_Realizado_Os_Cálculos_Do_Roteiro_Devem_Estar_Válidos()
        {
            var roteiro = RoteiroDiaria();
            roteiro.DataHoraFim = roteiro.DataHoraInicio.AddHours(3);
            var especiePagamento = EspeciePagamentoDiaria(new decimal(105.50));
            var valor = decimal.Round(especiePagamento.Valor / 2, 2);

            roteiro.GerarCalculoMeiaDiaria(especiePagamento, _usuarioLogado.UsuarioID);

            Assert.True(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
            Assert.True(roteiro.CalculosAtivos.Any());
            Assert.True(roteiro.CalculosAtivos.Any(r => r.EspeciePagamento.EspecieValorID == EEspeciePagamento.Diária && r.MeiaDiaria && r.Quantidade == new decimal(0.5) && r.ValorTotal == valor));
        }
    }
}