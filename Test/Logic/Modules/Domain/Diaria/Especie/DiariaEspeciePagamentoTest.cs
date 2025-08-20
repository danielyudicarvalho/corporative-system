namespace Test.Logic.Modules.Domain.Diaria.Especie
{
    using Builders.Cadastro;
    using Builders.Diaria;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria.EspeciePagamento;
    using NUnit.Framework;
    using System;

    [TestFixture]
    public class DiariaEspeciePagamentoTest
    {
        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Especie_Não_Estiver_Preenchida_Retornar_Quebra_De_Regra()
        {
            var especiePagamento = EspeciePagamentoValido();
            especiePagamento.EspecieValorID = 0;
            Assert.False(especiePagamento.EstadoValido(),especiePagamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Especie_For_Diária_E_O_TipoBeneficiarioValorID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var especiePagamento = EspeciePagamentoValido();
            especiePagamento.TipoBeneficiarioValorID = null;
            especiePagamento.EspecieValorID = EEspeciePagamento.Diária;
            Assert.False(especiePagamento.EstadoValido(), especiePagamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Exercício_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var especiePagamento = EspeciePagamentoValido();
            especiePagamento.Exercicio = 0;
            Assert.False(especiePagamento.EstadoValido(), especiePagamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_Valor_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var especiePagamento = EspeciePagamentoValido();
            especiePagamento.Valor = 0;
            Assert.False(especiePagamento.EstadoValido(), especiePagamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_O_UsuarioCadastroID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var especiePagamento = EspeciePagamentoValido();
            especiePagamento.UsuarioCadastroID = 0;
            Assert.False(especiePagamento.EstadoValido(), especiePagamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_SituacaoValorID_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var especiePagamento = EspeciePagamentoValido();
            especiePagamento.SituacaoValorID = 0;
            Assert.False(especiePagamento.EstadoValido(), especiePagamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_DataCadastro_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var especiePagamento = EspeciePagamentoValido();
            especiePagamento.DataCadastro = DateTime.MinValue;
            Assert.False(especiePagamento.EstadoValido(), especiePagamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Especie_For_Indenização_por_quilometro_rodado_E_O_ValorLimite_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var especiePagamento = EspeciePagamentoValido();
            especiePagamento.EspecieValorID = EEspeciePagamento.Indenização_por_quilometro_rodado;
            especiePagamento.ValorLimite = null;
            Assert.False(especiePagamento.EstadoValido(), especiePagamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Especie_For_Indenização_por_quilometro_rodado_E_O_ValorLimite_Fo_Menor_Que_O_Valor_Retornar_Quebra_De_Regra()
        {
            var especiePagamento = EspeciePagamentoValido();
            especiePagamento.EspecieValorID = EEspeciePagamento.Indenização_por_quilometro_rodado;
            especiePagamento.Valor = 15;
            especiePagamento.ValorLimite = 10;
            Assert.False(especiePagamento.EstadoValido(), especiePagamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Especie_For_Indenização_por_quilometro_rodado_E_A_DataValidade_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var especiePagamento = EspeciePagamentoValido();
            especiePagamento.EspecieValorID = EEspeciePagamento.Indenização_por_quilometro_rodado;
            especiePagamento.DataValidade = null;
            Assert.False(especiePagamento.EstadoValido(), especiePagamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Especie_For_Indenização_por_quilometro_rodado_E_A_DataValidade_For_Menor_Que_Data_Atual_Retornar_Quebra_De_Regra()
        {
            var especiePagamento = EspeciePagamentoValido();
            especiePagamento.EspecieValorID = EEspeciePagamento.Indenização_por_quilometro_rodado;
            especiePagamento.DataValidade = DateTime.Today.AddDays(-1);
            Assert.False(especiePagamento.EstadoValido(), especiePagamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Especie_For_Emissão_de_passagem_aérea_E_A_UF_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var especiePagamento = EspeciePagamentoValido();
            especiePagamento.EspecieValorID = EEspeciePagamento.Emissão_de_passagem_aérea;
            especiePagamento.UFs.Clear();
            Assert.False(especiePagamento.EstadoValido(), especiePagamento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_A_Especie_For_Diária_E_A_UF_Não_Estiver_Preenchido_Retornar_Quebra_De_Regra()
        {
            var especiePagamento = EspeciePagamentoValido();
            especiePagamento.EspecieValorID = EEspeciePagamento.Diária;
            especiePagamento.UFs.Clear();
            Assert.False(especiePagamento.EstadoValido(), especiePagamento.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Invocar_O_Estado_Valido_E_Satisfaca_As_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var especiePagamento = EspeciePagamentoValido();
            
            Assert.True(especiePagamento.EstadoValido(), especiePagamento.ObterMensagensPorExtenso());
        }

        private DiariaEspeciePagamento EspeciePagamentoValido()
        {
            return DiariaEspeciePagamentoBuilder.CriarUmaNovaEspeciePagamento()
                .ComEspecie(EEspeciePagamento.Indenização_por_quilometro_rodado)
                .ComValor(1500)
                .ComValorLimite(2000)
                .ComExercicio(DateTime.Now.Year)
                .ComDataValidade(DateTime.Now.AddMonths(1))
                .ComSituacao(ESituacaoDiariaEspeciePagamento.PENDENTE)
                .ComDataCadastro(DateTime.Now)
                .ComUsuarioCadastroID(15)
                .AdicionarUF(UnidadeFederativaBuilder.CriarUmaNovaUnidadeFederativa()
                    .ComUf("MS")
                    .ComUnidadeFederativaID(12)
                    .Criar())
                .Criar();
        }

    }
}
