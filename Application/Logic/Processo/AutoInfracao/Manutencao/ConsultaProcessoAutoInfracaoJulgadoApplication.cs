namespace Application.Logic.Processo.AutoInfracao.Manutencao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.AutoInfracao.Manutencao;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Processo.AutoInfracao.Manutencao.Julgado;

    public class ConsultaProcessoAutoInfracaoJulgadoApplication : BasePaginacaoSqlQueryApplication<ConsultaProcessoAutoInfracaoJulgadoViewModel, ProcessoAutoInfracao>, IConsultaProcessoAutoInfracaoJulgadoApplication
    {
        private readonly IProcessoAutoInfracaoRepository _repository;

        public ConsultaProcessoAutoInfracaoJulgadoApplication(IProcessoAutoInfracaoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaProcessoAutoInfracaoJulgadoViewModel ConsultarPaginacao(ConsultaProcessoAutoInfracaoJulgadoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoSql(viewModel, "processoai.ProcessoAutoInfracaoID", _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Processos = Mapper.Map<IEnumerable<ResultadoConsultaProcessoAutoInfracaoJulgadoViewModel>>(_repository.ObterPaginacaoComSql(SelectComParametrosDaConsulta(), "processoai.ProcessoAutoInfracaoID DESC", viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        public List<Select2> ObterTodosOsMotivosPorSituacaoNulidadeSelect2(int? processoInstanciaID)
        {
            return _repository.ObterTodosOsMotivosPorSituacaoNulidade(processoInstanciaID).Select(x => new Select2(x.ProcessoMotivoID, x.Descricao)).ToList();
        }

        protected override void PrepararParametrosDaConsulta(ConsultaProcessoAutoInfracaoJulgadoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            SqlQuery.Append($@" FROM dbo.ProcessoAutoInfracao processoai
                JOIN dbo.ProcessoAdministrativo processoadm ON processoadm.ProcessoAdministrativoID = processoai.ProcessoAdministrativoID
                JOIN dbo.ProcessoAIJulgamento julgamento ON julgamento.ProcessoAutoInfracaoID = processoai.ProcessoAutoInfracaoID
            WHERE julgamento.SituacaoValorID = {(int)ESituacaoProcessoAIJulgamento.ATIVO} AND julgamento.DataDecisaoInstancia IS NOT NULL");

            if (viewModel == null || !viewModel.InformouAlgumaCampoParaPesquisa()) return;

            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
            {
                viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
                var soNumeros = viewModel.NumeroProtocolo.SoNumeros();
                SqlQuery.Append($" AND (processoadm.NumeroProtocolo = '{viewModel.NumeroProtocolo}' OR processoadm.NumeroProtocolo = '{soNumeros}')");
            }

            if (viewModel.NivelInstancia.HasValue && viewModel.ProcessoInstanciaID.HasValue)
                SqlQuery.Append($" AND julgamento.NivelInstanciaValorID = {(int)viewModel.NivelInstancia} AND julgamento.ProcessoAIInstanciaJulgadoraID = {viewModel.ProcessoInstanciaID}");
            else if (viewModel.NivelInstancia.HasValue)
                SqlQuery.Append($" AND julgamento.NivelInstanciaValorID = {(int)viewModel.NivelInstancia}");

            if (viewModel.SituacaoPenalidadeValorID.HasValue)
                SqlQuery.Append($" AND julgamento.SituacaoPenalidadeValorID = {(int)viewModel.SituacaoPenalidadeValorID}");

            if (viewModel.IrregularidadeFiscalizadaID.HasValue)
                SqlQuery.Append($" AND processoai.IrregularidadeFiscalizadaID = {viewModel.IrregularidadeFiscalizadaID}");

            if (viewModel.ProcessoMotivoID.HasValue)
                SqlQuery.Append($" AND julgamento.ProcessoMotivoID = {viewModel.ProcessoMotivoID}");

            if (viewModel.SituacaoValorID.HasValue)
                SqlQuery.Append($" AND processoai.SituacaoValorID = {(int)viewModel.SituacaoValorID}");

            if (viewModel.DataInicial.HasValue)
                SqlQuery.Append($" AND CONVERT(DATE, julgamento.DataDecisaoInstancia) >= '{viewModel.DataInicial.Value:yyyy-MM-dd}'");

            if (!viewModel.DataFinal.HasValue) return;

            var data = viewModel.DataFinal.Value.AddDays(1);
            SqlQuery.Append($" AND CONVERT(DATE, julgamento.DataDecisaoInstancia) < '{data:yyyy-MM-dd}'");
        }

        protected override string ColunasSelecionadas()
        {
            throw new System.NotImplementedException();
        }

        protected override string SelectComParametrosDaConsulta()
        {
            var sqlSelect = $@"SELECT DISTINCT processoai.* {SqlQuery}";
            return sqlSelect;
        }
    }
}