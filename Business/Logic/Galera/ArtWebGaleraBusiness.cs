namespace Business.Logic.Galera
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Galera;
    using Domain.Logic.Entities.Galera;
    using LinqKit;
    using Repository.Logic.Modules.Galera;
    using Repository.Logic.Modules.IGalera;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;

    public class ArtWebGaleraBusiness : BaseBusiness<ArtWebGaleraPoco>
    {
        protected readonly IArtWebGaleraRepository repository;
        private Expression<Func<ArtWebGaleraPoco, bool>> predicado;
        public IQueryable<ArtWebGaleraPoco> Arts { get; set; }

        public ArtWebGaleraBusiness()
        {
            repository = new ArtWebGaleraRepository();
            Arts = new List<ArtWebGaleraPoco>().AsQueryable();
        }

        public override void ConsultarPaginacao()
        {
            PrepararParametrosDaConsulta();

            QtdtItens = ContarPaginacao();
            QtdPaginas = (QtdtItens > (int)ELimite.MAXIMO_POR_PAGINA ? (QtdtItens / (int)ELimite.MAXIMO_POR_PAGINA) : 0);

            if ((QtdtItens % (int)ELimite.MAXIMO_POR_PAGINA) > 0)
                QtdPaginas++;
            if (QtdtItens > 0)
            {
                int inicioPesquisa = (PaginaAtual > 0) ? (PaginaAtual - 1) * (int)ELimite.MAXIMO_POR_PAGINA : 0;
                Arts = repository.ObterUtlilizandoPredicadoPaginandoCrescente(predicado, r => r.NumeroArt, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        public ArtWebGaleraPoco Obter(int id)
        {
            return repository.Obter(x => x.ArtID == id);
        }

        public ArtWebGaleraPoco ObterPorNumero(string numeroArt)
        {
            return repository.Obter(x => x.NumeroArt == numeroArt);
        }

        public List<ArtWebGaleraPoco> ObterTodosProfissional(string cpfCnpjProfissional)
        {
            return repository.ObterSomente(a => a.CpfCnpjProfissional == cpfCnpjProfissional).ToList();
        }

        public List<ArtWebGaleraPoco> ObterTodosCargoFuncao()
        {
            return repository.ObterSomente(a => a.TipoArt == ETipoArtWebGalera.CARGO_FUNÇÃO).ToList();
        }

        public void ObterTodosFichaVisita(bool filtro = true)
        {
            predicado = PredicateBuilder.New<ArtWebGaleraPoco>();
            predicado = c => true;
            if (filtro)
            {
                if (!string.IsNullOrWhiteSpace(Entidade.NumeroArt))
                    predicado = predicado.And(t => t.NumeroArt.StartsWith(Entidade.NumeroArt));

                if (!string.IsNullOrEmpty(Entidade.CpfCnpjProfissional))
                {
                    Entidade.CpfCnpjProfissional = Entidade.CpfCnpjProfissional.RemoveMascara();
                    predicado = predicado.And(t => t.CpfCnpjProfissional.StartsWith(Entidade.CpfCnpjProfissional) || t.CnpjEmpresa.StartsWith(Entidade.CpfCnpjProfissional));
                }

                if (!string.IsNullOrEmpty(Entidade.CpfCnpjProprietario))
                {
                    Entidade.CpfCnpjProprietario = Entidade.CpfCnpjProprietario.RemoveMascara();
                    predicado = predicado.And(t => t.CpfCnpjProprietario.StartsWith(Entidade.CpfCnpjProprietario));
                }

                if (!string.IsNullOrEmpty(Entidade.EnderecoObra))
                    predicado = predicado.And(t => t.EnderecoObra.ToLower().Contains(Entidade.EnderecoObra.ToLower()));

                if (Entidade.DataEmissao != null && Entidade.DataEmissao != new DateTime())
                    predicado = predicado.And(t => t.DataEmissao >= Entidade.DataEmissao);

                if (Entidade.CidadeObra != 0)
                    predicado = predicado.And(t => t.CidadeObra == Entidade.CidadeObra);
            }

            QtdtItens = ContarPaginacao();
            QtdPaginas = (QtdtItens > (int)ELimite.MINIMO_POR_PAGINA ? (QtdtItens / (int)ELimite.MINIMO_POR_PAGINA) : 0);

            if ((QtdtItens % (int)ELimite.MINIMO_POR_PAGINA) > 0)
                QtdPaginas++;

            if (QtdtItens > 0)
            {
                int inicioPesquisa = (PaginaAtual > 0) ? (PaginaAtual - 1) * (int)ELimite.MINIMO_POR_PAGINA : 0;
                Arts = repository.ObterUtlilizandoPredicadoPaginandoCrescente(predicado, r => r.NumeroArt, inicioPesquisa, (int)ELimite.MINIMO_POR_PAGINA);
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

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }
    }
}
