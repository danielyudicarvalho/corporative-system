namespace Application.Logic.GestaoDocumento
{
    using Domain.Logic.Entities.Autenticacao;
    using global::AutoMapper;
    using System;
    using System.Collections.Generic;
    using ViewModel.GestaoDocumento;
    using ViewModel.GestaoDocumento.Manutencao;

    public partial class GeDocApplication
    {
        public ConsultaGeDocViewModel AdicionarAcessoRapido(Guid codigo, ConsultaGeDocViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AdicionarAcessoRapido(codigo, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ConsultaGeDocViewModel CancelarAcessoRapido(Guid codigo, ConsultaGeDocViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.CancelarAcessoRapido(codigo, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public List<ProcedimentoOuManualAcessoRapidoViewModel> ObterDocumentosAcessoRapido(UsuarioLogado usuarioLogado)
        {
            return Mapper.Map<List<ProcedimentoOuManualAcessoRapidoViewModel>>(_repository.ObterDocumentosAcessoRapido(usuarioLogado));
        }
    }
}