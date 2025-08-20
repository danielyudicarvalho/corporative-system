namespace Test.Logic.Modules.Domain.DividaAtiva.TermoConfissao.Parcela
{
    using Builders.DividaAtiva;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaTermoConfissaoParcelaTest
    {
        private readonly UsuarioLogado _usuarioLogado;

        public DividaAtivaTermoConfissaoParcelaTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "99999999999", Email = "teste@teste.com.br", Nome = "Teste", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 10, PessoaID = 10 };
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Número_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaValida();
            parcela.Numero = 0;

            parcela.EstadoValido();

            Assert.False(parcela.EhValido, parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Data_De_Vencimento_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaValida();
            parcela.DataVencimento = MinValue;

            parcela.EstadoValido();

            Assert.False(parcela.EhValido, parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Valor_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaValida();
            parcela.Valor = 0;

            parcela.EstadoValido();

            Assert.False(parcela.EhValido, parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Valor_Seja_Menor_Que_O_Valor_Mínimo_Deve_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaValida();
            parcela.TermoConfissao = DividaAtivaTermoConfissaoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissao()
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_SOLICITAR_ASSINATURA)
                .Criar(); ;
            parcela.Valor = DividaAtivaTermoConfissaoParcela.ValorMinimoDaParcela - 1;

            parcela.EstadoValido();

            Assert.False(parcela.EhValido, parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Situação_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaValida();
            parcela.SituacaoValorID = 0;

            parcela.EstadoValido();

            Assert.False(parcela.EhValido, parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Usuário_De_Cadastro_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaValida();
            parcela.UsuarioCadastroID = 0;

            parcela.EstadoValido();

            Assert.False(parcela.EhValido, parcela.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Data_De_Cadastro_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var parcela = ParcelaValida();
            parcela.DataCadastro = MinValue;

            parcela.EstadoValido();

            Assert.False(parcela.EhValido, parcela.ObterMensagensPorExtenso());
        }

        private DividaAtivaTermoConfissaoParcela ParcelaValida()
        {
            return DividaAtivaTermoConfissaoParcelaBuilder
                .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                .ComNumero(1)
                .ComValor(DividaAtivaTermoConfissaoParcela.ValorMinimoDaParcela)
                .ComDataVencimento(Today.AddDays(3))
                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
        }
    }
}