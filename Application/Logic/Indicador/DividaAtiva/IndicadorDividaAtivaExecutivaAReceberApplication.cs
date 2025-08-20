namespace Application.Logic.Indicador.DividaAtiva
{
    using Architecture;
    using Application.Interfaces.Modules.Indicador.DividaAtiva;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Indicador.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.Indicador.DividaAtiva;

    public class IndicadorDividaAtivaExecutivaAReceberApplication : BaseApplication<IndicadorDividaAtivaExecutivaAReceber>, IIndicadorDividaAtivaExecutivaAReceberApplication
    {
        private readonly IIndicadorDividaAtivaExecutivaAReceberService service;

        public IndicadorDividaAtivaExecutivaAReceberApplication(IIndicadorDividaAtivaExecutivaAReceberService service)
        {
            this.service = service;
        }

        public string Processar(UsuarioLogado usuario)
        {
            Entidade = service.Processar(usuario);

            return Entidade.ObterMensagensPorExtenso();
        }
    }
}
