namespace Application.Logic.Processo.Atendimento.Manutencao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.Atendimento.Processo;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.Atendimento.Manutencao;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Administracao.Servico;
    using ViewModel.Processo.Atendimento.Manutencao;

    public class ConsultaProcessoAtendimentoApplication : BasePaginacaoSqlQueryApplication<ConsultaProcessoAtendimentoViewModel, Processo>, IConsultaProcessoAtendimentoApplication
    {
        private readonly IProcessoAtendimentoRepository _repository;
        private readonly ESituacaoAreaResponsavelProcessoAtendimento[] _situacoesNaoValidasAreaResponsavel = { ESituacaoAreaResponsavelProcessoAtendimento.TRAMITADO, ESituacaoAreaResponsavelProcessoAtendimento.SUBSTITUÍDO, ESituacaoAreaResponsavelProcessoAtendimento.EXCLUÍDO };
        private readonly IServicoRepository _servicoRepository;

        public ConsultaProcessoAtendimentoApplication(IProcessoAtendimentoRepository repository, IServicoRepository servicoRepository)
        {
            _repository = repository;
            _servicoRepository = servicoRepository;
        }

        public new ConsultaProcessoAtendimentoViewModel ConsultarPaginacao(ConsultaProcessoAtendimentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoSql(viewModel, "processo.ProcessoID", _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            if (viewModel.QtdItens > QuantidadePorPagina)
                viewModel.Processos = Mapper.Map<List<ResultadoConsultaProcessoAtendimentoViewModel>>(_repository.ObterPaginacaoComSql(SelectComParametrosDaConsulta(), "processo.DataCadastro, processo.ProcessoID DESC", viewModel.InicioPesquisa, QuantidadePorPagina));
            else
                viewModel.Processos = Mapper.Map<List<ResultadoConsultaProcessoAtendimentoViewModel>>(_repository.ObterComSql(SelectComParametrosDaConsulta()));

            return viewModel;
        }

        public IEnumerable<ServicoViewModel> ObterServicosUtilizados()
        {
            return Mapper.Map<IEnumerable<ServicoViewModel>>(_servicoRepository.ObterServicosNoProcessoAtendimento());
        }

        protected override void PrepararParametrosDaConsulta(ConsultaProcessoAtendimentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            SqlQuery.Append($@" FROM    dbo.Processo processo 
                    JOIN dbo.Solicitacao solicitacao ON solicitacao.SolicitacaoID = processo.ProcessoID
                    JOIN dbo.Pessoa pessoa ON pessoa.PessoaID = solicitacao.PessoaID
                    JOIN dbo.Protocolo protocolo ON protocolo.ProtocoloID = solicitacao.ProtocoloID
                    LEFT JOIN dbo.ProcessoPessoaFisica processopf ON processopf.ProcessoID = processo.ProcessoID
                    LEFT JOIN dbo.AreaResponsavelProcesso arearesp ON arearesp.ProcessoID = processo.ProcessoID
                    LEFT JOIN dbo.HistoricoRelato historicorelato ON historicorelato.AreaResponsavelProcessoID = arearesp.AreaResponsavelProcessoID
                    LEFT JOIN dbo.DiligenciaRelato diligenciarel ON diligenciarel.DiligenciaRelatoID = historicorelato.DiligenciaRelatoID
                    LEFT JOIN dbo.Relato relato ON relato.RelatoID = historicorelato.RelatoID
                    LEFT JOIN dbo.PessoaArea relator ON relator.PessoaAreaID = relato.PessoaAreaID
                    LEFT JOIN dbo.HistoricoRelato historicorelatoant ON historicorelatoant.HistoricoRelatoID = historicorelato.HistoricoRelatoAnteriorID
                    LEFT JOIN dbo.Relato relatoant ON relatoant.RelatoID = historicorelatoant.RelatoID
                    LEFT JOIN dbo.PessoaArea relatorant ON relatorant.PessoaAreaID = relatoant.PessoaAreaID
                    LEFT JOIN dbo.Usuario usuariocadastrohistoricorelatoant ON usuariocadastrohistoricorelatoant.UsuarioID = historicorelatoant.UsuarioCadastroID
                WHERE processo.SituacaoValorID != {(int)ESituacaoProcessoAtendimento.PRÉ_CADASTRO}");

            if (viewModel == null) return;

            if (viewModel.SituacaoValorID.HasValue)
                SqlQuery.Append($" AND processo.SituacaoValorID = {(int)viewModel.SituacaoValorID}");
            else if (string.IsNullOrWhiteSpace(viewModel.CpfCnpj.RemoveMascara()) && string.IsNullOrWhiteSpace(viewModel.NumeroProtocoloProcesso.RemoveMascara()) && string.IsNullOrWhiteSpace(viewModel.NomeSolicitante))
                SqlQuery.Append($" AND processo.SituacaoValorID IN ({(int)ESituacaoProcessoAtendimento.GERADO}, {(int)ESituacaoProcessoAtendimento.DISTRIBUÍDO}, {(int)ESituacaoProcessoAtendimento.FINALIZADO})");

            if (!usuarioLogado.EhFuncionarioDoCrea)
            {
                SqlQuery.Append(usuarioLogado.PessoaJuridicaID.HasValue ?
                    $" AND solicitacao.PessoaID IN ({usuarioLogado.PessoaID}, {usuarioLogado.PessoaJuridicaID})" :
                    $" AND solicitacao.PessoaID = {usuarioLogado.PessoaID}");
            }

            viewModel.CpfCnpj = viewModel.CpfCnpj.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.CpfCnpj))
                SqlQuery.Append($" AND pessoa.CpfCnpj = '{viewModel.CpfCnpj}'");

            if (!string.IsNullOrEmpty(viewModel.NomeSolicitante))
                SqlQuery.Append($" AND pessoa.Nome LIKE '%{viewModel.NomeSolicitante}%'");

            viewModel.NumeroProtocoloProcesso = viewModel.NumeroProtocoloProcesso.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.NumeroProtocoloProcesso))
                SqlQuery.Append($" AND protocolo.NumeroProtocolo = '{viewModel.NumeroProtocoloProcesso}'");

            if (viewModel.ServicoID.HasValue)
            {
                SqlQuery.Append($" AND solicitacao.ServicoID = {viewModel.ServicoID}");

                if (viewModel.ServicoID.Value == (int)EServicoPF.Registro && viewModel.EhSecai != null)
                    SqlQuery.Append($" AND processopf.EhSecai = {(int)viewModel.EhSecai}");
            }

            if (viewModel.ComRegistroAtestado.HasValue)
                SqlQuery.Append($" AND solicitacao.ComRegistroAtestado = {(int)viewModel.ComRegistroAtestado}");

            PrepararParametrosDaConsultaAtual(viewModel);
        }

        protected override string ColunasSelecionadas()
        {
            throw new System.NotImplementedException();
        }

        protected override string SelectComParametrosDaConsulta()
        {
            var sqlSelect = $"SELECT DISTINCT processo.ProcessoID, processo.SituacaoVotoValorID, processo.SituacaoValorID, processo.UFRegistroID, processo.NumeroRegistro, processo.UsuarioCadastroID, processo.DataCadastro, processo.UsuarioAtualizacaoID, processo.DataAtualizacao, processo.ProcessoAdministrativoID {SqlQuery}"; return sqlSelect;
        }

        private void PrepararParametrosDaConsultaAtual(ConsultaProcessoAtendimentoViewModel viewModel)
        {
            if (!viewModel.CamaraIDAtual.HasValue && !viewModel.PessoaIDUltimoRelato.HasValue && !viewModel.SituacaoHistoricoRelatoValorIDUltimoRelato.HasValue) return;

            SqlQuery.Append($" AND arearesp.SituacaoValorID NOT IN ({string.Join(",", _situacoesNaoValidasAreaResponsavel.Select(x => (int)x))})");
            SqlQuery.Append(" AND historicorelato.HistoricoRelatoProximoID IS NULL");

            if (viewModel.CamaraIDAtual.HasValue)
                SqlQuery.Append($" AND arearesp.AreaID = {(int)viewModel.CamaraIDAtual}");

            if (viewModel.ProfissionalSistemaConselheiroValidadorID.HasValue && viewModel.SituacaoHistoricoRelatoValorIDUltimoRelato == ESituacaoHistoricoRelatoConsulta.Aguardando_Validação)
                SqlQuery.Append($" AND historicorelato.ProfissionalSistemaConselheiroRelatorID = {(int)viewModel.ProfissionalSistemaConselheiroValidadorID}");

            var situacaoRelatoUltimoHistorico = new[]
            {
                ESituacaoHistoricoRelatoConsulta.Aguardando_Distribuição,
                ESituacaoHistoricoRelatoConsulta.Aguardando_Aprovação_Ad_Referendum,
                ESituacaoHistoricoRelatoConsulta.Aguardando_Aprovação_da_Câmara,
                ESituacaoHistoricoRelatoConsulta.Relato_Finalizado,
                ESituacaoHistoricoRelatoConsulta.Aguardando_Aprovação_de_Outras_Câmaras,
                ESituacaoHistoricoRelatoConsulta.Aguardando_Aprovação_do_Plenário,
                ESituacaoHistoricoRelatoConsulta.Aguardando_Resposta_Diligência,
                ESituacaoHistoricoRelatoConsulta.Aguardando_Relato,
                ESituacaoHistoricoRelatoConsulta.Relatando,
                ESituacaoHistoricoRelatoConsulta.Aguardando_Validação
            };

            if (viewModel.PessoaIDUltimoRelato.HasValue)
            {
                if (!viewModel.SituacaoHistoricoRelatoValorIDUltimoRelato.HasValue || situacaoRelatoUltimoHistorico.Contains(viewModel.SituacaoHistoricoRelatoValorIDUltimoRelato.Value))
                    SqlQuery.Append($" AND {(int)viewModel.PessoaIDUltimoRelato} IN (relator.PessoaID, relatorant.PessoaID)");
                else
                    SqlQuery.Append($" AND usuariocadastrohistoricorelatoant.PessoaID = {(int)viewModel.PessoaIDUltimoRelato}");
            }

            if (!viewModel.SituacaoHistoricoRelatoValorIDUltimoRelato.HasValue) return;

            SqlQuery.Append(situacaoRelatoUltimoHistorico.Contains(viewModel.SituacaoHistoricoRelatoValorIDUltimoRelato.Value) ?
                $" AND historicorelato.SituacaoValorID = {(int)viewModel.SituacaoHistoricoRelatoValorIDUltimoRelato}" +
                 " AND historicorelato.HistoricoRelatoID  = (select MAX(hr.HistoricoRelatoID) FROM dbo.HistoricoRelato hr WHERE hr.AreaResponsavelProcessoID = historicorelato.AreaResponsavelProcessoID AND hr.HistoricoRelatoProximoID IS NULL)" :
                $" AND historicorelatoant.SituacaoValorID = {(int)viewModel.SituacaoHistoricoRelatoValorIDUltimoRelato}");

            if (viewModel.AreaDiligenciaID.HasValue)
                SqlQuery.Append($" AND diligenciarel.AreaDiligenciaID = {viewModel.AreaDiligenciaID}");
        }
    }
}