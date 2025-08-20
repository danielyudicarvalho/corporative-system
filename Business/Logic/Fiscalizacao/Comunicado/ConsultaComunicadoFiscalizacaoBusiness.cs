namespace Business.Logic.Fiscalizacao.Comunicado
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Fiscalizacao.Comunicado;
    using LinqKit;
    using Repository.Logic.Modules.Fiscalizacao.Comunicado;
    using Repository.Logic.Modules.IFiscalizacao.Comunicado;
    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Linq.Expressions;
    using Domain.Logic.ConstantTypes.Fiscalizacao;

    public class ConsultaComunicadoFiscalizacaoBusiness : BaseBusiness<ComunicadoFiscalizacao>
    {
        private readonly IComunicadoFiscalizacaoRepository repository;
        private Expression<Func<ComunicadoFiscalizacao, bool>> predicado;
        private readonly AcaoComunicadoFiscalizacaoBusiness AcaoComunicadoFiscalizacaoBussines;

        public IQueryable<ComunicadoFiscalizacao> Comunicados { get; set; }
        public ConsultaComunicadoFiscalizacao Consulta { get; set; }

        public ConsultaComunicadoFiscalizacaoBusiness()
        {
            repository = new ComunicadoFiscalizacaoRepository();
            AcaoComunicadoFiscalizacaoBussines = new AcaoComunicadoFiscalizacaoBusiness();
        }

        public override void ConsultarPaginacao()
        {
            PrepararParametrosDaConsulta();

            QtdtItens = ContarPaginacao();
            QtdPaginas = QtdtItens > (int)ELimite.MAXIMO_POR_PAGINA ? QtdtItens / (int)ELimite.MAXIMO_POR_PAGINA : 0;

            if (QtdtItens % (int)ELimite.MAXIMO_POR_PAGINA > 0)
                QtdPaginas++;

            if (QtdtItens > 0)
            {
                int inicioPesquisa = PaginaAtual > 0 ? (PaginaAtual - 1) * (int)ELimite.MAXIMO_POR_PAGINA : 0;
                Comunicados = repository.ObterUtlilizandoPredicadoPaginandoDecrescente(predicado, r => r.ComunicadoFiscalizacaoID, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<ComunicadoFiscalizacao>();
            predicado = c => true;

            if (Consulta == null) return;

            if (!UsuarioLogado.EhFuncionarioDoCrea)
                Consulta.CpfCnpjResponsavel = UsuarioLogado.EhEmpresaSistema ? UsuarioLogado.CNPJ ?? UsuarioLogado.CPF : UsuarioLogado.CPF;

            Consulta.NumeroProtocolo = Consulta.NumeroProtocolo.RemoveMascara();
            if (!string.IsNullOrEmpty(Consulta.NumeroProtocolo))
                predicado = predicado.And(c => c.Protocolo.NumeroProtocolo == Consulta.NumeroProtocolo || (c.Defesas.Any() && c.Defesas.Any(d => d.DefesaRecurso.Protocolo.NumeroProtocolo == Consulta.NumeroProtocolo)));

            if (Consulta.FichaVisitaID > 0)
                predicado = predicado.And(c => c.IrregularidadeAtividade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisitaID == Consulta.FichaVisitaID);

            if (Consulta.DataInicio.HasValue)
                predicado = predicado.And(c => c.DataCadastro >= Consulta.DataInicio);

            if (Consulta.DataFinal.HasValue)
            {
                var dataFim = Consulta.DataFinal.Value.AddDays(1);
                predicado = predicado.And(c => c.DataCadastro < dataFim);
            }

            if (Consulta.FiscalPessoaID.HasValue)
                predicado = predicado.And(c => c.IrregularidadeAtividade
                                                .AtividadeResponsavelFichaVisita
                                                .ResponsavelFichaVisita
                                                .FichaVisita
                                                .FiscalPessoaID == Consulta.FiscalPessoaID);

            if (!string.IsNullOrEmpty(Consulta.NomeContratante))
                predicado = predicado.And(c => c.IrregularidadeAtividade
                                                .AtividadeResponsavelFichaVisita
                                                .ResponsavelFichaVisita
                                                .FichaVisita
                                                .NomeContratante.Contains(Consulta.NomeContratante));

            if (!string.IsNullOrEmpty(Consulta.CpfCnpjContratante))
            {
                Consulta.CpfCnpjContratante = Consulta.CpfCnpjContratante.RemoveMascara();
                predicado = predicado.And(c => c.IrregularidadeAtividade
                                                .AtividadeResponsavelFichaVisita
                                                .ResponsavelFichaVisita
                                                .FichaVisita
                                                .CpfCnpjContratante.Equals(Consulta.CpfCnpjContratante));
            }
            if (!string.IsNullOrEmpty(Consulta.NomeResponsavel))
                predicado = predicado.And(c => c.IrregularidadeAtividade
                                                .AtividadeResponsavelFichaVisita
                                                .ResponsavelFichaVisita
                                                .Nome.Contains(Consulta.NomeResponsavel));

            if (!string.IsNullOrEmpty(Consulta.CpfCnpjResponsavel))
            {
                Consulta.CpfCnpjResponsavel = Consulta.CpfCnpjResponsavel.RemoveMascara();
                predicado = predicado.And(c => c.IrregularidadeAtividade
                                                .AtividadeResponsavelFichaVisita
                                                .ResponsavelFichaVisita
                                                .CpfCnpj.Equals(Consulta.CpfCnpjResponsavel));
            }

            if (!string.IsNullOrEmpty(Consulta.RegistroVistoResponsavel))
                predicado = predicado.And(c => c.IrregularidadeAtividade
                                                .AtividadeResponsavelFichaVisita
                                                .ResponsavelFichaVisita
                                                .NumeroRegistro.Equals(Consulta.RegistroVistoResponsavel)
                                               ||
                                               c.IrregularidadeAtividade
                                                .AtividadeResponsavelFichaVisita
                                                .ResponsavelFichaVisita
                                                .NumeroVisto.Equals(Consulta.RegistroVistoResponsavel));

            if (Consulta.MunicipioID.HasValue)
                predicado = predicado.And(c => c.IrregularidadeAtividade
                                                .AtividadeResponsavelFichaVisita
                                                .ResponsavelFichaVisita
                                                .FichaVisita
                                                .EnderecosObraServico.Any(e => e.MunicipioID == Consulta.MunicipioID));

            if (Consulta.TipoLocalMotivoFiscalizacaoID.HasValue)
                predicado = predicado.And(c => c.IrregularidadeAtividade
                                                .AtividadeResponsavelFichaVisita
                                                .ResponsavelFichaVisita
                                                .FichaVisita
                                                .TipoLocalMotivoFiscalizacaoID == Consulta.TipoLocalMotivoFiscalizacaoID);

            if (Consulta.SituacaoValorID.HasValue)
                predicado = predicado.And(c => c.SituacaoValorID == Consulta.SituacaoValorID);

            if (Consulta.SituacaoEnvioValorID.HasValue)
                predicado = predicado.And(c => c.SituacaoEnvioValorID == Consulta.SituacaoEnvioValorID);

            PrepararParametrosDaConsultaPorAcao();
        }

        private void PrepararParametrosDaConsultaPorAcao()
        {
            if (!Consulta.FiltroComunicadoAcao.HasValue)
                return;

            var acoes = AcaoComunicadoFiscalizacaoBussines.ObterTodos();
            var acaoEnviadoPorEmailPrazoNovaAcao = acoes.First(x => x.AcaoComunicadoFiscalizacaoID == (int)EAcaoComunicadoFiscalizacao.Enviado_por_e___mail).PrazoNovaAcao;
            var acaoPostadoPelosCorreiosPrazoNovaAcao = acoes.First(x => x.AcaoComunicadoFiscalizacaoID == (int)EAcaoComunicadoFiscalizacao.Postado_pelos_correios).PrazoNovaAcao;

            switch (Consulta.FiltroComunicadoAcao.Value)
            {
                case EFiltroComunicadoAcao.Postar_pelos_correios:
                    predicado = predicado.And(c => c.SituacaoValorID == ESituacaoComunicado.GERADO &&
                                                   !c.DataLeituraECrea.HasValue &&
                                                   !c.DataLeituraEmail.HasValue &&
                                                   !c.DataEnvioCorreio.HasValue &&
                                                   (
                                                        (
                                                            // enviou email
                                                            c.DataEnvioEmail.HasValue &&
                                                            // usando TruncateTime pq nao funciona com .Date
                                                            // passou os 7 dias
                                                            DbFunctions.AddDays(DbFunctions.TruncateTime(c.DataEnvioEmail.Value), acaoEnviadoPorEmailPrazoNovaAcao) < DateTime.Today
                                                        )
                                                        ||
                                                            // nao enviou email
                                                            !c.DataEnvioEmail.HasValue

                                                   ));

                    break;

                case EFiltroComunicadoAcao.Gerar_AI:
                    predicado = predicado.And(c => c.SituacaoValorID == ESituacaoComunicado.GERADO &&
                                                   (
                                                        (c.DataControleDefesa.HasValue &&
                                                         DbFunctions.AddDays(DbFunctions.TruncateTime(c.DataControleDefesa.Value), c.DiasPrazoDefesa ?? 0) < DateTime.Today) // usando TruncateTime pq nao funciona com .Date
                                                    ||
                                                        (!c.DataControleDefesa.HasValue &&
                                                          c.DataEnvioCorreio.HasValue &&
                                                          DbFunctions.AddDays(DbFunctions.TruncateTime(c.DataEnvioCorreio.Value), acaoPostadoPelosCorreiosPrazoNovaAcao) < DateTime.Today) // usando TruncateTime pq nao funciona com .Date
                                                   )
                                             );

                    break;
            }
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}
