namespace Application.Logic.Diaria.DevolucaoValor
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using Domain.Logic.Entities.Diaria.SolicitacaoDevolucao;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using Domain.Logic.Interfaces.Service.Modules.Diaria;
    using global::AutoMapper;
    using Interfaces.Modules.Diaria.DevolucaoValor;
    using System;
    using ViewModel.Diaria.DevolucaoValor;
    using ViewModel.Diaria.Solicitacao.Visualizar;
    using static System.DateTime;

    public class DiariaDevolucaoValorApplication : BaseApplication<DiariaSolicitacao>, IDiariaDevolucaoValorApplication
    {
        private readonly IDiariaDevolucaoSolicitacaoService _service;
        private readonly IFeriadoRepository _feriadoRepository;

        public DiariaDevolucaoValorApplication(IDiariaDevolucaoSolicitacaoService service, IFeriadoRepository feriadoRepository)
        {
            _service = service;
            _feriadoRepository = feriadoRepository;
        }

        public SolicitarDevolucaoValorDiariaViewModel ObterParaSolicitarDevolucaoValor(Guid codigo)
        {
            Entidade = _service.ObterParaSolicitarDevolucaoValor(codigo);

            var viewModel = Mapper.Map<SolicitarDevolucaoValorDiariaViewModel>(Entidade);
            viewModel.Codigo = codigo;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());

            if (!viewModel.EhValido) return viewModel;

            var qtdDiasUteis = 5;
            var dia = Today;
            while (qtdDiasUteis > 0)
            {
                if (!_feriadoRepository.EhDiaUtil(dia))
                {
                    dia = dia.AddDays(1);
                    continue;
                }

                qtdDiasUteis--;
                if (qtdDiasUteis > 0) dia = dia.AddDays(1);
            }

            viewModel.PrazoDevolucao = dia;
            return viewModel;
        }

        public SolicitarDevolucaoValorDiariaViewModel SolicitarDevolucaoValor(SolicitarDevolucaoValorDiariaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.SolicitarDevolucaoValor(viewModel.Codigo, Mapper.Map<DiariaDevolucaoValor>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarDiariaSolicitacaoViewModel CancelarSolicitacaoDevolucaoValor(Guid codigo, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.CancelarSolicitacaoDevolucaoValor(codigo, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarDiariaSolicitacaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public RealizarDevolucaoValorDiariaViewModel ObterParaRealizarDevolucaoValor(Guid codigo)
        {
            Entidade = _service.ObterParaRealizarDevolucaoValor(codigo);

            var viewModel = Mapper.Map<RealizarDevolucaoValorDiariaViewModel>(Entidade);
            viewModel.Codigo = codigo;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public RealizarDevolucaoValorDiariaViewModel RealizarDevolucaoValor(RealizarDevolucaoValorDiariaViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.RealizarDevolucaoValor(viewModel.Codigo, Mapper.Map<DiariaDevolucaoValorItem>(viewModel), nomeDoBancoArquivoAtivo, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public RejeitarDevolucaoValorDiariaViewModel RejeitarDevolucaoValor(RejeitarDevolucaoValorDiariaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Rejeitar(viewModel.Id, Mapper.Map<DiariaDevolucaoValorItem>(viewModel), usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;

        }

        public VisualizarDiariaSolicitacaoViewModel DeferirDevolucaoValor(Guid id, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Deferir(id, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarDiariaSolicitacaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }
    }
}