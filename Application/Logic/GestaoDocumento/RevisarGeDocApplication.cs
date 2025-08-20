namespace Application.Logic.GestaoDocumento
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.GestaoDocumento;
    using global::AutoMapper;
    using System;
    using ViewModel.GestaoDocumento;

    public partial class GeDocApplication
    {
        public AtualizarOuRevisarGeDocViewModel ObterParaRevisar(Guid codigo)
        {
            Entidade = _service.ObterParaRevisar(codigo);

            var viewModel = Mapper.Map<AtualizarOuRevisarGeDocViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public AtualizarOuRevisarGeDocViewModel Revisar(AtualizarOuRevisarGeDocViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Revisar(Mapper.Map<GeDoc>(viewModel), nomeDoBancoArquivoAtivo, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}