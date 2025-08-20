namespace Domain.Logic.Services.DividaAtiva.Administrativa.Fisica
{
    using Commons.Util;
    using ConstantTypes.DividaAtiva;
    using ConstantTypes.Financeiro;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using System;
    using System.Linq;
    using static System.DateTime;

    public partial class DividaAtivaAdmFisicaService
    {
        public DividaAtivaAnuidade ConfigurarValoresPasso2(int exercicio, decimal valorAnuidade, DateTime dataRecebimentoDivida)
        {
            var dividaAtivaAnuidade = new DividaAtivaAnuidade();

            if (valorAnuidade <= 0)
                dividaAtivaAnuidade.AdicionarQuebraDeRegra("Obrigatório informar o Valor da Anuidade!");
            if (dataRecebimentoDivida == MinValue)
                dividaAtivaAnuidade.AdicionarQuebraDeRegra("Obrigatório informar a Data do Recebimento da Dívida Ativa!");

            dividaAtivaAnuidade = _gerarProcessoDividaAtivaAnuidadeService.ObterValorCorrigidoAnuidadeEPrescricao(exercicio, valorAnuidade, dataRecebimentoDivida);
            return dividaAtivaAnuidade;
        }

        public decimal ObterValorAnuidadePasso2(int dividaAtivaID, int exercicio)
        {
            var valorAnuidade = (decimal)0;
            var dividaAtiva = ObterPorID(dividaAtivaID);
            if (!dividaAtiva.EhValido) return valorAnuidade;

            if (dividaAtiva.ObterInteressado().CpfCnpj.ValidarCPF())
            {
                var profissionalSistema = _profissionalSistemaRepository.ObterPorCpf(dividaAtiva.ObterInteressado()?.CpfCnpj);
                if (profissionalSistema != null)
                {
                    var criterioCobranca = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio((ETipoCriterioCobranca)profissionalSistema.TipoCriterioCobrancaAnuidade, exercicio);
                    if (criterioCobranca == null) return valorAnuidade;

                    valorAnuidade = criterioCobranca.Valor ?? 0;
                }
            }
            else if (dividaAtiva.ObterInteressado().CpfCnpj.ValidarCnpj())
            {
                var empresaSistema = _empresaSistemaRepository.ObterPorCnpj(dividaAtiva.ObterInteressado()?.CpfCnpj);
                if (empresaSistema == null) return valorAnuidade;

                var criterioCobranca = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(ETipoCriterioCobranca.Anuidade_PJ, exercicio);
                if (criterioCobranca == null) return valorAnuidade;

                valorAnuidade = criterioCobranca.ObterValorPelaFaixa(empresaSistema.CapitalSocialAnuidade);
            }

            return valorAnuidade;
        }

        public DateTime CalcularDataTermoInicialPasso2(DateTime data)
        {
            return _calculoDataTermoInicialDividaAtivaAIService.CalcularDataTermoInicialDividaAtivaAI(data);
        }

        public decimal CalcularValorAtualizadoMultaAIPasso2(DateTime dataTermoInicial, DateTime dataAutuacao, decimal valorMulta)
        {
            return CalcularValorAtualizadoMultaAI(dataTermoInicial, dataAutuacao, valorMulta);
        }

        public DividaAtiva SalvarDadosPasso2(DividaAtiva dividaAtivaPasso, UsuarioLogado usuarioLogado)
        {
            var dividaAtiva = ObterParaInformarDadosPasso1Ou2(dividaAtivaPasso.DividaAtivaID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtivaPasso = PreencherCamposDividaAtivaAIOuAnuidade(dividaAtivaPasso, dividaAtiva.TipoProcessoValorID);
            dividaAtivaPasso.EstadoValidoInformacaoProcesso(dividaAtiva, _profissionalSistemaRepository.ObterPorCpf(dividaAtiva.ObterInteressado()?.CpfCnpj), _empresaSistemaRepository.ObterPorCnpj(dividaAtiva.ObterInteressado()?.CpfCnpj));
            if (!dividaAtivaPasso.EhValido)
            {
                dividaAtiva.AdicionarQuebrasDeRegra(dividaAtivaPasso.ObterMensagens());
                return dividaAtiva;
            }

            dividaAtiva = AtualizaInformacoesProcesso(dividaAtiva, dividaAtivaPasso, usuarioLogado.UsuarioID);
            if (!dividaAtiva.EhValido) return dividaAtiva;

            dividaAtiva.EhValido = _repository.Atualizar(dividaAtiva);
            dividaAtiva.AdicionarMensagem(dividaAtiva.EhValido ? "Informações do Processo salvas com sucesso!" : "Não foi possível salvar as informações do processo!", dividaAtiva.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return dividaAtiva;
        }

        private DividaAtiva AtualizaInformacoesProcesso(DividaAtiva dividaAtiva, DividaAtiva dividaAtivaPasso, int usuarioID)
        {
            if (dividaAtiva.TipoProcessoValorID == ETipoProcessoDividaAtiva.Auto_de_infração)
                dividaAtiva.AtualizaInformacoesDadosProcessoAutoInfracao(dividaAtivaPasso.DividaAtivaAI, usuarioID);
            else
                dividaAtiva.AtualizaInformacoesDadosProcessoAnuidade(dividaAtivaPasso.Anuidades, usuarioID);

            dividaAtiva.AtualizarUltimoPasso(EPassoDividaAtiva.Passo_2________Informações_sobre_o_Processo, usuarioID);
            return dividaAtiva;
        }
        private DividaAtiva PreencherCamposDividaAtivaAIOuAnuidade(DividaAtiva dividaAtivaPasso, ETipoProcessoDividaAtiva tipoProcessoValorID)
        {
            switch (tipoProcessoValorID)
            {
                case ETipoProcessoDividaAtiva.Auto_de_infração when dividaAtivaPasso.DividaAtivaAI != null:
                    dividaAtivaPasso.DividaAtivaAI.DataPrescricao = dividaAtivaPasso.DividaAtivaAI.DataTermoInicial.CalcularPrazoPrescricional();
                    dividaAtivaPasso.DividaAtivaAI.ProcessoAIInstanciaJulgadora = _processoAIInstanciaJulgadoraRepository.ObterPorID(dividaAtivaPasso.DividaAtivaAI.ProcessoAIInstanciaJulgadoraID);
                    break;
                case ETipoProcessoDividaAtiva.Anuidade:
                    dividaAtivaPasso.Anuidades.ToList().ForEach(a =>
                    {
                        a.ValorOriginal = a.ValorDevido;                        
                        a.DataTermoInicial = a.ObterDataPrimeiroAbrilExercicio(a.Exercicio);
                        a.DataPrescricao = a.DataTermoInicial.CalcularPrazoPrescricional();
                    });
                    break;
            }

            return dividaAtivaPasso;
        }
    }
}