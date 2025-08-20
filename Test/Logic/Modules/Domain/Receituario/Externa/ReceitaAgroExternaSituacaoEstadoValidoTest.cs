using System;
using System.Linq;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.Entities.Receituario.Externa;
using NUnit.Framework;
using Test.Logic.Builders.Receituario.Externa;

namespace Test.Logic.Modules.Domain.Receituario.Externa
{
    public partial class ReceitaAgroExternaSituacaoTest
    {
        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_DataCadastro_Não_Preenchida_Retornar_Quebra_De_Regra()
        {
            var situacao = SituacaoTeste();
            situacao.DataCadastro = DateTime.MinValue;

            Assert.False(situacao.EstadoValido(), situacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_SituaçãoValorID_Não_Preenchida_Retornar_Quebra_De_Regra()
        {
            var situacao = SituacaoTeste();
            situacao.SituacaoValorID = 0;

            Assert.False(situacao.EstadoValido(), situacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_UsuarioCadastroID_Não_Preenchido_Retornar_Quebra_De_Regra()
        {
            var situacao = SituacaoTeste();
            situacao.UsuarioCadastroID = 0;

            Assert.False(situacao.EstadoValido(), situacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_Mensagem_Invalida_Retornar_Quebra_De_Regra()
        {
            var situacao = SituacaoTeste();
            situacao.Mensagens.First().ReceitaAgroExternaRecomendacaoTecnicaID = 0;

            Assert.False(situacao.EstadoValido(), situacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_Todos_Caompos_Obrigatorios_Preenchidos_Retornar_Sucesso()
        {
            var situacao = SituacaoTeste();
            situacao.Mensagens.First().ReceitaAgroExternaRecomendacaoTecnicaID = 0;

            Assert.False(situacao.EstadoValido(), situacao.ObterMensagensPorExtenso());
        }


        private ReceitaAgroExternaSituacao SituacaoTeste()
        {
            var mensagem = ReceitaAgroExternaSituacaoMensagemBuilder
                .CriarUmaNovaReceitaAgroExternaSituacaoMensagemBuilder()
                .ComMensagemValidacaoID(EMensagemValidacao.Classe_Agronômica_IAGRO_não_informada)
                .Criar();


            return ReceitaAgroExternaSituacaoBuilder
                .CriarUmaNovaReceitaAgroExternaSituacaoBuilder()
                .ComDataCadastro(DateTime.Today)
                .ComSituacaoValorID(ESituacaoReceitaAgroExterna.ERRO_DE_VALIDAÇÃO)
                .AdicionarMensagem(mensagem)
                .Criar();
        }
    }
}
