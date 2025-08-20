namespace Application.Logic.GestaoDocumento
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.GestaoDocumento;
    using global::AutoMapper;
    using System;
    using ViewModel.GestaoDocumento.Passo.NivelAcesso;

    public partial class GeDocApplication
    {
        public Passo2NivelAcessoGeDocViewModel ObterParaInformarNivelAcesso(Guid codigo)
        {
            Entidade = _service.ObterParaAlterar(codigo);

            var viewModel = Mapper.Map<Passo2NivelAcessoGeDocViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public Passo2NivelAcessoGeDocViewModel InformarNivelAcesso(Passo2NivelAcessoGeDocViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarNivelAcesso(Mapper.Map<GeDoc>(viewModel), usuarioLogado);

            viewModel = Mapper.Map<Passo2NivelAcessoGeDocViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public Passo2NivelAcessoGeDocViewModel AdicionarNivelAcesso(AdicionarNivelAcessoGeDocViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AdicionarNivelAcesso(viewModel.Codigo, viewModel.GrupoPerfilValorID ?? 0, viewModel.PerfisSelecionados, usuarioLogado);

            var viewModelPasso2 = Mapper.Map<Passo2NivelAcessoGeDocViewModel>(Entidade);
            viewModelPasso2.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModelPasso2;
        }

        public Passo2NivelAcessoGeDocViewModel MarcarNivelAcessoParaSerCancelado(AdicionarNivelAcessoGeDocViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.MarcarNivelAcessoParaSerCancelado(viewModel.Codigo, viewModel.GrupoPerfilValorID ?? 0, viewModel.PerfilID, usuarioLogado);

            var viewModelPasso2 = Mapper.Map<Passo2NivelAcessoGeDocViewModel>(Entidade);
            viewModelPasso2.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModelPasso2;
        }

        public Passo2NivelAcessoGeDocViewModel ObterParaAlterarNivelAcesso(Guid codigo)
        {
            Entidade = _service.ObterParaAlterarNivelAcessoOuAlterarPalavraChave(codigo);

            var viewModel = Mapper.Map<Passo2NivelAcessoGeDocViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public Passo2NivelAcessoGeDocViewModel AlterarNivelAcesso(Passo2NivelAcessoGeDocViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AlterarNivelAcesso(Mapper.Map<GeDoc>(viewModel), usuarioLogado);

            viewModel = Mapper.Map<Passo2NivelAcessoGeDocViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}