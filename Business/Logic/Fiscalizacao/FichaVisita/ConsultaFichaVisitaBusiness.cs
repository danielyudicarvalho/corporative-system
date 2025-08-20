namespace Business.Logic.Fiscalizacao.FichaVisita
{
    using System;
    using System.Linq;
    using System.Linq.Expressions;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using LinqKit;
    using Repository.Logic.Modules.Fiscalizacao.FichaVisita;
    using Repository.Logic.Modules.IFiscalizacao.FichaVisita;

    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;

    public class ConsultaFichaVisitaBusiness : BaseBusiness<FichaVisita>
    {
        private readonly IFichaVisitaRepository repository;

        private Expression<Func<FichaVisita, bool>> predicado;
        public IQueryable<FichaVisita> Fichas { get; set; }
        public ConsultaFichaVisita Consulta { get; set; }

        public ConsultaFichaVisitaBusiness()
        {
            repository = new FichaVisitaRepository();
        }

        public override void ConsultarPaginacao()
        {
            PrepararParametrosDaConsulta();

            QtdtItens = ContarPaginacao();
            QtdPaginas = QtdtItens > (int)ELimite.MAXIMO_POR_PAGINA ? QtdtItens / (int)ELimite.MAXIMO_POR_PAGINA : 0;

            if ((QtdtItens % (int)ELimite.MAXIMO_POR_PAGINA) > 0)
                QtdPaginas++;

            if (QtdtItens > 0)
            {
                int inicioPesquisa = PaginaAtual > 0 ? (PaginaAtual - 1) * (int)ELimite.MAXIMO_POR_PAGINA : 0;
                Fichas = repository.ObterUtlilizandoPredicadoPaginandoDecrescente(predicado, r => r.FichaVisitaID, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<FichaVisita>();
            predicado = c => true;

            if (Consulta == null) return;

            if (Consulta.FichaVisitaID > 0)
                predicado = predicado.And(e => e.FichaVisitaID == Consulta.FichaVisitaID);

            if (!string.IsNullOrEmpty(Consulta.NumeroFichaVisitaMobile))
                predicado = predicado.And(f => f.NumeroFichaVisitaMobile.Equals(Consulta.NumeroFichaVisitaMobile));

            if(Consulta.DataInicio.HasValue)
                predicado = predicado.And(f => f.DataCadastro >= Consulta.DataInicio);

            if (Consulta.DataFinal.HasValue)
            {
                var dataFim = Consulta.DataFinal.Value.AddDays(1);
                predicado = predicado.And(f => f.DataCadastro < dataFim);
            }
            if (Consulta.DataInicioVisita.HasValue)
                predicado = predicado.And(f => f.DataVisita >= Consulta.DataInicioVisita);

            if (Consulta.DataFinalVisita.HasValue)
            {
                var dataFim = Consulta.DataFinalVisita.Value.AddDays(1);
                predicado = predicado.And(f => f.DataVisita < dataFim);
            }

            if (Consulta.UsuarioCadastroID.HasValue)
                predicado = predicado.And(e => e.UsuarioCadastroID == Consulta.UsuarioCadastroID);

            if (Consulta.FiscalPessoaID.HasValue)
                predicado = predicado.And(e => e.FiscalPessoaID == Consulta.FiscalPessoaID);

            if (!string.IsNullOrEmpty(Consulta.NomeProprietario))
                predicado = predicado.And(e => e.NomeProprietario.Contains(Consulta.NomeProprietario));

            if (!string.IsNullOrEmpty(Consulta.CpfCnpjProprietario))
            {
                Consulta.CpfCnpjProprietario = Consulta.CpfCnpjProprietario.RemoveMascara();
                predicado = predicado.And(e => e.CpfCnpjProprietario.Equals(Consulta.CpfCnpjProprietario));
            }

            if (!string.IsNullOrEmpty(Consulta.NomeContratante))
                predicado = predicado.And(e => e.NomeContratante.Contains(Consulta.NomeContratante));

            if (!string.IsNullOrEmpty(Consulta.CpfCnpjContratante))
            {
                Consulta.CpfCnpjContratante = Consulta.CpfCnpjContratante.RemoveMascara();
                predicado = predicado.And(e => e.CpfCnpjContratante.Equals(Consulta.CpfCnpjContratante));
            }
            if (!string.IsNullOrEmpty(Consulta.NomeResponsavel))
                predicado = predicado.And(e => e.Responsaveis.Any(j => j.Nome.Contains(Consulta.NomeResponsavel)));


            if (Consulta.ModalidadeValorID.HasValue)
                predicado = predicado.And(e => e.Responsaveis.Any(j => j.Atividades.Any(a=>a.ModalidadeValorID ==Consulta.ModalidadeValorID)));


            if (!string.IsNullOrEmpty(Consulta.CpfCnpjResponsavel))
            {
                Consulta.CpfCnpjResponsavel = Consulta.CpfCnpjResponsavel.RemoveMascara();
                predicado = predicado.And(e => e.Responsaveis.Any(j => j.CpfCnpj.Equals(Consulta.CpfCnpjResponsavel)));
            }

            if (!string.IsNullOrEmpty(Consulta.Cep))
            {
                Consulta.Cep = Consulta.Cep.RemoveMascara();
                predicado = predicado.And(f => f.EnderecosObraServico.Any(e => e.Cep.Equals(Consulta.Cep)));
            }

            if (!string.IsNullOrEmpty(Consulta.Logradouro))
                predicado = predicado.And(f => f.EnderecosObraServico.Any(e => e.Logradouro.Contains(Consulta.Logradouro)));

            if (Consulta.MunicipioID.HasValue)
                predicado = predicado.And(f => f.EnderecosObraServico.Any(e => e.MunicipioID == Consulta.MunicipioID));

            if (Consulta.TipoLocalMotivoFiscalizacaoID.HasValue)
                predicado = predicado.And(f => f.TipoLocalMotivoFiscalizacaoID == Consulta.TipoLocalMotivoFiscalizacaoID);

            if (Consulta.SituacaoValorID.HasValue)
                predicado = predicado.And(e => e.SituacaoValorID == Consulta.SituacaoValorID);

            if (Consulta.NaoEncontradoNoGoogle)
                predicado = predicado.And(f => f.EnderecosObraServico.Any(e => e.NaoEncontradoNoGoogle == Consulta.NaoEncontradoNoGoogle));

            if (Consulta.TipoResponsavelValorID.HasValue)
                predicado = predicado.And(f => f.Responsaveis.Any(t => t.TipoResponsavelValorID == Consulta.TipoResponsavelValorID));

            if (Consulta.IrregularidadeFiscalizadaID.HasValue)
                predicado = predicado.And(f => f.Responsaveis.Any(t => t.Atividades.Any(a=>a.IrregularidadesFiscalizadas.Any(i=>i.IrregularidadeFiscalizadaID == Consulta.IrregularidadeFiscalizadaID))));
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
