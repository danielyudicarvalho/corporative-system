namespace Domain.Logic.Services.DividaAtiva.Administrativa
{
    using Entities.DividaAtiva;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using System;

    public class CalculoDataTermoInicialDividaAtivaAIService : ICalculoDataTermoInicialDividaAtivaAIService
    {
        private readonly IFeriadoRepository _feriadoRepository;
        private readonly IRestricaoRepository _restricaoRepository;

        public CalculoDataTermoInicialDividaAtivaAIService(IFeriadoRepository feriadoRepository,
            IRestricaoRepository restricaoRepository)
        {
            _feriadoRepository = feriadoRepository;
            _restricaoRepository = restricaoRepository;
        }

        public DateTime CalcularDataTermoInicialDividaAtivaAI(DateTime data)
        {
            var dataInicial = _feriadoRepository.ObtemDiaUtilComExpedienteMaisProximo(data.AddDays(1));
            var dataTermoInicial = _feriadoRepository.ObtemDiaUtilComExpedienteMaisProximo(new DividaAtivaAI().CalcularDataTermoInicial(dataInicial));
            var restricao = _restricaoRepository.ObterRestricaoInterrompePrazoProcessualFinalizada(dataTermoInicial);

            while (restricao != null)
            {
                dataTermoInicial = _feriadoRepository.ObtemDiaUtilComExpedienteMaisProximo(restricao.DataFinal.Value.AddDays(1));

                restricao = _restricaoRepository.ObterRestricaoInterrompePrazoProcessualFinalizada(dataTermoInicial);
            }

            return dataTermoInicial;
        }
    }
}