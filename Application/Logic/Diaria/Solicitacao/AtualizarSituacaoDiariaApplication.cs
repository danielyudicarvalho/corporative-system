namespace Application.Logic.Diaria.Solicitacao
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using global::AutoMapper;
    using System;
    using ViewModel.Diaria.Solicitacao;
    using ViewModel.Diaria.Solicitacao.Visualizar;

    public partial class DiariaSolicitacaoApplication
    {
        public void AtualizarSituacao(Action<int, int> atualizacaoDiaria, Action<string> fimAtualizacaoDiaria, UsuarioLogado usuarioLogado)
        {
            _atualizarSituacaoService.Atualizar(atualizacaoDiaria, fimAtualizacaoDiaria, usuarioLogado);
        }

        public VisualizarDiariaSolicitacaoViewModel AlterarSituacao(AlterarSituacaoDiariaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AlterarSituacao(Mapper.Map<DiariaSolicitacao>(viewModel), usuarioLogado);

            var viewModelVisualizar = Mapper.Map<VisualizarDiariaSolicitacaoViewModel>(Entidade);
            viewModelVisualizar.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModelVisualizar;
        }
    }
}