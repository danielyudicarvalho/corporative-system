namespace Application.Logic.GestaoPessoal.Ramal
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Poco.GestaoPessoal;
    using Domain.Logic.Interfaces.Repository.Modules.GestaoPessoal;
    using global::AutoMapper;
    using Interfaces.Modules.GestaoPessoal.Ramal;
    using System.Collections.Generic;
    using ViewModel.GestaoPessoal.Ramal.Manutencao;

    public class ConsultaRamalGestaoPessoalApplication : BasePaginacaoSqlQueryApplication<ConsultaRamalGestaoPessoalViewModel, RamalGestaoPessoal>, IConsultaRamalGestaoPessoalApplication
    {
        private readonly IRamalGestaoPessoalRepository _repository;

        public ConsultaRamalGestaoPessoalApplication(IRamalGestaoPessoalRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaRamalGestaoPessoalViewModel ConsultarPaginacao(ConsultaRamalGestaoPessoalViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoSql(viewModel, "r.RamalGestaoPessoalID", _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Ramais = Mapper.Map<IEnumerable<ResultadoConsultaRamalGestaoPessoalViewModel>>(_repository.ObterPaginacaoComSql(SelectComParametrosDaConsulta(), "r.AreaPai, r.Area, r.NomeColaborador, r.Ramal ASC", viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaRamalGestaoPessoalViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var sqlAreaRamal = $@"SELECT area.AreaPaiID,
                                AreaPai = areapai.Sigla + ' - ' + areapai.Descricao,
                                area.AreaID,
                                Area = area.Sigla + ' - ' + area.Descricao,
                                NomeColaborador = pessoa.Nome,
                                arearamal.Ramal,
                                Email = LOWER(ISNULL(usuario.Email, pessoa.Email))
                      FROM      dbo.AreaRamal arearamal
                                JOIN dbo.Area area ON area.AreaID = arearamal.AreaID
                                LEFT JOIN dbo.PessoaArea arealotacao ON arealotacao.AreaID = area.AreaID
                                LEFT JOIN dbo.Pessoa pessoa ON pessoa.PessoaID = arealotacao.PessoaID
                                LEFT JOIN dbo.Colaborador colaborador ON colaborador.PessoaFisicaID = pessoa.PessoaID
                                
                                LEFT JOIN dbo.Area areapai ON areapai.AreaID = area.AreaPaiID
                                LEFT JOIN dbo.Usuario usuario ON usuario.PessoaID = pessoa.PessoaID
                      WHERE     arearamal.SituacaoValorID = {(int)ESituacaoAreaRamal.ATIVO}
                                AND (arealotacao.PessoaAreaID IS NULL OR arealotacao.DataFinal IS NULL )
                                AND (SELECT COUNT(arealotacao.PessoaID)
                                     FROM dbo.ColaboradorAreaLotacaoRamal colaboradorramal
                                          JOIN dbo.PessoaArea arealotacao ON arealotacao.PessoaAreaID = colaboradorramal.PessoaAreaID
                                     WHERE colaboradorramal.SituacaoValorID = {(int)ESituacaoColaboradorAreaLotacaoRamal.ATIVO}
                                     AND arealotacao.DataFinal IS NULL
                                     AND arealotacao.PessoaID = colaborador.PessoaFisicaID) = 0";
            var sqlColaboradorAreaLotacaoRamal = $@"SELECT area.AreaPaiID,
                                AreaPai = areapai.Sigla + ' - ' + areapai.Descricao,
                                area.AreaID,
                                Area = area.Sigla + ' - ' + area.Descricao,
                                NomeColaborador = pessoa.Nome,
                                colaboradorramal.Ramal,
                                LOWER(ISNULL(usuario.Email, pessoa.Email))
                      FROM      dbo.ColaboradorAreaLotacaoRamal colaboradorramal
                                JOIN dbo.PessoaArea arealotacao ON arealotacao.PessoaAreaID = colaboradorramal.PessoaAreaID
                                JOIN dbo.Area area ON area.AreaID = arealotacao.AreaID
                                LEFT JOIN dbo.Area areapai ON areapai.AreaID = area.AreaPaiID
                                JOIN dbo.Colaborador colaborador ON colaborador.PessoaFisicaID = arealotacao.PessoaID
                                JOIN dbo.Pessoa pessoa ON pessoa.PessoaID = colaborador.PessoaFisicaID
                                LEFT JOIN dbo.Usuario usuario ON usuario.PessoaID = pessoa.PessoaID
                      WHERE     colaboradorramal.SituacaoValorID = {(int)ESituacaoColaboradorAreaLotacaoRamal.ATIVO} AND arealotacao.DataFinal IS NULL ";

            SqlQuery.Append($@"FROM (SELECT RamalGestaoPessoalID = ROW_NUMBER() OVER ( ORDER BY r.AreaID, r.NomeColaborador ), * FROM ({sqlAreaRamal} UNION {sqlColaboradorAreaLotacaoRamal}) r) r WHERE r.RamalGestaoPessoalID > 0");

            if (viewModel.AreaPaiID.HasValue)
                SqlQuery.Append($" AND {viewModel.AreaPaiID} IN (r.AreaPaiID, r.AreaID)");

            if (viewModel.AreaID.HasValue)
                SqlQuery.Append($" AND r.AreaID = {viewModel.AreaID}");

            if (viewModel.Ramal.HasValue)
                SqlQuery.Append($" AND r.Ramal = {viewModel.Ramal}");

            if (!string.IsNullOrWhiteSpace(viewModel.Nome))
                SqlQuery.Append($" AND r.NomeColaborador LIKE '%{viewModel.Nome}%'");
        }

        protected override string ColunasSelecionadas()
        {
            throw new System.NotImplementedException();
        }

        protected override string SelectComParametrosDaConsulta()
        {
            var sqlSelect = $@"SELECT  r.RamalGestaoPessoalID, r.AreaPaiID, r.AreaPai, r.AreaID, r.Area, r.NomeColaborador, r.Ramal, r.Email {SqlQuery}";
            return sqlSelect;
        }
    }
}