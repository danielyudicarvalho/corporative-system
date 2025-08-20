using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.Entities.Receituario.Externa;
using NUnit.Framework;
using Test.Logic.Builders.Receituario.Externa;

namespace Test.Logic.Modules.Domain.Receituario.Externa
{
    [TestFixture]
    public class ReceitaAgroExternaSituacaoMensagemEstadoValidoTest
    {
        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_MensagemValidacaoID_Não_Preenchido_Retornar_Quebra_De_Regra()
        {
            var mensagem = SituacaoMensagemTeste();
            mensagem.MensagemValidacaoID = 0;

            Assert.False(mensagem.EstadoValido(), mensagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_ReceitaAgroExternaRecomendacaoTecnicaID_Não_Preenchido_Retornar_Sucesso()
        {
            var mensagem = SituacaoMensagemTeste();
            mensagem.ReceitaAgroExternaRecomendacaoTecnicaID = null;

            Assert.True(mensagem.EstadoValido(), mensagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_ReceitaAgroExternaRecomendacaoTecnicaID_Com_Valor_Menor_Ou_Igual_A_Zero_Preenchido_Retornar_Quebra_De_Regra()
        {
            var mensagem = SituacaoMensagemTeste();
            mensagem.ReceitaAgroExternaRecomendacaoTecnicaID = 0;

            Assert.False(mensagem.EstadoValido(), mensagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Somente_Com_MensagemValidacaoID_Preenchido_Retornar_Sucesso()
        {
            var mensagem = SituacaoMensagemTeste();
            mensagem.ReceitaAgroExternaRecomendacaoTecnicaID = null;
            mensagem.ReceitaAgroExternaSituacaoMensagemID = 0;
            mensagem.ReceitaAgroExternaSituacaoID = 0;

            Assert.True(mensagem.EstadoValido(), mensagem.ObterMensagensPorExtenso());
        }


        private ReceitaAgroExternaSituacaoMensagem SituacaoMensagemTeste()
        {
            return ReceitaAgroExternaSituacaoMensagemBuilder.CriarUmaNovaReceitaAgroExternaSituacaoMensagemBuilder()
                .ComReceitaAgroExternaRecomendacaoTecnicaID(25)
                .ComMensagemValidacaoID(EMensagemValidacao.Classe_Agronômica_IAGRO_não_informada)
                .ComReceitaAgroExternaSituacaoID(4)
                .ComReceitaAgroExternaSituacaoMensagemID(5)
                .Criar();
        }
    }
}
