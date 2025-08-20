namespace Application.Logic.GestaoDocumento
{
    using Domain.Logic.Entities.Autenticacao;
    using global::AutoMapper;
    using System;
    using ViewModel.GestaoDocumento.Passo.PalavraChave;

    public partial class GeDocApplication
    {
        public Passo3PalavraChaveGeDocViewModel ObterParaInformarPalavraChave(Guid codigo)
        {
            Entidade = _service.ObterParaAlterar(codigo);

            var viewModel = Mapper.Map<Passo3PalavraChaveGeDocViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public Passo3PalavraChaveGeDocViewModel AdicionarPalavraChave(AdicionarPalavraChaveGeDocViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AdicionarPalavraChave(viewModel.Codigo, viewModel.GeDocPalavraChaveID, usuarioLogado);

            var viewModelPasso3 = Mapper.Map<Passo3PalavraChaveGeDocViewModel>(Entidade);
            viewModelPasso3.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModelPasso3;
        }

        public Passo3PalavraChaveGeDocViewModel MarcarPalavraChaveParaSerCancelada(AdicionarPalavraChaveGeDocViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.MarcarPalavraChaveParaSerCancelada(viewModel.Codigo, viewModel.GeDocPalavraChaveID, usuarioLogado);

            var viewModelPasso3 = Mapper.Map<Passo3PalavraChaveGeDocViewModel>(Entidade);
            viewModelPasso3.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModelPasso3;
        }

        public Passo3PalavraChaveGeDocViewModel InformarPalavraChave(Guid codigo, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarPalavraChave(codigo, usuarioLogado);

            var viewModel = Mapper.Map<Passo3PalavraChaveGeDocViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public Passo3PalavraChaveGeDocViewModel ObterParaAlterarPalavraChave(Guid codigo)
        {
            Entidade = _service.ObterParaAlterarNivelAcessoOuAlterarPalavraChave(codigo);

            var viewModel = Mapper.Map<Passo3PalavraChaveGeDocViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public Passo3PalavraChaveGeDocViewModel AlterarPalavraChave(Guid codigo, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AlterarPalavraChave(codigo, usuarioLogado);

            var viewModel = Mapper.Map<Passo3PalavraChaveGeDocViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}