namespace Application.Logic.Diaria.Reembolso
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.Reembolso;
    using global::AutoMapper;
    using System.Collections.Generic;
    using ViewModel.Diaria.Solicitacao.Autorizacao;

    public partial class DiariaReembolsoApplication
    {
        public IndeferirDiariaReembolsoViewModel Indeferir(IndeferirDiariaReembolsoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var reembolso = _service.Indeferir(Mapper.Map<DiariaReembolso>(viewModel), usuarioLogado);

            viewModel.EhValido = reembolso.EhValido;
            viewModel.AdicionarMensagens(reembolso.ObterMensagens());
            return viewModel;
        }

        public AutorizacaoDiariaSolicitacaoViewModel Autorizar(AutorizacaoDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var reembolso = _service.Autorizar(Mapper.Map<List<DiariaReembolso>>(viewModel.ReembolsosSelecionados), usuarioLogado);

            viewModel.EhValido = reembolso.EhValido;
            viewModel.AdicionarMensagens(reembolso.ObterMensagens());
            return viewModel;
        }
    }
}