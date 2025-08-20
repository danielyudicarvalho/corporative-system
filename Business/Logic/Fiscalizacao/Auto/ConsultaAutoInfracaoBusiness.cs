namespace Business.Logic.Fiscalizacao.Auto
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using LinqKit;
    using Repository.Logic.Modules.Fiscalizacao.Auto;
    using Repository.Logic.Modules.IFiscalizacao.Auto;
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Linq.Expressions;
    using static System.DateTime;

    public class ConsultaAutoInfracaoBusiness : BaseBusiness<AutoInfracao>
    {
        private readonly IAutoInfracaoRepository _repository;
        private Expression<Func<AutoInfracao, bool>> _predicado;

        public ConsultaAutoInfracao Consulta { get; set; }

        public IQueryable<AutoInfracao> Autos { get; set; }

        public ConsultaAutoInfracaoBusiness()
        {
            _repository = new AutoInfracaoRepository();
        }

        public override void ConsultarPaginacao()
        {
            PrepararParametrosDaConsulta();

            QtdtItens = ContarPaginacao();
            QtdPaginas = QtdtItens > (int)ELimite.MAXIMO_POR_PAGINA ? QtdtItens / (int)ELimite.MAXIMO_POR_PAGINA : 0;

            if (QtdtItens % (int)ELimite.MAXIMO_POR_PAGINA > 0)
                QtdPaginas++;

            if (QtdtItens <= 0) return;

            var inicioPesquisa = PaginaAtual > 0 ? (PaginaAtual - 1) * (int)ELimite.MAXIMO_POR_PAGINA : 0;
            Autos = _repository.ObterUtlilizandoPredicadoPaginandoDecrescente(_predicado, r => r.AutoInfracaoID, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            _predicado = PredicateBuilder.New<AutoInfracao>();
            _predicado = c => true;

            if (Consulta == null) return;

            if (!UsuarioLogado.EhFuncionarioDoCrea)
                Consulta.CpfCnpj = UsuarioLogado.EhEmpresaSistema ? UsuarioLogado.CNPJ ?? UsuarioLogado.CPF : UsuarioLogado.CPF;

            Consulta.NumeroProtocolo = Consulta.NumeroProtocolo.RemoveMascara();
            if (!string.IsNullOrEmpty(Consulta.NumeroProtocolo))
                _predicado = _predicado.And(c => c.Protocolo.NumeroProtocolo == Consulta.NumeroProtocolo || c.Defesas.Any(d => d.DefesaRecurso.Protocolo.NumeroProtocolo == Consulta.NumeroProtocolo));

            if (Consulta.DataInicio.HasValue)
                _predicado = _predicado.And(c => c.DataCadastro >= Consulta.DataInicio);

            if (Consulta.DataFinal.HasValue)
            {
                var dataFim = Consulta.DataFinal.Value.AddDays(1);
                _predicado = _predicado.And(c => c.DataCadastro < dataFim);
            }

            if (!string.IsNullOrEmpty(Consulta.NomeAutuado))
                _predicado = _predicado.And(x => x.NomeAutuado.Contains(Consulta.NomeAutuado));

            if (!string.IsNullOrEmpty(Consulta.CpfCnpj))
            {
                Consulta.CpfCnpj = Consulta.CpfCnpj.RemoveMascara();
                _predicado = _predicado.And(c => c.CpfCnpj.Equals(Consulta.CpfCnpj));
            }

            if (Consulta.FiscalPessoaID.HasValue)
                _predicado = _predicado.And(c => c.FiscalPessoaID == Consulta.FiscalPessoaID);

            if (Consulta.SituacaoValorID.HasValue)
                _predicado = _predicado.And(c => c.SituacaoValorID == Consulta.SituacaoValorID);

            if (Consulta.SituacaoPostagemValorID.HasValue)
                _predicado = _predicado.And(c => c.SituacaoPostagemValorID == Consulta.SituacaoPostagemValorID);

            if (Consulta.TipoLocalMotivoFiscalizacaoID.HasValue)
                _predicado = _predicado.And(c => c.IrregularidadeAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.TipoLocalMotivoFiscalizacaoID == Consulta.TipoLocalMotivoFiscalizacaoID);

            if (Consulta.MotivoFiscalizacaoID.HasValue)
                _predicado = _predicado.And(x => x.MotivoFiscalizacaoID == Consulta.MotivoFiscalizacaoID);

            if (Consulta.DataInicioAtualizacao.HasValue)
                _predicado = _predicado.And(x => x.Historicos.OrderByDescending(t => t.HistoricoAutoInfracaoID).Take(1).Any(g => g.DataHistorico >= Consulta.DataInicioAtualizacao.Value));

            if (Consulta.DataFinalAtualizacao.HasValue)
                _predicado = _predicado.And(x => x.Historicos.OrderByDescending(t => t.HistoricoAutoInfracaoID).Take(1).Any(g => g.DataHistorico <= Consulta.DataFinalAtualizacao.Value));

            if (Consulta.FichaVisitaID.HasValue)
                _predicado = _predicado.And(c => c.IrregularidadeAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisitaID == Consulta.FichaVisitaID);

            if (Consulta.ModalidadeValorID.HasValue)
                _predicado = _predicado.And(c => c.ModalidadeValorID == Consulta.ModalidadeValorID);

            if (Consulta.IrregularidadeFiscalizadaID.HasValue)
                _predicado = _predicado.And(c => c.IrregularidadeAtividadeResponsavelFichaVisita.IrregularidadeFiscalizadaID == Consulta.IrregularidadeFiscalizadaID);

            PrepararParametrosDaConsultaPorAcao();
        }

        protected override int ContarPaginacao()
        {
            return _repository.ContarUtilizandoPredicado(_predicado);
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        private void PrepararParametrosDaConsultaPorAcao()
        {
            if (!Consulta.FiltroAutoInfracaoAcao.HasValue) return;

            switch (Consulta.FiltroAutoInfracaoAcao.Value)
            {
                case EFiltroAutoInfracaoAcao.Gerar_Processo:
                    _predicado = _predicado.And(ai => new[] { ESituacaoAutoInfracao.GERADO, ESituacaoAutoInfracao.DEFESA_APRESENTADA }.Contains(ai.SituacaoValorID)                      
                        
                    && (  (ai.SituacaoPostagemValorID == ESituacaoPostagem.RECEBIDO_AR
                        && ai.ControlePostagemAutoInfracaoID.HasValue
                        && ai.UltimoControlePostagem.DataRecebimento.HasValue
                        && DbFunctions.DiffDays(DbFunctions.TruncateTime(ai.UltimoControlePostagem.DataRecebimento), DbFunctions.TruncateTime(Today)) >= 10) ||                       

                        (ai.SituacaoPostagemValorID == ESituacaoPostagem.PUBLICADO_EM_DIÁRIO_OFICIAL
                        && ai.PublicacaoDiarioOficialID.HasValue                        
                        && DbFunctions.DiffDays(DbFunctions.TruncateTime(ai.PublicacaoDiarioOficial.DataPublicacao), DbFunctions.TruncateTime(Today)) >= 10)

                        )
                    
                    
                    && (!ai.TituloID.HasValue
                            || DbFunctions.AddDays(DbFunctions.TruncateTime(ai.TituloFinanceiro.DataVencimento), 3) < Today
                            || !(ai.TituloFinanceiro.Saldo <= 0 && ai.TituloFinanceiro.Movimentos.Sum(m => m.Valor) >= ai.TituloFinanceiro.Valor) && ai.TituloFinanceiro.Guias.Any(g => g.SituacaoValorID == ESituacaoGuia.ATIVO && g.Boleto.SituacaoValorID == ESituacaoBoleto.PENDENTE && DbFunctions.AddDays(DbFunctions.TruncateTime(g.Boleto.DataVencimento), 3) < Today)));
                    break;
            }
        }
    }
}