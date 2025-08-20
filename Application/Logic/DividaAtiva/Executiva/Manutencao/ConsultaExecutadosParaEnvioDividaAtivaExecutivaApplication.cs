namespace Application.Logic.DividaAtiva.Executiva.Manutencao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::AutoMapper;
    using Interfaces.Modules.DividaAtiva.Executiva.Manutencao;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Cadastro.Pessoa;
    using ViewModel.DividaAtiva.Executiva;
    using ViewModel.DividaAtiva.Executiva.Envio;

    public class ConsultaExecutadosParaEnvioDividaAtivaExecutivaApplication : BasePaginacaoPredicadoApplication<ConsultaExecutadoEnviarProcessoExecucaoFiscalViewModel, Pessoa>, IConsultaExecutadosParaEnvioDividaAtivaExecutivaApplication
    {
        private readonly IDividaAtivaRepository _repository;
        private readonly IPessoaRepository _pessoaRepository;

        public ConsultaExecutadosParaEnvioDividaAtivaExecutivaApplication(IDividaAtivaRepository dividaAtivaRepository, IPessoaRepository pessoaRepository)
        {
            _repository = dividaAtivaRepository;
            _pessoaRepository = pessoaRepository;
        }

        public new ConsultaExecutadoEnviarProcessoExecucaoFiscalViewModel ConsultarPaginacao(ConsultaExecutadoEnviarProcessoExecucaoFiscalViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _pessoaRepository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Executados = Mapper.Map<List<PessoaViewModel>>(_pessoaRepository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, r => r.PessoaID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        public EnviarProcessoExecucaoFiscalViewModel ObterParaEnviarProcessoParaExecucaoFiscal(int pessoaID)
        {
            var viewModel = new EnviarProcessoExecucaoFiscalViewModel
            {
                Executado = Mapper.Map<PessoaViewModel>(_pessoaRepository.ObterPorID(pessoaID))
            };
            viewModel.Processos = Mapper.Map<List<ResultadoConsultaDividaAtivaCDAGeradaViewModel>>(_repository.ObterComSituacaoCDAGeradaPorCpfCnpj(viewModel.Executado?.CpfCnpj));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaExecutadoEnviarProcessoExecucaoFiscalViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            if (viewModel == null) return;

            Predicado = Predicado.And(x => x.ProcessosAdmInteressado.Any(i => i.SituacaoValorID == ESituacao.ATIVO && i.ProcessoAdministrativo.DividasAtiva.Any(d => d.SituacaoValorID == ESituacaoDividaAtiva.CDA_GERADA)));

            viewModel.CpfCnpj = viewModel.CpfCnpj.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpj))
                Predicado = Predicado.And(x => x.CpfCnpj.Equals(viewModel.CpfCnpj));

            if (viewModel.TipoProcessoValorID.HasValue)
                Predicado = Predicado.And(x => x.ProcessosAdmInteressado.Any(i => i.SituacaoValorID == ESituacao.ATIVO && i.ProcessoAdministrativo.DividasAtiva.Any(d => d.TipoProcessoValorID == viewModel.TipoProcessoValorID)));
        }
    }
}