namespace Application.Logic.DividaAtiva.Administrativa
{
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using global::AutoMapper;
    using ViewModel.DividaAtiva.Administrativa;
    using ViewModel.DividaAtiva.Administrativa.Cobranca;
    using ViewModel.DividaAtiva.Visualizar;

    public partial class DividaAtivaAdmApplication
    {
        public GerarCDADividaAtivaAdmViewModel CarregarMemoriaDeCalculoGeracaoCDADividaAtiva(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _certidaoDividaAtivaAdmService.CarregarMemoriaDeCalculoGeracao(dividaAtivaID, usuarioLogado);

            var viewModel = Mapper.Map<GerarCDADividaAtivaAdmViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public GerarCDADividaAtivaAdmViewModel GerarCDA(GerarCDADividaAtivaAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _certidaoDividaAtivaAdmService.Gerar(viewModel.DividaAtivaID, viewModel.UsuarioAssinaturaID ?? 0, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarDividaAtivaViewModel PodeInformarAnexoCDA(int dividaAtivaID)
        {
            Entidade = _certidaoDividaAtivaAdmService.PodeInformarAnexo(dividaAtivaID);

            var viewModel = Mapper.Map<VisualizarDividaAtivaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public AnexoCobrancaDividaAtivaViewModel InformarAnexoCDA(AnexoCobrancaDividaAtivaViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            Entidade = _certidaoDividaAtivaAdmService.InformarAnexo(viewModel.DividaAtivaID, Mapper.Map<Anexo>(viewModel.Anexo), nomeDoBancoArquivoAtivo, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public void CancelarCDA(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _certidaoDividaAtivaAdmService.Cancelar(dividaAtivaID, usuarioLogado);
        }

        public EmissorDeRelatorio EmitirRelatorioCDA(int dividaAtivaID)
        {
            var relatorio = new EmissorDeRelatorio
            {
                Formato = EFormatoImpressao.PDF,
                Arquivo = "DividaAtiva/Administrativa/CertidaoDividaAtiva"
            };

            relatorio.AdicionarParametro("DividaAtivaID", dividaAtivaID.ToString());
            return relatorio;
        }
    }
}