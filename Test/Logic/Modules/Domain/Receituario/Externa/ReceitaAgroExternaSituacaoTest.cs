using Domain.Logic.ConstantTypes.Cadastro;
using NUnit.Framework;
namespace Test.Logic.Modules.Domain.Receituario.Externa
{
    [TestFixture]
    public partial class ReceitaAgroExternaSituacaoTest
    {
        [Test]
        public void Ao_Adicionar_AdicionarMensagemValidacao_E_A_Mesma_Não_Passar_No_Estado_Valido_Retornar_Quebra_De_Regra()
        {
            var situacao = SituacaoTeste();
            situacao.Mensagens.Clear();
            situacao.AdicionarMensagemValidacao(EMensagemValidacao.Classe_agronômica_comercial_não_encontrado_na_IAGRO__________,0);
            
            Assert.False(situacao.EhValido, situacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_AdicionarMensagemValidacao_E_A_Mesma_Não_Passar_No_Estado_Valido_Verificar_Se_A_Mesma_Não_Foi_Adicionada()
        {
            var situacao = SituacaoTeste();
            situacao.Mensagens.Clear();
            situacao.AdicionarMensagemValidacao(EMensagemValidacao.Classe_agronômica_comercial_não_encontrado_na_IAGRO__________, 0);

            Assert.True(situacao.Mensagens.Count == 0, situacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_AdicionarMensagemValidacao_E_A_Mesma_Passar_No_Estado_Valido_Retornar_Sucesso()
        {
            var situacao = SituacaoTeste();
            situacao.Mensagens.Clear();
            situacao.AdicionarMensagemValidacao(EMensagemValidacao.Classe_agronômica_comercial_não_encontrado_na_IAGRO__________, 5);

            Assert.True(situacao.EhValido, situacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Adicionar_AdicionarMensagemValidacao_E_A_Mesma_Passar_No_Estado_Valido_Verificar_Se_A_Mesma_Foi_Adicionada()
        {
            var situacao = SituacaoTeste();
            situacao.Mensagens.Clear();
            situacao.AdicionarMensagemValidacao(EMensagemValidacao.Classe_agronômica_comercial_não_encontrado_na_IAGRO__________, 5);

            Assert.True(situacao.Mensagens.Count == 1, situacao.ObterMensagensPorExtenso());
        }

    }
}
