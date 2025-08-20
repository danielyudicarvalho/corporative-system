namespace Application.Logic.GestaoDocumento
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.GestaoDocumento;
    using global::AutoMapper;
    using System;
    using ViewModel.GestaoDocumento;

    public partial class GeDocApplication
    {
        public AtualizarOuRevisarGeDocViewModel ObterParaAtualizar(Guid codigo)
        {
            Entidade = _service.ObterParaAtualizar(codigo);

            var viewModel = Mapper.Map<AtualizarOuRevisarGeDocViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public AtualizarOuRevisarGeDocViewModel Atualizar(AtualizarOuRevisarGeDocViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Atualizar(Mapper.Map<GeDoc>(viewModel), nomeDoBancoArquivoAtivo, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.Codigo = viewModel.EhValido ? Entidade.DocumentoSubstituto.Id : viewModel.Codigo;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}