using Domain.Logic.Entities.Receituario;
using NUnit.Framework;
using Test.Logic.Builders.Receituario.ReceitaAgronomica;

namespace Test.Logic.Modules.Domain.Receituario
{
    [TestFixture]
    public class ReceitaAgronomicaRecomendacaoTecnicaEstadoValidoTest
    {
        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_ProdutoIDIAGRO_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var recomendacao = ObterRecomendacaoTeste();
            recomendacao.ProdutoIDIAGRO = null;

            Assert.False(recomendacao.EstadoValido(),recomendacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_ProdutoIDIAGRO_Estiver_Preenchido_Com_Zero_Retornar_Quebra_De_Regra()
        {
            var recomendacao = ObterRecomendacaoTeste();
            recomendacao.ProdutoIDIAGRO = 0;

            Assert.False(recomendacao.EstadoValido(), recomendacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_AreaTratar_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var recomendacao = ObterRecomendacaoTeste();
            recomendacao.AreaTratar = 0;

            Assert.False(recomendacao.EstadoValido(), recomendacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_UnidadeMedidaDoseID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var recomendacao = ObterRecomendacaoTeste();
            recomendacao.UnidadeMedidaDoseID = 0;

            Assert.False(recomendacao.EstadoValido(), recomendacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_Dose_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var recomendacao = ObterRecomendacaoTeste();
            recomendacao.Dose = 0;

            Assert.False(recomendacao.EstadoValido(), recomendacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_IntervaloSeguranca_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var recomendacao = ObterRecomendacaoTeste();
            recomendacao.IntervaloSeguranca = 0;

            Assert.False(recomendacao.EstadoValido(), recomendacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_QuantidadeTotal_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var recomendacao = ObterRecomendacaoTeste();
            recomendacao.QuantidadeTotal = 0;

            Assert.False(recomendacao.EstadoValido(), recomendacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_UnidadeMedidaVolumeCaladaID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var recomendacao = ObterRecomendacaoTeste();
            recomendacao.UnidadeMedidaVolumeCaladaID = 0;

            Assert.False(recomendacao.EstadoValido(), recomendacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_VolumeCalda_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var recomendacao = ObterRecomendacaoTeste();
            recomendacao.VolumeCalda = 0;

            Assert.False(recomendacao.EstadoValido(), recomendacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_ClasseAgronomicaIDIAGRO_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var recomendacao = ObterRecomendacaoTeste();
            recomendacao.ClasseAgronomicaIDIAGRO = 0;

            Assert.False(recomendacao.EstadoValido(), recomendacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_ClasseAgronomicaDescricao_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var recomendacao = ObterRecomendacaoTeste();
            recomendacao.ClasseAgronomicaDescricao = string.Empty;

            Assert.False(recomendacao.EstadoValido(), recomendacao.ObterMensagensPorExtenso());
        }
        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_ClasseToxicologicaIDIAGRO_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var recomendacao = ObterRecomendacaoTeste();
            recomendacao.ClasseToxicologicaIDIAGRO = 0;

            Assert.False(recomendacao.EstadoValido(), recomendacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_ClasseToxicologicaDescricao_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var recomendacao = ObterRecomendacaoTeste();
            recomendacao.ClasseToxicologicaDescricao = string.Empty;

            Assert.False(recomendacao.EstadoValido(), recomendacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_ModalidadeIDIAGRO_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var recomendacao = ObterRecomendacaoTeste();
            recomendacao.ModalidadeIDIAGRO = 0;

            Assert.False(recomendacao.EstadoValido(), recomendacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_ModalidadeDescricao_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var recomendacao = ObterRecomendacaoTeste();
            recomendacao.ModalidadeDescricao = string.Empty;

            Assert.False(recomendacao.EstadoValido(), recomendacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_EpocaAplicacao_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var recomendacao = ObterRecomendacaoTeste();
            recomendacao.EpocaAplicacao = string.Empty;

            Assert.False(recomendacao.EstadoValido(), recomendacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_Observacao_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var recomendacao = ObterRecomendacaoTeste();
            recomendacao.Observacao = string.Empty;

            Assert.False(recomendacao.EstadoValido(), recomendacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_Todos_Campos_Obrigatorios_Estiverem_Preenchidos_Retornar_Sucesso()
        {
            var recomendacao = ObterRecomendacaoTeste();

            Assert.True(recomendacao.EstadoValido(), recomendacao.ObterMensagensPorExtenso());
        }

        private ReceitaAgronomicaRecomendacaoTecnica ObterRecomendacaoTeste()
        {
            return ReceitaAgronomicaRecomendacaoTecnicaBuilder
                .CriarUmaNovaReceitaAgronomicaRecomendacaoTecnicaBuilder()
                .ComProdutoIDIAGRO(88)
                .ComUnidadeMedidaTotalID(5)
                .ComUnidadeMedidaDoseID(5)
                .ComUnidadeMedidaVolumeCaladaID(8)
                .ComModalidadeIDIAGRO(55)
                .ComModalidadeDescricao("Modalidade")
                .ComQuantidadeTotal(55)
                .ComAreaTratar(54545)
                .ComIntervaloSeguranca(55)
                .ComVolumeCalda(151)
                .ComClasseAgronomicaDescricao("Classe agronomica")
                .ComClasseAgronomicaIDIAGRO(656)
                .ComClasseToxicologicaDescricao("Toxico")
                .ComClasseToxicologicaIDIAGRO(55)
                .ComDiagnosticoDescricao("Diagnóstico")
                .ComDiagnosticoIDIAGRO(555)
                .ComDose(5)
                .ComEpocaAplicacao("epoca")
                .ComInstrucoesAplicacaoAerea("Instrucao")
                .ComAreaTratar(212121)
                .ComObservacao("Observação")
                .Criar();

        }

    }
}
