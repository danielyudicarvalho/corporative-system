namespace Application.Logic.DividaAtiva.Administrativa
{
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using global::AutoMapper;
    using Application.ViewModel.DividaAtiva.Administrativa.Cobranca;
    using Application.ViewModel.DividaAtiva.Administrativa.Cobranca.Notificacao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.DividaAtiva;
    using Application.ViewModel.DividaAtiva.Visualizar;
    using System;

    public partial class DividaAtivaAdmApplication
    {
        public GerarNotificacaoInscricaoDividaAtivaViewModel ObterParaGerarNotificacaoInscricao(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            Entidade = notificacaoInscricaoService.ObterParaGerarNotificacaoInscricao(dividaAtivaID);

            var viewModel = Mapper.Map<GerarNotificacaoInscricaoDividaAtivaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            if (!viewModel.EhValido) return viewModel;

            viewModel.MemoriaCalculo = ObterMemoriaCalculoValorAtualizadoCobranca(dividaAtivaID, usuarioLogado);
            
            if (viewModel.MemoriaCalculo.EhValido) return viewModel;

            viewModel.AdicionarQuebrasDeRegra(viewModel.MemoriaCalculo.ObterMensagens());
            return viewModel;
        }

        public GerarNotificacaoInscricaoDividaAtivaViewModel GerarNotificacaoInscricao(GerarNotificacaoInscricaoDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = notificacaoInscricaoService.GerarNotificacaoInscricao(viewModel.DividaAtivaID, Mapper.Map<DividaAtivaNotificacaoInscricao>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());

            return viewModel;
        }

        public VisualizarDividaAtivaViewModel CancelarNotificacaoInscricao(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            Entidade = notificacaoInscricaoService.CancelarNotificacaoInscricao(dividaAtivaID, usuarioLogado);
            var viewModel = Mapper.Map<VisualizarDividaAtivaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public AnexoCobrancaDividaAtivaViewModel InformarAnexoECriarVinculoDePostagemNotificacaoInscricao(AnexoCobrancaDividaAtivaViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = notificacaoInscricaoService.InformarAnexoECriarVinculoDePostagem(viewModel.DividaAtivaID, Mapper.Map<Anexo>(viewModel.Anexo), nomeBanco, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EmissorDeRelatorio EmitirRelatorioNotificacaoInscricao(int dividaAtivaID)
        {
            var relatorio = new EmissorDeRelatorio
            {
                Formato = EFormatoImpressao.PDF,
                Arquivo = "DividaAtiva/Administrativa/Notificacao"
            };

            relatorio.AdicionarParametro("DividaAtivaID", dividaAtivaID.ToString());

            return relatorio;
        }
    }
}
