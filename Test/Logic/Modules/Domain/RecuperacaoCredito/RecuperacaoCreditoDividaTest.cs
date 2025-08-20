namespace Test.Logic.Modules.Domain.RecuperacaoCredito
{
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class RecuperacaoCreditoTest
    {
        [Test]
        public void Ao_Validar_Passo_2_E_A_Anuidade_ID_Não_Estiver_Preenchida_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeValidaParaSalvarPasso2();
            recuperacaoCredito.Anuidades.First().AnuidadeProfissionalID = null;

            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }
      
        [Test]
        public void Ao_Validar_Passo_2_E_Usuario_De_Cadastro_Da_Anuidade_Não_Estiver_Preenchida_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeValidaParaSalvarPasso2();
            recuperacaoCredito.Anuidades.First().UsuarioCadastroID = 0;

            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_A_Data_De_Cadastro_Da_Anuidade_Não_Estiver_Preenchida_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeValidaParaSalvarPasso2();
            recuperacaoCredito.Anuidades.First().DataCadastro = DateTime.MinValue;

            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Validar_Passo_2_E_O_Valor_Devido_Da_Anuidade_Não_Estiver_Preenchida_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeValidaParaSalvarPasso2();
            recuperacaoCredito.Anuidades.First().ValorDevido = null;

            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_O_Valor_Multa_Da_Anuidade_Não_Estiver_Preenchida_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeValidaParaSalvarPasso2();
            recuperacaoCredito.Anuidades.First().ValorMulta = null;

            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_O_Valor_Total_Devido_Da_Anuidade_Não_Estiver_Preenchida_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeValidaParaSalvarPasso2();
            recuperacaoCredito.Anuidades.First().ValorTotalDevido = null;

            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Validar_Passo_2_Anuidade_Estiver_Valida_Retornar_Sucesso()
        {
            var recuperacaoCredito = RecuperacaoCreditoAnuidadeValidaParaSalvarPasso2();

            recuperacaoCredito.ValidarPasso2();

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_Dívida_E_Não_Tiver_Dividas_Validas_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            recuperacaoCredito.DividasAtivas.Clear();

            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_Dívida_E_O_Ano_Não_Estiver_Informado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            recuperacaoCredito.DividasAtivas.First().Ano = 0;

            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_Dívida_E_O_Numero_Do_Processo_Não_Estiver_Informado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            recuperacaoCredito.DividasAtivas.First().NumeroProcesso = null;

            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_Dívida_E_O_TipoProcessoValorID_Não_Estiver_Informado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            recuperacaoCredito.DividasAtivas.First().TipoProcessoValorID = 0;

            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_Dívida_E_O_ValorInicialDevido_Não_Estiver_Informado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            recuperacaoCredito.DividasAtivas.First().ValorInicialDevido = 0;

            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_Dívida_E_O_ValorAtualizado_Não_Estiver_Informado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            recuperacaoCredito.DividasAtivas.First().ValorAtualizado = 0;

            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_Dívida_E_O_ValorAtualizado_For_Menor_Que_O_Valor_Iniciado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            recuperacaoCredito.DividasAtivas.First().ValorAtualizado = recuperacaoCredito.DividasAtivas.First().ValorInicialDevido - 1;

            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_Dívida_E_O_ValorJurosMora_Não_Estiver_Informado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            recuperacaoCredito.DividasAtivas.First().ValorJurosMora = 0;

            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_Dívida_E_O_ValorTotalDevido_Não_For_A_Somatoria_Do_Valor_Atualizado_Com_Juros_De_Mora_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            recuperacaoCredito.DividasAtivas.First().ValorTotalDevido = 1;

            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_Dívida_E_O_FaseValorID_Não_Estiver_Informado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            recuperacaoCredito.DividasAtivas.First().FaseValorID = 0;

            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_Dívida_E_O_TipoCobrancaValorID_Não_Estiver_Informado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            recuperacaoCredito.DividasAtivas.First().TipoCobrancaValorID = 0;

            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_A_Fase_For_Executiva_E_A_Cobranca_Não_For_CDA_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            recuperacaoCredito.DividasAtivas.First().FaseValorID =EFaseDividaAtiva.Executiva;
            recuperacaoCredito.DividasAtivas.First().TipoCobrancaValorID = ETipoCobrancaDividaAtivaRecuperacaoCredito.Carta_de_Cobrança;

            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_Dívida_E_O_DataCadastro_Não_Estiver_Informado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            recuperacaoCredito.DividasAtivas.First().DataCadastro = DateTime.MinValue;

            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_Dívida_E_O_UsuarioCadastroID_Não_Estiver_Informado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            recuperacaoCredito.DividasAtivas.First().UsuarioCadastroID = 0;

            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_Dívida_E_A_Mesma_Possuir_Tipo_Processo_Diferente_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var dividaAtiva = RecuperacaoCreditoDividaAtivaBuilder
                .CriarUmaNovaRecuperacaoCreditoDividaAtiva()
                .ComRecuperacaoCreditoDividaAtivaID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA)
                .ComTipoProcessoDividaAtiva(ETipoProcessoDividaAtiva.Anuidade)
                .ComFaseDividaAtiva(EFaseDividaAtiva.Administrativa)
                .ComTipoCobrancaDividaAtiva(ETipoCobrancaDividaAtivaRecuperacaoCredito.CADIN)
                .ComNumeroProcesso($"{Today.Year}{Guid.NewGuid().GetHashCode()}")
                .ComValorInicialDevido(500)
                .ComAno(Today.AddYears(-1).Year)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(9)
                .ComValorAtualizado(600)
                .ComValorJurosMora(100)
                .ComValorTotalDevido(700)
                .Criar();

            recuperacaoCredito.DividasAtivas.Add(dividaAtiva);


            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_Dívida_E_A_Mesma_Possuir_Fase_Diferente_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var dividaAtiva = RecuperacaoCreditoDividaAtivaBuilder
                .CriarUmaNovaRecuperacaoCreditoDividaAtiva()
                .ComRecuperacaoCreditoDividaAtivaID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA)
                .ComTipoProcessoDividaAtiva(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComFaseDividaAtiva(EFaseDividaAtiva.Executiva)
                .ComTipoCobrancaDividaAtiva(ETipoCobrancaDividaAtivaRecuperacaoCredito.CDA)
                .ComNumeroProcesso($"{Today.Year}{Guid.NewGuid().GetHashCode()}")
                .ComValorInicialDevido(500)
                .ComAno(Today.AddYears(-1).Year)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(9)
                .ComValorAtualizado(600)
                .ComValorJurosMora(100)
                .ComValorTotalDevido(700)
                .Criar();

            recuperacaoCredito.DividasAtivas.Add(dividaAtiva);


            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_Dívida_E_A_Mesma_Possuir_Mesmo_Numero_De_Processo_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var dividaAtiva = RecuperacaoCreditoDividaAtivaBuilder
                .CriarUmaNovaRecuperacaoCreditoDividaAtiva()
                .ComRecuperacaoCreditoDividaAtivaID(Guid.NewGuid().GetHashCode())
                .ComSituacao(ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA)
                .ComTipoProcessoDividaAtiva(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComFaseDividaAtiva(EFaseDividaAtiva.Executiva)
                .ComTipoCobrancaDividaAtiva(ETipoCobrancaDividaAtivaRecuperacaoCredito.CADIN)
                .ComNumeroProcesso(recuperacaoCredito.DividasAtivas.First().NumeroProcesso)
                .ComValorInicialDevido(500)
                .ComAno(Today.AddYears(-1).Year)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(9)
                .ComValorAtualizado(600)
                .ComValorJurosMora(100)
                .ComValorTotalDevido(700)
                .Criar();

            recuperacaoCredito.DividasAtivas.Add(dividaAtiva);


            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_Dívida_E_O_Ano_For_Maior_Que_O_Calendario_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            recuperacaoCredito.DividasAtivas.First().Ano = recuperacaoCredito.Calendario.DataLimiteDebito.Year + 1;

            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_Dívida_E_Cobrança_For_CDA_E_O_Numero_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var divida = recuperacaoCredito.DividasAtivas.First();
            divida.TipoCobrancaValorID = ETipoCobrancaDividaAtivaRecuperacaoCredito.CDA;
            divida.NumeroCDA = null;
            divida.DataEmissaoCDA = Today.AddYears(-3);


            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_Dívida_E_Cobrança_For_CDA_E_A__Data_Emissao_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var divida = recuperacaoCredito.DividasAtivas.First();
            divida.TipoCobrancaValorID = ETipoCobrancaDividaAtivaRecuperacaoCredito.CDA;
            divida.NumeroCDA = "5464565";
            divida.DataEmissaoCDA = null;


            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_Dívida_E_Cobrança_For_CDA_E_A__Data_Emissao_For_Maior_Que_A_Data_Limite_Do_Calendario_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
            var divida = recuperacaoCredito.DividasAtivas.First();
            divida.TipoCobrancaValorID = ETipoCobrancaDividaAtivaRecuperacaoCredito.CDA;
            divida.NumeroCDA = "5464565";
            divida.DataEmissaoCDA = recuperacaoCredito.Calendario.DataLimiteDebito.AddDays(1);


            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_Dívida_Estiver_Valida_Retornar_Sucesso()
        {
            var recuperacaoCredito = RecuperacaoCreditoDividaAtivaValidaParaSalvarPasso2();
         

            recuperacaoCredito.ValidarPasso2();

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_AI_E_O_Numero_Do_Processo_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            recuperacaoCredito.ProcessoAINumero = string.Empty;
            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_AI_E_A_ProcessoAISituacaoPenalidadeValorID_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            recuperacaoCredito.ProcessoAISituacaoPenalidadeValorID = 0;
            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_AI_E_A_ProcessoAIPenalidadeID_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            recuperacaoCredito.ProcessoAIPenalidadeID = 0;
            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_AI_E_ValorDevido_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            recuperacaoCredito.ValorDevido = 0;
            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_AI_E_ProcessoAIDataUltimoJulgamento_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            recuperacaoCredito.ProcessoAIDataUltimoJulgamento = MinValue;
            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_AI_E_ProcessoAIDataUltimoJulgamento_For_Maior_Que_A_Data_Limite_Do_Calendario_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            recuperacaoCredito.ProcessoAIDataUltimoJulgamento = recuperacaoCredito.Calendario.DataLimiteDebito.AddDays(1);
            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_AI_E_ProcessoAIAno_Não_Foi_Informado_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            recuperacaoCredito.ProcessoAIAno = 0;
            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_AI_E_ProcessoAIAno_For_Maior_Que_A_Data_Limite_Do_Calendario_Retornar_Quebra_De_Regra()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            recuperacaoCredito.ProcessoAIAno = recuperacaoCredito.Calendario.DataLimiteDebito.AddYears(1).Year;
            recuperacaoCredito.ValidarPasso2();

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_Passo_2_E_Tipo_AI_Estiver_Valida_Retornar_Sucesso()
        {
            var recuperacaoCredito = RecuperacaoCreditoProcessoAIValidaParaSalvarPasso2();
            recuperacaoCredito.ProcessoAIPenalidadeID = 545;

            recuperacaoCredito.ValidarPasso2();

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

    }
}