namespace Application.Logic.DividaAtiva.Administrativa
{
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.DividaAtiva;
    using global::AutoMapper;
    using ViewModel.DividaAtiva.Administrativa.Cobranca;

    public partial class DividaAtivaAdmApplication
    {
        public GerarCartaCobrancaDividaAtivaViewModel ObterParaGerarCartaCobranca(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _gerarCartaCobrancaService.ObterParaGerarCartaCobranca(dividaAtivaID);

            var viewModel = Mapper.Map<GerarCartaCobrancaDividaAtivaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            if (!viewModel.EhValido) return viewModel;

            viewModel.MemoriaCalculo = ObterMemoriaCalculoValorAtualizadoCobranca(dividaAtivaID, usuarioLogado);
            if (viewModel.MemoriaCalculo.EhValido) return viewModel;

            viewModel.EhValido = false;
            viewModel.AdicionarMensagens(viewModel.MemoriaCalculo.ObterMensagens());
            return viewModel;
        }

        public void GerarCartaCobranca(GerarCartaCobrancaDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _gerarCartaCobrancaService.Gerar(viewModel.DividaAtivaID, Mapper.Map<DividaAtivaCartaCobranca>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
        }

        public AnexoCobrancaDividaAtivaViewModel InformarAnexoECriarVinculoDePostagemCartaCobranca(AnexoCobrancaDividaAtivaViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = _gerarCartaCobrancaService.InformarAnexoECriarVinculoDePostagem(viewModel.DividaAtivaID, Mapper.Map<Anexo>(viewModel.Anexo), nomeBanco, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public void CancelarCartaCobranca(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.CancelarCartaCobranca(dividaAtivaID, usuarioLogado);
        }

        public EmissorDeRelatorio EmitirRelatorioCartaDeCobranca(int dividaAtivaID)
        {
            var relatorio = new EmissorDeRelatorio
            {
                Formato = EFormatoImpressao.PDF,
                Arquivo = "DividaAtiva/Administrativa/CartaCobranca"
            };

            relatorio.AdicionarParametro("DividaAtivaID", dividaAtivaID.ToString());

            return relatorio;
        }
    }
}