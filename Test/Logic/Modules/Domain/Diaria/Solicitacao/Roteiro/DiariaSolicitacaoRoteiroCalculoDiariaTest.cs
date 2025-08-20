namespace Test.Logic.Modules.Domain.Diaria.Solicitacao.Roteiro
{
    using Builders.Cadastro;
    using Builders.Diaria;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria.EspeciePagamento;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoRoteiroTest
    {
        [Test]
        public void Dado_Gerar_Cálculo_De_Diária_Em_Que_A_Espécie_De_Pagamento_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();

            roteiro.GerarCalculoDiaria(1, null, _usuarioLogado.UsuarioID);

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Cálculo_De_Diária_Realizado_O_Roteiro_Deve_Possuir_Cálculos_Ativos()
        {
            var roteiro = RoteiroDiaria();

            roteiro.GerarCalculoDiaria(1, EspeciePagamentoDiaria(100), _usuarioLogado.UsuarioID);

            Assert.True(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
            Assert.True(roteiro.CalculosAtivos.Any());
        }

        [Test]
        public void Dado_Gerar_Cálculo_De_Diária_Realizado_A_Quantidade_De_Cálculos_Do_Roteiro_Deve_Corresponder_Ao_Intervalo_De_Dias_Entre_Os_Períodos()
        {
            var roteiro = RoteiroDiaria();
            const int totalDiasEntrePeriodo = 3;

            roteiro.GerarCalculoDiaria(totalDiasEntrePeriodo, EspeciePagamentoDiaria(100), _usuarioLogado.UsuarioID);

            Assert.True(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
            Assert.True(roteiro.CalculosAtivos.Any());
            Assert.AreEqual(totalDiasEntrePeriodo, roteiro.CalculosAtivos.First(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Diária && !c.MeiaDiaria).Quantidade);
        }

        [Test]
        public void Dado_Gerar_Cálculo_De_Diária_Realizado_Os_Cálculos_Do_Roteiro_Devem_Estar_Válidos()
        {
            var roteiro = RoteiroDiaria();
            const int totalDiasEntrePeriodo = 3;
            var especiePagamento = EspeciePagamentoDiaria(new decimal(105.50));
            var valor = decimal.Round(especiePagamento.Valor * totalDiasEntrePeriodo, 2);

            roteiro.GerarCalculoDiaria(totalDiasEntrePeriodo, especiePagamento, _usuarioLogado.UsuarioID);

            Assert.True(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
            Assert.True(roteiro.CalculosAtivos.Any());
            Assert.True(roteiro.CalculosAtivos.Any(c => c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Diária && !c.MeiaDiaria && c.ValorTotal == valor && c.Quantidade == totalDiasEntrePeriodo));
        }

        private DiariaSolicitacaoRoteiro RoteiroDiaria()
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
            var solicitacao = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .Criar();
            return DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
                .ComSolicitacao(solicitacao)
                .ComDataHoraInicio(Now.AddHours(1))
                .ComMunicipioOrigem(municipioOrigem)
                .ComDataHoraFim(Now.AddDays(5))
                .ComMunicipioDestino(municipioDestino)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
        }
        private DiariaEspeciePagamento EspeciePagamentoDiaria(decimal valor)
        {
            return DiariaEspeciePagamentoBuilder
                .CriarUmaNovaEspeciePagamento()
                .ComDiariaEspeciePagamentoID(1)
                .ComEspecie(EEspeciePagamento.Diária)
                .ComValor(valor)
                .ComSituacao(ESituacaoDiariaEspeciePagamento.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
        }
    }
}