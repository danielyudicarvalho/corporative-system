namespace Application.Logic.Diaria.Solicitacao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using global::AutoMapper;
    using Interfaces.Modules.Diaria.Solicitacao;
    using System.Collections.Generic;
    using ViewModel.Diaria.Solicitacao.Aprovacao.Manutencao;

    public class ConsultaDiariaAprovacaoApplication : BasePaginacaoSqlQueryApplication<ConsultaDiariaAprovacaoViewModel, DiariaSolicitacao>, IConsultaDiariaAprovacaoApplication
    {
        private readonly IDiariaSolicitacaoRepository _repository;

        public ConsultaDiariaAprovacaoApplication(IDiariaSolicitacaoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaDiariaAprovacaoViewModel ConsultarPaginacao(ConsultaDiariaAprovacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoSql(viewModel, "diaria.DiariaSolicitacaoID", _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Solicitacoes = Mapper.Map<List<ResultadoConsultaDiariaAprovacaoViewModel>>(_repository.ObterPaginacaoComSql(SelectComParametrosDaConsulta(), "diaria.DiariaSolicitacaoID ASC", viewModel.InicioPesquisa, viewModel.QtdItens));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaDiariaAprovacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            SqlQuery.Append($@" FROM dbo.DiariaAlcadaAprovacaoAprovador aprovador
                JOIN dbo.DiariaAlcadaAprovacao alcada ON alcada.DiariaAlcadaAprovacaoID = aprovador.DiariaAlcadaAprovacaoID
                JOIN dbo.DiariaSolicitacao diaria ON diaria.DiariaAlcadaAprovacaoID = alcada.DiariaAlcadaAprovacaoID
	            JOIN dbo.Pessoa pessoa ON pessoa.PessoaID = diaria.PessoaFisicaID
                JOIN dbo.Protocolo protocolo ON protocolo.ProtocoloID = diaria.ProtocoloID
            WHERE aprovador.SituacaoValorID = {(int)ESituacaoDiariaAlcadaAprovacaoAprovador.ATIVO}
                AND aprovador.Ordem = diaria.OrdemAprovadorAtual
                AND diaria.SituacaoValorID = {(int)ESituacaoDiariaSolicitacao.AGUARDANDO_APROVAÇÃO}
                AND EXISTS (SELECT * FROM dbo.PessoaArea pessoaarea WHERE pessoaarea.PessoaID = {usuarioLogado.PessoaID} AND pessoaarea.DataFinal IS NULL AND pessoaarea.CargoID = aprovador.CargoID AND pessoaarea.AreaID = aprovador.AreaID)");

            viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
                SqlQuery.Append($" AND protocolo.NumeroProtocolo = {viewModel.NumeroProtocolo}");

            viewModel.CPFBeneficiario = viewModel.CPFBeneficiario.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CPFBeneficiario))
                SqlQuery.Append($" AND pessoa.CpfCnpj = '{viewModel.CPFBeneficiario}'");

            if (!string.IsNullOrWhiteSpace(viewModel.NomeBeneficiario))
                SqlQuery.Append($" AND (pessoa.Nome LIKE '%{viewModel.NomeBeneficiario}%' OR diaria.Nome LIKE '%{viewModel.NomeBeneficiario}%')");

            if (viewModel.TipoBeneficiarioValorID.HasValue)
                SqlQuery.Append($" AND diaria.TipoBeneficiarioValorID = {(int)viewModel.TipoBeneficiarioValorID}");

            if (viewModel.TipoParticipacaoValorID.HasValue)
                SqlQuery.Append($" AND diaria.TipoParticipacaoValorID = {(int)viewModel.TipoParticipacaoValorID}");
        }

        protected override string ColunasSelecionadas()
        {
            throw new System.NotImplementedException();
        }

        protected override string SelectComParametrosDaConsulta()
        {
            var sqlSelect = $@"SELECT DISTINCT diaria.* {SqlQuery}";
            return sqlSelect;
        }
    }
}