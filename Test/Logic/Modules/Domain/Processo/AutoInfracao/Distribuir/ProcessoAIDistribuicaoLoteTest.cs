using Test.Logic.Builders.Processo.AutoInfracao;

namespace Test.Logic.Modules.Domain.Processo.AutoInfracao.Distribuir
{
    
    using System;
    using NUnit.Framework;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.Entities.Processo.AutoInfracao.Distribuicao;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Test.Logic.Builders.Processo.AutoInfracao.Distribuir;

    [TestFixture]
    public partial class ProcessoAIDistribuicaoLoteTest
    {
        [Test]
        public void Ao_Invocar_O_EstadoValido_E_O_Nivel_Instancia_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var distribuicao = ObterDistribuicaoLoteValida();
            distribuicao.NivelInstanciaValorID = 0;
            Assert.False(distribuicao.EstadoValido(),distribuicao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_O_ProcessoAIInstanciaJulgadoraID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var distribuicao = ObterDistribuicaoLoteValida();
            distribuicao.ProcessoAIInstanciaJulgadoraID = 0;
            Assert.False(distribuicao.EstadoValido(), distribuicao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_A_SituaçãoProcessoAIValorID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var distribuicao = ObterDistribuicaoLoteValida();
            distribuicao.SituacaoProcessoAIValorID = 0;
            Assert.False(distribuicao.EstadoValido(), distribuicao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_A_Situação_For_Diferente_De_AGUARDANDO_RELATO_E_ConselheiroPessoaID_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var distribuicao = ObterDistribuicaoLoteValida();
            distribuicao.SituacaoProcessoAIValorID = ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO;
            distribuicao.ProfissionalPessoaID = 5;
            Assert.False(distribuicao.EstadoValido(), distribuicao.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Invocar_O_EstadoValido_E_A_Situação_For_AGUARDANDO_RELATO_E_ConselheiroPessoaID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var distribuicao = ObterDistribuicaoLoteValida();
            distribuicao.SituacaoProcessoAIValorID = ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO;
            distribuicao.ProfissionalPessoaID = null;
            Assert.False(distribuicao.EstadoValido(), distribuicao.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Invocar_O_EstadoValido_E_A_SituaçãoValorID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var distribuicao = ObterDistribuicaoLoteValida();
            distribuicao.SituacaoValorID = 0;
            Assert.False(distribuicao.EstadoValido(), distribuicao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_UsuarioCadastroID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var distribuicao = ObterDistribuicaoLoteValida();
            distribuicao.UsuarioCadastroID = 0;
            Assert.False(distribuicao.EstadoValido(), distribuicao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_A_DataCadastro_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var distribuicao = ObterDistribuicaoLoteValida();
            distribuicao.DataCadastro = DateTime.MinValue;
            Assert.False(distribuicao.EstadoValido(), distribuicao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_Não_Possuir_Conselheiro_Para_Distribuicao_Retornar_Quebra_De_Regra()
        {
            var distribuicao = ObterDistribuicaoLoteValida();
            distribuicao.Profissionais.Clear();
            Assert.False(distribuicao.EstadoValido(), distribuicao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_Não_Possuir_Processos_Para_Distribuicao_Retornar_Quebra_De_Regra()
        {
            var distribuicao = ObterDistribuicaoLoteValida();
            distribuicao.Processos.Clear();
            Assert.False(distribuicao.EstadoValido(), distribuicao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_A_Situação_Do_Processo_AI_Não_Permitir_Distribuicao_Retornar_Quebra_De_Regra()
        {
            var distribuicao = ObterDistribuicaoLoteValida();
            distribuicao.SituacaoProcessoAIValorID = ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO;
            Assert.False(distribuicao.EstadoValido(), distribuicao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_EstadoValido_E_O_Tipo_Da_Distribuicao_Nao_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var distribuicao = ObterDistribuicaoLoteValida();
            distribuicao.TipoDistribuicaoValorID = 0;
            Assert.False(distribuicao.EstadoValido(), distribuicao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Invocar_O_EstadoValido_Que_Satisfaca_Todas_As_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var distribuicao = ObterDistribuicaoLoteValida();
            
            Assert.True(distribuicao.EstadoValido(), distribuicao.ObterMensagensPorExtenso());
        }

        private ProcessoAIDistribuicaoLote ObterDistribuicaoLoteValida()
        {
            var conselheiro = ProcessoAIDistribuicaoLoteProfissionalBuilder
                .CriarUmNovoProcessoAiDistribuicaoLoteConselheiroBuilder()
                .ComSituacaoValorID(ESituacaoProcessoAIDistribuicaoLoteConselheiro.ATIVO)
                .ComConselheiroPessoaID(15)
                .ComUsuarioCadastroID(1)
                .ComDataCadastro()
                .Criar();

            var processo = ProcessoAIDistribuicaoLoteProcessoBuilder.CriarUmNovoProcesso()
                .ComSituacaoValorID(ESituacaoProcessoAIDistribuicaoLoteProcesso.ATIVO)
                .ComUsuarioCadastroID(1)
                .ComDataCadastro()
                .ComProcessoAutoInfracaoID(15)
                .Criar();


            return ProcessoAIDistribuicaoLoteBuilder.CriarUmaNovaDistribuicaoLote()
                .ComTipoDistribuicao(ETipoDistribuicao.Relato)
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComSituacaoProcessoAI(ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO)
                .ComInstanciaJulgadora(ProcessoAIInstanciaJulgadoraBuilder
                    .CriarUmNovoProcessoAIInstanciaJulgadora()
                    .ComProcessoAIInstanciaJulgadoraID(1)
                    .ComSituacao(ESituacao.ATIVO)
                    .Criar())
                .ComSituacao(ESituacaoProcessoAIDistribuicaoLote.AGUARDANDO_PROCESSAMENTO)
                .AdicionarConcelheiro(conselheiro)
                .AdicionarProcesso(processo)
                .ComUsuarioCadastroID(1)
                .ComDataCadastro()
                .Criar();
        }
    }
}
