namespace Application.Logic.DividaAtiva.Administrativa
{
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using global::AutoMapper;
    using Application.ViewModel.DividaAtiva.Visualizar;
    using Application.ViewModel.DividaAtiva.Administrativa.Cobranca;
    using Application.ViewModel.DividaAtiva.Administrativa.Cobranca.TermoInscricao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.DividaAtiva;
    using Application.ViewModel.Cadastro.Componentes.Endereco;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    public partial class DividaAtivaAdmApplication
    {
        public GerarTermoInscricaoDividaAtivaViewModel ObterParaGerarTermoInscricao(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            Entidade = termoInscricaoService.ObterParaGerarTermo(dividaAtivaID);

            var viewModel = Mapper.Map<GerarTermoInscricaoDividaAtivaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            if (!viewModel.EhValido) return viewModel;

            if (Entidade.DividaAtivaCobrancaValida.TipoCobrancaValorID == ETipoCobrancaDividaAtiva.Notificação_de_Inscrição && Entidade.DividaAtivaCobrancaValida.NotificacaoInscricao?.EnderecoCorrespondencia?.PessoaID  == null) 
                viewModel.Enderecos.Add(Mapper.Map<VisualizarEnderecoViewModel>(Entidade.DividaAtivaCobrancaValida.NotificacaoInscricao.EnderecoCorrespondencia));
            
            viewModel.MemoriaCalculo = ObterMemoriaCalculoValorAtualizadoCobranca(dividaAtivaID, usuarioLogado);
            
            if (viewModel.MemoriaCalculo.EhValido) return viewModel;

            viewModel.AdicionarQuebrasDeRegra(viewModel.MemoriaCalculo.ObterMensagens());
            return viewModel;
        }

        public GerarTermoInscricaoDividaAtivaViewModel GerarTermoInscricao(GerarTermoInscricaoDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = termoInscricaoService.Gerar(viewModel.DividaAtivaID, Mapper.Map<DividaAtivaTermoInscricao>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());

            return viewModel;
        }

        public AnexoCobrancaDividaAtivaViewModel InformarAnexoTermoInscricao(AnexoCobrancaDividaAtivaViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = termoInscricaoService.InformarAnexo(viewModel.DividaAtivaID, Mapper.Map<Anexo>(viewModel.Anexo), nomeBanco, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EmissorDeRelatorio EmitirRelatorioTermoInscricao(int dividaAtivaID)
        {
            var relatorio = new EmissorDeRelatorio
            {
                Formato = EFormatoImpressao.PDF,
                Arquivo = "DividaAtiva/Administrativa/TermoInscricao"
            };

            relatorio.AdicionarParametro("DividaAtivaID", dividaAtivaID.ToString());

            return relatorio;
        }

        public VisualizarDividaAtivaViewModel CancelarTermoInscricao(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            Entidade = termoInscricaoService.CancelarTermo(dividaAtivaID,usuarioLogado);
            var viewModel = Mapper.Map<VisualizarDividaAtivaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());

            return viewModel;
        }
    }
}
