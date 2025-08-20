namespace Business.Logic.Fiscalizacao.Denuncia
{
    using System;
    using System.Linq;
    using System.Linq.Expressions;
    using Architecture;
    using IFiscalizacao;
    using Commons.Util;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Fiscalizacao.Denuncia;
    using Domain.Logic.Entities.Relatorios.Fiscalizacao;
    using LinqKit;
    using Repository.Logic.Modules.Fiscalizacao.Denuncia;
    using Repository.Logic.Modules.IFiscalizacao.Denuncia;

    public class ConsultaDenunciaFiscalizacaoBusiness : BaseBusiness<ConsultaDenunciaFiscalizacao>, IDenunciaFiscalizacaoRelatorioBusiness
    {
        private readonly IDenunciaFiscalizacaoRepository repository;

        private Expression<Func<DenunciaFiscalizacao, bool>> predicado;

        public IQueryable<DenunciaFiscalizacao> Denuncias { get; set; }

        public ConsultaDenunciaFiscalizacaoBusiness()
        {
            repository = new DenunciaFiscalizacaoRepository();
        }

        public string UrlRelatorio => "Fiscalizacao/Denuncia/Denuncia";

        public DenunciaRelatorio EntidadeRelatorio { get; set; }

        public override void ConsultarPaginacao()
        {
            PrepararParametrosDaConsulta();

            QtdtItens = ContarPaginacao();
            QtdPaginas = QtdtItens > (int)ELimite.MAXIMO_POR_PAGINA ? QtdtItens / (int)ELimite.MAXIMO_POR_PAGINA : 0;

            if (QtdtItens % (int)ELimite.MAXIMO_POR_PAGINA > 0)
                QtdPaginas++;

            if (QtdtItens > 0)
            {
                int inicioPesquisa = (PaginaAtual > 0) ? (PaginaAtual - 1) * (int)ELimite.MAXIMO_POR_PAGINA : 0;
                Denuncias = repository.ObterUtlilizandoPredicadoPaginandoDecrescente(predicado, r => r.DenunciaFiscalizacaoID, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override void PrepararParametrosDaConsulta()
        {

            predicado = PredicateBuilder.New<DenunciaFiscalizacao>();
            predicado = c => true;

            if (!UsuarioLogado.EhFuncionarioDoCrea)
                predicado = predicado.And(c => c.UsuarioCadastroID == UsuarioLogado.UsuarioID);

            Entidade.NumeroProtocolo = Entidade.NumeroProtocolo.RemoveMascara();
            if (!string.IsNullOrEmpty(Entidade.NumeroProtocolo))
                predicado = predicado.And(c => c.Protocolo.NumeroProtocolo == Entidade.NumeroProtocolo);

            if (Entidade.DataInicio.HasValue)
                predicado = predicado.And(c => c.DataCadastro >= Entidade.DataInicio);

            if (Entidade.DataFinal.HasValue)
            {
                var dataFim = Entidade.DataFinal.Value.AddDays(1);
                predicado = predicado.And(c => c.DataCadastro < dataFim);
            }

            if (Entidade.FiscalPessoaID.HasValue)
                predicado = predicado.And(c => c.FiscalPessoaID == Entidade.FiscalPessoaID);

            if (!string.IsNullOrEmpty(Entidade.NomeDenunciante))
                predicado = predicado.And(c => c.NomeDenunciante.Contains(Entidade.NomeDenunciante));

            if (!string.IsNullOrEmpty(Entidade.CPFDenunciante))
            {
                Entidade.CPFDenunciante = Entidade.CPFDenunciante.RemoveMascara();
                predicado = predicado.And(c => c.CPFDenunciante.Equals(Entidade.CPFDenunciante));
            }

            if (Entidade.MunicipioID.HasValue)
                predicado = predicado.And(c => c.EnderecoLocalDenuncia.MunicipioID == Entidade.MunicipioID);

            if (!string.IsNullOrEmpty(Entidade.Bairro))
                predicado = predicado.And(c => c.EnderecoLocalDenuncia.Bairro.Contains(Entidade.Bairro));

            if (!string.IsNullOrEmpty(Entidade.Logradouro))
                predicado = predicado.And(c => c.EnderecoLocalDenuncia.Logradouro.Contains(Entidade.Logradouro));

            if (Entidade.SituacaoValorID.HasValue)
                predicado = predicado.And(c => c.SituacaoValorID == Entidade.SituacaoValorID.Value);

        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        public bool ExisteRelatorio()
        {
            return repository.Existe(x => x.DenunciaFiscalizacaoID == EntidadeRelatorio.ID);
        }

        public EmissorDeRelatorio EmitirRelatorio()
        {
            var relatorio = new EmissorDeRelatorio();
            relatorio.AdicionarParametro("id", EntidadeRelatorio.ID.ToString());
            relatorio.Formato = EntidadeRelatorio.Formato;
            relatorio.Arquivo = UrlRelatorio;
            return relatorio;
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }


    }
}
