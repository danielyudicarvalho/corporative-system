namespace Test.Logic.Modules.Domain.Cadastro.PF.ProfSistema
{
    using System;
    using System.Linq;
    using Builders.Eleicao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using NUnit.Framework;
    using Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema;

    [TestFixture]
    public class RealizarOpcaoLocalVotacaoTest
    {
        [Test]
        public void Ao_Realizar_Opcao_E_Não_Informar_O_Local_De_Votacao_ID_Retornar_Quebra_De_Regra()
        {
            var profissional = ObterProfissionalValido();
            profissional.RealizarOpcaoLocalVotacao(1,0,5);

            Assert.False(profissional.EhValido,profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Realizar_Opcao_Retornar_Sucesso()
        {
            var profissional = ObterProfissionalValido();
            profissional.RealizarOpcaoLocalVotacao(1, 1, 1);

            Assert.True(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Realizar_Opcao_Deve_Possuir_Apenas_Uma_Opcao_Ativa_Para_O_Mesmo_Calendario()
        {
            var profissional = ObterProfissionalValido();
            profissional.RealizarOpcaoLocalVotacao(1, 1, 1);

            Assert.True(profissional.EhValido, profissional.ObterMensagensPorExtenso());
            Assert.True(profissional.OpcoesLocalVotacao.Count(x => x.SituacaoValorID == ESituacaoOpcaoLocalVotacao.ATIVO) ==1);
        }

        [Test]
        public void Ao_Realizar_Opcao_De_Um_Calendario_Que_Ja_Realizou_A_Opcao_A_Opcao_Anterior_Deve_Ser_Cancelado()
        {
            var profissional = ObterProfissionalValido();
            profissional.RealizarOpcaoLocalVotacao(1, 1, 1);

            Assert.True(profissional.EhValido, profissional.ObterMensagensPorExtenso());
            Assert.True(profissional.OpcoesLocalVotacao.Count(x => x.SituacaoValorID == ESituacaoOpcaoLocalVotacao.CANCELADO) == 1);
        }


        private ProfissionalSistema ObterProfissionalValido()
        {
            var local = LocalVotacaoBuilder.CriarUmNovoLocalVotacao()
                .ComSituacaoValorID(ESituacaoLocalVotacao.ATIVO)
                .ComCalendarioEleitoralID(1)
                .ComLocalVotacaoID(1)
                .Criar();

            var opcao = OpcaoLocalVotacaoBuilder.CriarUmaNovaOpcao()
                .ComLocalVotacaoID(1)
                .ComOpcaoLocalVotacaoID(1)
                .ComSituacaoValorID(ESituacaoOpcaoLocalVotacao.ATIVO)
                .ComDataCadastro(DateTime.Now)
                .Criar();

            opcao.LocalVotacao = local;


            return ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPessoaID(6)
                .AdicionarOpcaoLocalVotacao(opcao)
                .Criar();
        }

    }
}
