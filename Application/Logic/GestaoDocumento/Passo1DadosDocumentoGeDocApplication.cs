namespace Application.Logic.GestaoDocumento
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.GestaoDocumento;
    using global::AutoMapper;
    using System;
    using ViewModel.GestaoDocumento.Passo;

    public partial class GeDocApplication
    {
        public Passo1DadosGeDocViewModel InformarDadosDocumento(Passo1DadosGeDocViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarDadosDocumento(Mapper.Map<GeDoc>(viewModel), nomeDoBancoArquivoAtivo, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.Codigo = Entidade.Id;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public Passo1DadosGeDocViewModel ObterParaAlterarDadosDocumento(Guid codigo)
        {
            Entidade = _service.ObterParaAlterar(codigo);

            var viewModel = Mapper.Map<Passo1DadosGeDocViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}