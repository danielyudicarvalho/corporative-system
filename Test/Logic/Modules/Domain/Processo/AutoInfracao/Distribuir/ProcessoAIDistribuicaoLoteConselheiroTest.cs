using System.Collections.Generic;
using Domain.Logic.ConstantTypes.Administracao;
using Domain.Logic.Entities.Administracao;
using Test.Logic.Builders.Administracao;
using Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema;

namespace Test.Logic.Modules.Domain.Processo.AutoInfracao.Distribuir
{
    using System;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Processo.AutoInfracao.Distribuicao;
    using NUnit.Framework;
    using Test.Logic.Builders.Processo.AutoInfracao.Distribuir;

    [TestFixture]
    public partial class ProcessoAIDistribuicaoLoteConselheiroTest
    {
        [Test]
        public void Ao_Invocar_O_EstadoValido_E_ConselheiroPessoaID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ObterConselheiroValido();
            conselheiro.ConselheiroPessoaID = 0;
            Assert.False(conselheiro.EstadoValido(), conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_A_SituaçãoValorID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ObterConselheiroValido();
            conselheiro.SituacaoValorID = 0;
            Assert.False(conselheiro.EstadoValido(), conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_UsuarioCadastroID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ObterConselheiroValido();
            conselheiro.UsuarioCadastroID = 0;
            Assert.False(conselheiro.EstadoValido(), conselheiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_A_DataCadastro_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var conselheiro = ObterConselheiroValido();
            conselheiro.DataCadastro = DateTime.MinValue;
            Assert.False(conselheiro.EstadoValido(), conselheiro.ObterMensagensPorExtenso());
        }

        private ProcessoAIDistribuicaoLoteProfissional ObterConselheiroValido()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(1000)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComNome("José")
                .Criar();

            var pessoaArea =
                PessoaAreaBuilder
                    .CriarUmaNovaPessoaArea()
                    .ComAreaID((int) EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA)
                    .ComCargoID((int) ECargo.CONSELHEIRO)
                    .ComPessoa(profissional)
                    .Criar();

            profissional.PessoasAreas = new List<PessoaArea> {pessoaArea};
            return ProcessoAIDistribuicaoLoteProfissionalBuilder
                .CriarUmNovoProcessoAiDistribuicaoLoteConselheiroBuilder()
                .ComSituacaoValorID(ESituacaoProcessoAIDistribuicaoLoteConselheiro.ATIVO)
                .ComConselheiro(profissional)
                .ComUsuarioCadastroID(1)
                .ComDataCadastro()
                .Criar();
        }
    }
}
