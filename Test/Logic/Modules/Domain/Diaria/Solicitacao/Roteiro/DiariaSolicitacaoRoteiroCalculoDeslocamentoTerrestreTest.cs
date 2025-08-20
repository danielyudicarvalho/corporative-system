namespace Test.Logic.Modules.Domain.Diaria.Solicitacao.Roteiro
{
    using Builders.Administracao;
    using Builders.Cadastro;
    using Builders.Diaria;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Diaria.EspeciePagamento;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoRoteiroTest
    {
        private const int LimiteMinimoDeslocamentoTerrestre = 25;

        [Test]
        public void Dado_Gerar_Cálculo_De_Indenização_Por_Quilometro_Rodado_Em_Que_A_Espécie_De_Pagamento_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroVeiculoProprio();

            roteiro.GerarCalculoIndenizacaoQuilometroRodado(null, Configuracoes(), _usuarioLogado.UsuarioID);

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cálculo_De_Indenização_Por_Quilometro_Rodado_Em_Que_A_Data_De_Validade_Da_Espécie_De_Pagamento_Esteja_Vencida_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroVeiculoProprio();

            roteiro.GerarCalculoIndenizacaoQuilometroRodado(EspeciePagamentoIndenizacaoQuilometroRodado(2, 500, Today.AddDays(-1)), Configuracoes(), _usuarioLogado.UsuarioID);

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cálculo_De_Indenização_Por_Quilometro_Rodado_Em_Que_A_Data_De_Validade_Da_Espécie_De_Pagamento_Não_Esteja_Preenchida_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroVeiculoProprio();

            roteiro.GerarCalculoIndenizacaoQuilometroRodado(EspeciePagamentoIndenizacaoQuilometroRodado(2, 500, null), Configuracoes(), _usuarioLogado.UsuarioID);

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cálculo_De_Indenização_Por_Quilometro_Rodado_Em_Que_O_Valor_Limite_Da_Espécie_De_Pagamento_Não_Esteja_Preenchido_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroVeiculoProprio();

            roteiro.GerarCalculoIndenizacaoQuilometroRodado(EspeciePagamentoIndenizacaoQuilometroRodado(2, null, Today.AddDays(3)), Configuracoes(), _usuarioLogado.UsuarioID);

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cálculo_De_Indenização_Por_Quilometro_Rodado_Em_Que_Não_Exista_Configuração_Ativa_De_Distância_Mínima_De_Deslocamento_Terrestre_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroVeiculoProprio();

            roteiro.GerarCalculoIndenizacaoQuilometroRodado(EspeciePagamentoIndenizacaoQuilometroRodado(2, 500, Today.AddDays(3)), new List<ConfiguracaoModulo>(), _usuarioLogado.UsuarioID);

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cálculo_De_Indenização_Por_Quilometro_Rodado_Realizado_Em_Que_O_Deslocamento_Terrestre_Seja_Menor_Que_O_Limite_O_Roteiro_Não_Deve_Possuir_Cálculos_Ativos()
        {
            var roteiro = RoteiroVeiculoProprio();
            roteiro.DeslocamentoTerrestre.Quilometro = LimiteMinimoDeslocamentoTerrestre - 1;

            roteiro.GerarCalculoIndenizacaoQuilometroRodado(EspeciePagamentoIndenizacaoQuilometroRodado(2, 500, Today.AddDays(3)), Configuracoes(), _usuarioLogado.UsuarioID);

            Assert.True(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
            Assert.False(roteiro.CalculosAtivos.Any());
        }

        [Test]
        public void Dado_Gerar_Cálculo_De_Indenização_Por_Quilometro_Rodado_Realizado_O_Roteiro_Deve_Possuir_Cálculos_Ativos()
        {
            var roteiro = RoteiroVeiculoProprio();

            roteiro.GerarCalculoIndenizacaoQuilometroRodado(EspeciePagamentoIndenizacaoQuilometroRodado(2, 500, Today.AddDays(3)), Configuracoes(), _usuarioLogado.UsuarioID);

            Assert.True(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
            Assert.True(roteiro.CalculosAtivos.Any());
        }

        [Test]
        public void Dado_Gerar_Cálculo_De_Indenização_Por_Quilometro_Rodado_Realizado_A_Quantidade_De_Cálculos_Do_Roteiro_Deve_Ser_Um()
        {
            var roteiro = RoteiroVeiculoProprio();

            roteiro.GerarCalculoIndenizacaoQuilometroRodado(EspeciePagamentoIndenizacaoQuilometroRodado(2, 500, Today.AddDays(3)), Configuracoes(), _usuarioLogado.UsuarioID);

            Assert.True(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
            Assert.True(roteiro.CalculosAtivos.Any());
            Assert.AreEqual(1, roteiro.CalculosAtivos.Count());
        }

        [Test]
        public void Dado_Gerar_Cálculo_De_Indenização_Por_Quilometro_Rodado_Realizado_Os_Cálculos_Do_Roteiro_Devem_Estar_Válidos()
        {
            var roteiro = RoteiroVeiculoProprio();
            var valor = new decimal(2);
            var valorCalculo = decimal.Round(valor * roteiro.DeslocamentoTerrestre.Quilometro, 2);

            roteiro.GerarCalculoIndenizacaoQuilometroRodado(EspeciePagamentoIndenizacaoQuilometroRodado(valor, 500, Today.AddDays(3)), Configuracoes(), _usuarioLogado.UsuarioID);

            Assert.True(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
            Assert.True(roteiro.CalculosAtivos.Any());
            Assert.True(roteiro.CalculosAtivos.Any(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Indenização_por_quilometro_rodado && c.ValorTotal == valorCalculo && c.Quantidade == roteiro.DeslocamentoTerrestre.Quilometro));
        }

        [Test]
        public void Dado_Gerar_Cálculo_De_Indenização_Por_Quilometro_Rodado_Realizado_Em_Que_O_Cálculo_Ultrapasse_O_Valor_Limite_O_Valor_Do_Cálculo_Deve_Ser_O_Valor_Limite()
        {
            var roteiro = RoteiroVeiculoProprio();
            roteiro.DeslocamentoTerrestre.Quilometro = 500;
            var valorLimite = new decimal(539.19);

            roteiro.GerarCalculoIndenizacaoQuilometroRodado(EspeciePagamentoIndenizacaoQuilometroRodado(2, valorLimite, Today.AddDays(3)), Configuracoes(), _usuarioLogado.UsuarioID);

            Assert.True(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
            Assert.True(roteiro.CalculosAtivos.Any());
            Assert.True(roteiro.CalculosAtivos.Any(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Indenização_por_quilometro_rodado && c.ValorTotal == valorLimite && c.Quantidade == roteiro.DeslocamentoTerrestre.Quilometro));
        }

        private DiariaSolicitacaoRoteiro RoteiroVeiculoProprio()
        {
            var municipioOrigem = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(1)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipioDestino = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(2)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var deslocamentoTerrestre = DiariaDeslocamentoTerrestreBuilder
                .CriarUmaNovaDiariaDeslocamentoTerrestre()
                .ComMunicipioOrigem(municipioOrigem)
                .ComMunicipioDestino(municipioDestino)
                .ComQuilometro(LimiteMinimoDeslocamentoTerrestre + 20)
                .ComSituacao(ESituacaoDiariaDeslocamentoTerrestre.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            return DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
                .ComDataHoraInicio(Now.AddHours(1))
                .ComMunicipioOrigem(municipioOrigem)
                .ComDataHoraFim(Now.AddDays(5))
                .ComMunicipioDestino(municipioDestino)
                .ComMeioTransporte(EMeioTransporte.Veículo_Próprio)
                .ComDeslocamentoTerrestre()
                .ComDeslocamentoTerrestre(deslocamentoTerrestre)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
        }
        private DiariaEspeciePagamento EspeciePagamentoIndenizacaoQuilometroRodado(decimal valor, decimal? valorLimite, DateTime? dataValidade)
        {
            var especiePagamento = DiariaEspeciePagamentoBuilder
                .CriarUmaNovaEspeciePagamento()
                .ComDiariaEspeciePagamentoID(1)
                .ComEspecie(EEspeciePagamento.Indenização_por_quilometro_rodado)
                .ComValor(valor)
                .ComSituacao(ESituacaoDiariaEspeciePagamento.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();

            especiePagamento.ValorLimite = valorLimite;
            especiePagamento.DataValidade = dataValidade;
            return especiePagamento;
        }
        private List<ConfiguracaoModulo> Configuracoes()
        {
            var configuracaoLimiteMinimoDeslocamentoTerrestre = ConfiguracaoModuloBuilder
                .CriarUmaNovaConfiguracaoModulo()
                .ComInteiro(LimiteMinimoDeslocamentoTerrestre)
                .ComTipo(ETipoConfiguracaoModulo.Distância_mínima_de_deslocamento_terrestre)
                .Criar();

            return new List<ConfiguracaoModulo> { configuracaoLimiteMinimoDeslocamentoTerrestre };
        }
    }
}