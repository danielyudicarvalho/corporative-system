namespace Domain.Logic.Services.Indicador.DividaAtiva
{
    using System.Linq;
    using Commons.Util;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Indicador.DividaAtiva;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using Domain.Logic.Interfaces.Repository.Modules.Indicador.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.Indicador.DividaAtiva;
    public class IndicadorDividaAtivaAdmAReceberService : BaseService<IndicadorDividaAtivaAdmAReceber>, IIndicadorDividaAtivaAdmAReceberService
    {
        private readonly IIndicadorDividaAtivaAdmAReceberRepository repository;
        private readonly IDividaAtivaRepository dividaAtivaRepository;
        private readonly IDividaAtivaMemoriaCalculoService memoriaCalculoService;

        public IndicadorDividaAtivaAdmAReceberService(IIndicadorDividaAtivaAdmAReceberRepository repository, IDividaAtivaRepository dividaAtivaRepository, IDividaAtivaMemoriaCalculoService memoriaCalculoService) : base(repository)
        {
            this.repository = repository;
            this.dividaAtivaRepository = dividaAtivaRepository;
            this.memoriaCalculoService = memoriaCalculoService;
        }

        public IndicadorDividaAtivaAdmAReceber Processar(UsuarioLogado usuarioLogado)
        {
            var indicador = new IndicadorDividaAtivaAdmAReceber();

            var processos = repository.ObterProcessosQueAguardandoProcessamento().ToList();

            if (!processos.Any())
            {
                indicador.AdicionarMensagem("Não foram encontrados dividas para serem processadas!",ETipoMensagem.INFORMATIVO);
                return indicador;
            }

            foreach (var processo in processos)
            {
                var divia = dividaAtivaRepository.ObterPorID(processo.DividaAtivaID);

                if(divia == null) continue;

                var memoria = memoriaCalculoService.GerarMemoriaCalculoParaRecuperacaoDeCredito(divia, usuarioLogado);
                if(!memoria.EhValido) continue;

                processo.InformarValores(divia,memoria);

                repository.Atualizar(processo);
            }

            return indicador;
        }
    }
}
