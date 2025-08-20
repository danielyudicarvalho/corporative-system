namespace Application.Logic.DividaAtiva.TermoConfissao
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Poco.DividaAtiva;
    using global::AutoMapper;
    using System.Collections.Generic;
    using ViewModel.DividaAtiva.Administrativa.Manutencao;
    using ViewModel.DividaAtiva.TermoConfissao.Novo;

    public partial class DividaAtivaTermoConfissaoApplication
    {
        public List<ResultadoConsultaDividaAtivaAdministrativaViewModel> ObterProcessosPorID(List<int> idsProcesso)
        {
            return Mapper.Map<List<ResultadoConsultaDividaAtivaAdministrativaViewModel>>(dividaAtivaRepository.ObterPorIds(idsProcesso));
        }

        public List<ResultadoConsultaDividaAtivaAdministrativaViewModel> ObterProcessosPorDividaAtivaCobrancaExecucaoFiscalID(int dividaAtivaCobrancaExecucaoFiscalID)
        {
            return Mapper.Map<List<ResultadoConsultaDividaAtivaAdministrativaViewModel>>(dividaAtivaRepository.ObterProcessosPorDividaAtivaCobrancaExecucaoFiscalID(dividaAtivaCobrancaExecucaoFiscalID));
        }

        public DividaAtivaTermoConfissaoNovoViewModel ValidarProcessosParaGerarTermoConfissao(DividaAtivaTermoConfissaoNovoViewModel viewModel)
        {
            Entidade = service.ValidarProcessosParaGerarTermoConfissao(viewModel.IdsProcessos);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public DividaAtivaTermoConfissaoNovoViewModel ValidarProcessosParaGerarTermoConfissaoRecuperacaoCredito(DividaAtivaTermoConfissaoNovoViewModel viewModel)
        {
            Entidade = service.ValidarProcessosParaGerarTermoConfissaoRecuperacaoCredito(viewModel.IdsProcessos);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public DividaAtivaTermoConfissaoNovoViewModel Gerar(DividaAtivaTermoConfissaoNovoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Gerar(Mapper.Map<GerarDividaAtivaTermoConfissaoPoco>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            if (Entidade.EhValido)
                viewModel.TermoID = Entidade.DividaAtivaTermoConfissaoID;
            return viewModel;
        }

        public DividaAtivaTermoConfissaoNovoViewModel GerarRecuperacaoCredito(DividaAtivaTermoConfissaoNovoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.GerarRecuperacaoCredito(Mapper.Map<GerarDividaAtivaTermoConfissaoPoco>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            if (Entidade.EhValido)
                viewModel.TermoID = Entidade.DividaAtivaTermoConfissaoID;
            return viewModel;
        }

        public List<ResultadoConsultaDividaAtivaAdministrativaViewModel> ObterProcessosPorCpfCnpjOuNomeOuNumeroProcessoOuTipoProcesso(DividaAtivaTermoConfissaoNovoViewModel viewModel)
        {
            return Mapper.Map<List<ResultadoConsultaDividaAtivaAdministrativaViewModel>>(dividaAtivaRepository.ObterProcessosPorCpfCnpjOuNomeOuNumeroProcessoOuTipoProcessoParaGerarTermoConfissao(viewModel.NumeroProtocolo, viewModel.CpfCnpjInteressado, viewModel.NomeInteressado, viewModel.TipoProcessoValorID));
        }
    }
}