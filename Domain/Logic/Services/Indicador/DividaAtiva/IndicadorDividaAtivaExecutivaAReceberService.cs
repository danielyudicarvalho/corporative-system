namespace Domain.Logic.Services.Indicador.DividaAtiva
{
    using System.Linq;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Indicador.DividaAtiva;
    using Domain.Logic.Interfaces.Repository.Modules.Indicador.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.Indicador.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.DividaAtiva;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    public class IndicadorDividaAtivaExecutivaAReceberService : BaseService<IndicadorDividaAtivaExecutivaAReceber>, IIndicadorDividaAtivaExecutivaAReceberService
    {
        private readonly IIndicadorDividaAtivaExecutivaAReceberRepository repository;
        private readonly IDividaAtivaMemoriaCalculoService memoriaCalculoService;
        private readonly IDividaAtivaCobrancaExecucaoFiscalRepository dividaAtivaRepository;
        public IndicadorDividaAtivaExecutivaAReceberService(IIndicadorDividaAtivaExecutivaAReceberRepository repository, IDividaAtivaMemoriaCalculoService memoriaCalculoService, IDividaAtivaCobrancaExecucaoFiscalRepository dividaAtivaRepository) : base(repository)
        {
            this.repository = repository;
            this.memoriaCalculoService = memoriaCalculoService;
            this.dividaAtivaRepository = dividaAtivaRepository;
        }

        public IndicadorDividaAtivaExecutivaAReceber Processar(UsuarioLogado usuarioLogado)
        {
            var indicador = new IndicadorDividaAtivaExecutivaAReceber();

            var processos = repository.ObterDividasAguardandoProcessamento().ToList();

            if (!processos.Any())
            {
                indicador.AdicionarMensagem("Não foram encontrados dividas para serem processadas!", ETipoMensagem.INFORMATIVO);
                return indicador;
            }

            foreach (var processo in processos)
            {
                var divia = dividaAtivaRepository.ObterPorID(processo.DividaAtivaCobrancaExecucaoFiscalID);

                if (divia == null) continue;

                var memoria = memoriaCalculoService.GerarMemoriaCalculoParaPagamentoExecucaoFiscal(divia,new DividaAtivaCobrancaExecFiscMemoriaPag {PercentualHonorarioSucumbencia = 10}, usuarioLogado);
                if (!memoria.EhValido) continue;

                processo.InformarValores(divia, memoria);

                repository.Atualizar(processo);
            }

            return indicador;
        }
    }
}
