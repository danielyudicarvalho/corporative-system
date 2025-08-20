namespace Application.Logic.Art.Tos.DePara
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Art.Tos;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Art.Tos;
    using global::AutoMapper;
    using Interfaces.Modules.Art.Tos.DePara;
    using System.Collections.Generic;
    using ViewModel.Art.TOS.DePara;

    public class ConsultaDeParaTOSApplication : BasePaginacaoSqlQueryApplication<ConsultaDeParaTOSViewModel, TipoObraServicoArt>, IConsultaDeParaTOSApplication
    {
        private readonly ITipoObraServicoArtRepository _repository;

        public ConsultaDeParaTOSApplication(ITipoObraServicoArtRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaDeParaTOSViewModel ConsultarPaginacao(ConsultaDeParaTOSViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoSql(viewModel, "tos.TipoObraServicoArtID", _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.TiposObraServicoArts = Mapper.Map<IEnumerable<ResultadoConsultaDeParaTOSViewModel>>(_repository.ObterPaginacaoComSql(SelectComParametrosDaConsulta(), "tos.TipoObraServicoArtID DESC", viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaDeParaTOSViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            SqlQuery.Append($@"FROM dbo.TipoObraServicoArt tos 
                    JOIN dbo.GrupoArt grupo ON grupo.GrupoArtID = tos.GrupoArtID                    
                    LEFT JOIN dbo.TipoObraServicoArt novatos ON novatos.TipoObraServicoArtID = tos.NovoTipoObraServicoArtID
                    LEFT JOIN dbo.GrupoArt gruponovatos ON gruponovatos.GrupoArtID = novatos.GrupoArtID
                    LEFT JOIN dbo.AtividadeTecnicaArt atvArt ON  atvArt.TipoObraServicoArtID = tos.TipoObraServicoArtID
                    LEFT JOIN dbo.AtividadeTecnicaArt atvArtComplemento ON  atvArtComplemento.TipoObraServicoComplementoArtID = tos.TipoObraServicoArtID
                    LEFT JOIN dbo.TipoObraServicoArt filhos ON filhos.TipoObraServicoArtPaiID = tos.TipoObraServicoArtID
                    WHERE tos.SituacaoValorID = {(int)ESituacaoTipoObraServicoArt.ATIVO} AND filhos.TipoObraServicoArtID IS NULL");

            if (viewModel.EstaoEmUsoNasARTs.HasValue)
            {
                SqlQuery.Append(viewModel.EstaoEmUsoNasARTs == EBoleano.NÃO
                    ? " AND atvArt.AtividadeTecnicaArtID IS NULL AND atvArtComplemento.AtividadeTecnicaArtID IS NULL"
                    : " AND (atvArt.AtividadeTecnicaArtID IS NOT NULL OR atvArtComplemento.AtividadeTecnicaArtID IS NOT NULL) ");
            }

            if (viewModel.NovoGrupoPaiID.HasValue || viewModel.NovoGrupoID.HasValue || viewModel.NovoTipoObraServicoArtID.HasValue)
            {
                if (viewModel.NovoTipoObraServicoArtID.HasValue)
                    SqlQuery.Append($" AND tos.NovoTipoObraServicoArtID = {viewModel.NovoTipoObraServicoArtID}");
                else if (viewModel.NovoGrupoID.HasValue)
                    SqlQuery.Append($" AND gruponovatos.GrupoArtID = {viewModel.NovoGrupoID}");
                else
                    SqlQuery.Append($" AND gruponovatos.GrupoArtPaiID = {viewModel.NovoGrupoPaiID}");
            }
            else
            {
                if (viewModel.FoiRealizadoDexPara.HasValue)
                    SqlQuery.Append($" AND tos.NovoTipoObraServicoArtID IS {(viewModel.FoiRealizadoDexPara == EBoleano.NÃO ? string.Empty : "NOT")} NULL");
                if (viewModel.FoiRealizadoDexPara == EBoleano.NÃO && viewModel.JaPossuiuDexPara.HasValue)
                    SqlQuery.Append($" AND {(viewModel.JaPossuiuDexPara == EBoleano.SIM ? $"tos.TipoObraServicoArtID IN (SELECT historico.TipoObraServicoArtID FROM dbo.TipoObraServicoArtHistorico historico WHERE historico.AcaoValorID = {(int)EAcaoTOS.Novo_De_x_Para})" : $"tos.TipoObraServicoArtID NOT IN (SELECT historico.TipoObraServicoArtID FROM dbo.TipoObraServicoArtHistorico historico WHERE historico.AcaoValorID IN ({(int)EAcaoTOS.Novo_De_x_Para}, {(int)EAcaoTOS.Cancelamento_De_x_Para}))")}");
            }

            if (!viewModel.GrupoPaiID.HasValue && !viewModel.GrupoID.HasValue && !viewModel.TipoObraServicoArtID.HasValue) return;

            if (viewModel.TipoObraServicoArtID.HasValue)
                SqlQuery.Append($" AND tos.TipoObraServicoArtID = {viewModel.TipoObraServicoArtID}");
            else if (viewModel.GrupoID.HasValue)
                SqlQuery.Append($" AND grupo.GrupoArtID = {viewModel.GrupoID}");
            else
                SqlQuery.Append($" AND grupo.GrupoArtPaiID = {viewModel.GrupoPaiID}");
        }

        protected override string ColunasSelecionadas()
        {
            return @"            tos.AreaID ,
                                 tos.CodigoCONFEA ,
                                 tos.CONFEAID ,
                                 tos.DataAtualizacao ,
                                 tos.DataCadastro ,
                                 tos.Descricao ,
                                 tos.GrupoArtID ,
                                 tos.NovoTipoObraServicoArtID ,
                                 tos.NumeroDecisao ,
                                 tos.SituacaoValorID ,
                                 tos.TipoObraServicoArtID ,
                                 tos.TipoObraServicoArtPaiID ,
                                 tos.UsuarioAtualizacaoID ,
                                 tos.UsuarioCadastroID ";
        }

        protected override  string SelectComParametrosDaConsulta()
        {
            var sqlSelect = $@" SELECT {ColunasSelecionadas()} {SqlQuery} GROUP BY {ColunasSelecionadas()}";

            return sqlSelect;
        }
    }
}