namespace Domain.Logic.Entities.Art
{
    using Commons.Util;
    using Administracao;
    using Cadastro.PF.Profissional;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Art;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class Art
    {
        public bool PodeAlterarSituacaoConcluidaPorFaltaDePagamento()
        {
            return new[] {ESituacaoART.ATIVA, ESituacaoART.BAIXADA}.Contains(SituacaoValorID) &&
                   TituloFinanceiro.GuiasAtivas.Any(x =>
                       x.Boleto.SituacaoValorID == ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE);
        }


        public void VerificaSePodeAlterarSituacaoConcluidaPorFaltaDePagamento()
        {
            VerificaSeEstaComSituacao(new[] { ESituacaoART.ATIVA, ESituacaoART.BAIXADA });

            if (!TituloFinanceiro.GuiasAtivas.Any(x => x.Boleto.SituacaoValorID == ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE))
                AdicionarQuebraDeRegra($"O Boleto não está {ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE.Descricao()}!");

        }

        internal void AlterarSituacaoConcluidaPorFaltaDePagamento(int usuarioID)
        {
            VerificaSePodeAlterarSituacaoConcluidaPorFaltaDePagamento();
            
            if(!EhValido) return;

            var boleto = TituloFinanceiro.ObterBoletoPorParcelaComBaixaPorRetornoENaoExecutouRotinaPosBaixa(ParcelaUnica);

            boleto.CancelarBaixaPorRetornoOnLine(usuarioID);
            if (!boleto.EhValido)
            {
                AdicionarQuebrasDeRegra(boleto.ObterMensagens());
                return;
            }

            AtualizarSituacao(ESituacaoART.CONCLUÍDA,usuarioID);

        }

        internal void AlteraSituacaoAposRecebimentoPorBaixaAutomaticaOuRetornoOnline(int usuarioID, List<ConfiguracaoModulo> configuracoes)
        {
            var boleto = TituloFinanceiro.ObterBoletoPorParcelaComBaixaPorRetornoENaoExecutouRotinaPosBaixa(ParcelaUnica);
            if (boleto == null)
            {
                AdicionarQuebraDeRegra("Não foi encontrado boleto com baixa por retorno!");
                return;
            }

            boleto.AtribuirExecutouRotinaAposBaixa(EBoleano.SIM, usuarioID);
            if (!boleto.EhValido)
            {
                AdicionarQuebrasDeRegra(boleto.ObterMensagens());
                return;
            }

            Ativar(usuarioID, configuracoes);
        }

        private void GerarSaldoRA(List<ConfiguracaoModulo> configuracoes, int usuarioID)
        {
            if (SituacaoValorID != ESituacaoART.ATIVA
                || EhComplementar
                || TipoArtValorID != ETipoArt.OBRA_SERVIÇO
                || TipoParticipacaoTecnicaValorID != ETipoParticipacaoTecnica.INDIVIDUAL
                || AtividadesTecnicas.All(atividade => !atividade.PodeGerarSaldoRA())
                || QtdMaximaRA.HasValue) return;

            configuracoes = configuracoes ?? new List<ConfiguracaoModulo>();

            var configuracaoModulo = configuracoes.LastOrDefault(config => config.TipoValorID == (FaixaContrato == 1 ? ETipoConfiguracaoModulo.Qtd_Máxima_Receituário_Faixa_1_ART : FaixaContrato == 2 ? ETipoConfiguracaoModulo.Qtd_Máxima_Receituário_Faixa_2_ART : ETipoConfiguracaoModulo.Qtd_Máxima_Receituário_Faixa_3_ART));
            if (configuracaoModulo == null)
            {
                AdicionarQuebraDeRegra($"Obrigatório informar a configuração de quantidade máxima de RA da faixa {FaixaContrato}!");
                return;
            }

            if (!configuracaoModulo.Inteiro.HasValue || configuracaoModulo.Inteiro <= 0)
            {
                AdicionarQuebraDeRegra($"Configuração de quantidade máxima de RA da faixa {FaixaContrato} inválida!");
                return;
            }

            QtdMaximaRA = configuracaoModulo.Inteiro;
            SaldoRA = configuracaoModulo.Inteiro;
            DataValidadeSaldoRA = Today.AddYears(1);

            Profissional.AdicionarMovimentoReceitaAgronomica(new ProfissionalSistemaMovimentoRA(this, $"Saldo gerado pela ativação da ART Nº <b>{NumeroArtFormatado}</b>.", QtdMaximaRA ?? 0, false, usuarioID));
            if (Profissional.EhValido) return;

            AdicionarQuebrasDeRegra(Profissional.ObterMensagens());
        }
    }
}