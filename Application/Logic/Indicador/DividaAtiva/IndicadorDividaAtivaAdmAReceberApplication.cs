namespace Application.Logic.Indicador.DividaAtiva
{
    using Architecture;
    using Application.Interfaces.Modules.Indicador.DividaAtiva;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Indicador.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.Indicador.DividaAtiva;
    public class IndicadorDividaAtivaAdmAReceberApplication : BaseApplication<IndicadorDividaAtivaAdmAReceber>, IIndicadorDividaAtivaAdmAReceberApplication
    {
        private readonly IIndicadorDividaAtivaAdmAReceberService service;

        public IndicadorDividaAtivaAdmAReceberApplication(IIndicadorDividaAtivaAdmAReceberService service)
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
