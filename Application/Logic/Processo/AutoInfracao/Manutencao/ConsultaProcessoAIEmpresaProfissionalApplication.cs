namespace Application.Logic.Processo.AutoInfracao.Manutencao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.AutoInfracao.Manutencao;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Processo.AutoInfracao.Manutencao;

    public class ConsultaProcessoAIEmpresaProfissionalApplication : BasePaginacaoPredicadoApplication<ConsultaProcessoAutoInfracaoViewModel, ProcessoAutoInfracao>, IConsultaProcessoAIEmpresaProfissionalApplication
    {
        private readonly IProcessoAutoInfracaoRepository _repository;

        public ConsultaProcessoAIEmpresaProfissionalApplication(IProcessoAutoInfracaoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaProcessoAutoInfracaoViewModel ConsultarPaginacao(ConsultaProcessoAutoInfracaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.ProcessosAutoInfracao = Mapper.Map<List<ResultadoConsultaProcessoAutoInfracaoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.ProcessoAutoInfracaoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaProcessoAutoInfracaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            viewModel.CpfCnpjAutuado = usuarioLogado.EhEmpresaSistema ? usuarioLogado.CNPJ ?? usuarioLogado.CPF : usuarioLogado.CPF;
            Predicado = Predicado.And(x => x.ProcessoAdministrativo.Interessados.Any(i => i.CpfCnpj.Equals(viewModel.CpfCnpjAutuado) && i.SituacaoValorID == ESituacao.ATIVO));

            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
            {
                viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
                var soNumeros = viewModel.NumeroProtocolo.SoNumeros();
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.NumeroProtocolo.Equals(viewModel.NumeroProtocolo) || x.ProcessoAdministrativo.NumeroProtocolo.Equals(soNumeros));
            }

            if (viewModel.SituacaoProcesso.HasValue)
                Predicado = Predicado.And(x => x.SituacaoValorID == viewModel.SituacaoProcesso);

            if (viewModel.SituacaoPostagem.HasValue)
                Predicado = Predicado.And(x => x.ProcessoAIJulgamentoValido.Postagem.SituacaoPostagemValorID == viewModel.SituacaoPostagem);

            if (viewModel.DataInicial.HasValue)
                Predicado = Predicado.And(x => x.DataCadastro >= viewModel.DataInicial);

            if (viewModel.DataFinal.HasValue)
            {
                var data = viewModel.DataFinal.Value.AddDays(1);
                Predicado = Predicado.And(x => x.DataCadastro < data);
            }

            if (viewModel.IrregularidadeFiscalizadaID.HasValue)
                Predicado = Predicado.And(x => x.IrregularidadeFiscalizadaID == viewModel.IrregularidadeFiscalizadaID);
        }
    }
}