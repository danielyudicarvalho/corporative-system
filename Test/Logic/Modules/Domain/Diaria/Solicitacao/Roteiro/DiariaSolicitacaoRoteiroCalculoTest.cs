namespace Test.Logic.Modules.Domain.Diaria.Solicitacao.Roteiro
{
    using Builders.Diaria;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public class DiariaSolicitacaoRoteiroCalculoTest
    {
        private readonly UsuarioLogado _usuarioLogado;

        public DiariaSolicitacaoRoteiroCalculoTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "99999999999", Email = "teste@teste.com.br", Nome = "Teste", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 10, PessoaID = 10 };
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Espécie_De_Pagamento_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var calculo = CalculoValido();
            calculo.EspeciePagamento = null;

            calculo.EstadoValido();

            Assert.False(calculo.EhValido, calculo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Quantidade_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var calculo = CalculoValido();
            calculo.Quantidade = 0;

            calculo.EstadoValido();

            Assert.False(calculo.EhValido, calculo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Valor_Total_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var calculo = CalculoValido();
            calculo.ValorTotal = 0;

            calculo.EstadoValido();

            Assert.False(calculo.EhValido, calculo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Valor_Total_Seja_Diferente_Do_Valor_Unitário_Multiplicado_Pela_Quantidade_Deve_Retornar_Quebra_De_Regra()
        {
            var calculo = CalculoValido();
            calculo.ValorTotal = decimal.Round(calculo.ValorUnitario * calculo.Quantidade + 1, 2);

            calculo.EstadoValido();

            Assert.False(calculo.EhValido, calculo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Valor_Unitário_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var calculo = CalculoValido();
            calculo.ValorUnitario = 0;

            calculo.EstadoValido();

            Assert.False(calculo.EhValido, calculo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Valor_Total_Seja_Menor_Que_O_Valor_Unitário_Deve_Retornar_Quebra_De_Regra()
        {
            var calculo = CalculoValido();
            calculo.EspeciePagamento.EspecieValorID = EEspeciePagamento.Indenização_por_quilometro_rodado;
            calculo.ValorTotal = calculo.ValorUnitario - 1;

            calculo.EstadoValido();

            Assert.False(calculo.EhValido, calculo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_Atenda_A_Todos_Os_Requisitos_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var calculo = CalculoValido();

            calculo.EstadoValido();

            Assert.True(calculo.EhValido, calculo.ObterMensagensPorExtenso());
        }

        private DiariaSolicitacaoRoteiroCalculo CalculoValido()
        {
            var especiePagamentoDiariaInteiraIda = DiariaEspeciePagamentoBuilder
                .CriarUmaNovaEspeciePagamento()
                .ComDiariaEspeciePagamentoID(1)
                .ComValor(100)
                .ComEspecie(EEspeciePagamento.Diária)
                .ComSituacao(ESituacaoDiariaEspeciePagamento.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            const int quantidade = 3;
            var roteiro = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .Criar();
            return DiariaSolicitacaoRoteiroCalculoBuilder
                 .CriarUmaNovaDiariaSolicitacaoRoteiroCalculo()
                 .ComQuantidade(quantidade)
                 .ComValorTotal(decimal.Round(especiePagamentoDiariaInteiraIda.Valor * quantidade, 2))
                 .ComValorUnitario(especiePagamentoDiariaInteiraIda.Valor)
                 .ComEspeciePagamento(especiePagamentoDiariaInteiraIda)
                 .ComRoteiro(roteiro)
                 .ComSituacao(ESituacaoDiariaSolicitacaoRoteiroCalculo.ATIVO)
                 .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                 .ComDataCadastro(Now)
                 .Criar();
        }
    }
}