namespace Application.Logic.RecuperacaoCredito
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Poco.RecuperacaoCredito;
    using Domain.Logic.Entities.RecuperacaoCredito;
    using global::AutoMapper;
    using System.Collections.Generic;
    using ViewModel.RecuperacaoCredito.Passo2;

    public partial class RecuperacaoCreditoApplication
    {
        public RecuperacaoCreditoPasso2ViewModel ObterParaInformarDadosDivida(int recuperacaoCreditoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _dividaRecuperacaoCreditoService.ObterParaInformarDadosDivida(recuperacaoCreditoID, usuarioLogado);

            var viewModel = Mapper.Map<RecuperacaoCreditoPasso2ViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public RecuperacaoCreditoPasso2ViewModel AdicionarDividaAtiva(RecuperacaoCreditoDividaAtivaPasso2ViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _dividaRecuperacaoCreditoService.AdicionarDividaAtiva(Mapper.Map<RecuperacaoCreditoDividaAtiva>(viewModel), usuarioLogado);

            var viewModelRecuperacaoCreditoPasso2 = Mapper.Map<RecuperacaoCreditoPasso2ViewModel>(Entidade);
            viewModelRecuperacaoCreditoPasso2.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModelRecuperacaoCreditoPasso2;
        }

        public RecuperacaoCreditoPasso2ViewModel ExcluirDividaAtiva(int recuperacaoCreditoID, int recuperacaoCreditoDividaAtivaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _dividaRecuperacaoCreditoService.ExcluirDividaAtiva(recuperacaoCreditoID, recuperacaoCreditoDividaAtivaID, usuarioLogado);

            var viewModel = Mapper.Map<RecuperacaoCreditoPasso2ViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public RecuperacaoCreditoPasso2ViewModel SalvarDadosPasso2(RecuperacaoCreditoPasso2ViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = viewModel.ComTermoConfissao ?
                _dividaRecuperacaoCreditoService.SalvarDadosPasso2TermoConfissao(Mapper.Map<RecuperacaoCredito>(viewModel), usuarioLogado) :
                _dividaRecuperacaoCreditoService.SalvarDadosPasso2(Mapper.Map<RecuperacaoCredito>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.DividasAtivas = Mapper.Map<List<RecuperacaoCreditoDividaAtivaPasso2ViewModel>>(Entidade.DividasAtivasValidas);
            viewModel.Anuidades = Mapper.Map<List<RecuperacaoCreditoAnuidadePasso2ViewModel>>(Entidade.AnuidadesAtivas);
            return viewModel;
        }

        public RecuperacaoCreditoParcelaTermoPasso2ViewModel ObterValoresParcelaTermoConfissao(RecuperacaoCreditoParcelaTermoPasso2ViewModel viewModel)
        {
            var recuperacaoCreditoParcelaTermo = _dividaRecuperacaoCreditoService.ObterValoresParcelaTermoConfissao(Mapper.Map<CalcularValoresParcelaTermoRecuperacaoCredito>(viewModel));

            viewModel.EhValido = recuperacaoCreditoParcelaTermo.EhValido;
            viewModel.AdicionarMensagens(recuperacaoCreditoParcelaTermo.ObterMensagens());
            if (!viewModel.EhValido) return viewModel;

            viewModel.ValorAtualDevido = recuperacaoCreditoParcelaTermo.ValorAtualDevido;
            viewModel.ValorJurosMora = recuperacaoCreditoParcelaTermo.ValorJurosMora;
            viewModel.ValorINPC = recuperacaoCreditoParcelaTermo.ValorINPC;
            return viewModel;
        }
    }
}