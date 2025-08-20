namespace Domain.Logic.Services.DividaAtiva.Administrativa
{
    using Architecture;
    using Entities.DividaAtiva;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using Interfaces.Service.Modules.Financeiro;
    using System;

    public abstract class BaseDividaAtivaAdmService : BaseService<DividaAtiva>
    {
        protected new readonly IDividaAtivaRepository _repository;
        protected readonly IINPCService _inpcService;
        protected readonly IFeriadoRepository _feriadoRepository;
        protected readonly IRestricaoRepository _restricaoRepository;
        protected readonly ICalculoDataTermoInicialDividaAtivaAIService _calculoDataTermoInicialDividaAtivaAIService;

        protected BaseDividaAtivaAdmService(IDividaAtivaRepository repository,
            IFeriadoRepository feriadoRepository,
            IINPCService inpcService,
            IRestricaoRepository restricaoRepository,
            ICalculoDataTermoInicialDividaAtivaAIService calculoDataTermoInicialDividaAtivaAIService) : base(repository)
        {
            _repository = repository;
            _inpcService = inpcService;
            _restricaoRepository = restricaoRepository;
            _feriadoRepository = feriadoRepository;
            _calculoDataTermoInicialDividaAtivaAIService = calculoDataTermoInicialDividaAtivaAIService;
        }

        protected decimal CalcularValorAtualizadoMultaAI(DateTime dataTermoInicial, DateTime dataAutuacao, decimal valorMulta)
        {
            var valorInpc = _inpcService.CalcularINPC(dataAutuacao, dataTermoInicial, valorMulta);

            return valorInpc <= 0 ? valorMulta : decimal.Round(valorMulta + valorInpc, 4);
        }

        protected DividaAtiva ObterPorID(int dividaAtivaID)
        {
            var divida = _repository.ObterPorID(dividaAtivaID);

            if (divida == null)
            {
                divida = new DividaAtiva();
                divida.AdicionarQuebraDeRegra("Dívida ativa não encontrada!");
            }

            return divida;
        }
    }
}