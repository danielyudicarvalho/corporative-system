using System;
using System.Linq;
using System.Linq.Expressions;
using Business.Architecture;
using Commons.Util;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.Entities.Cadastro.PJ;
using LinqKit;
using Repository.Logic.Modules.Cadastro;
using Repository.Logic.Modules.ICadastro;

namespace Business.Logic.Cadastro
{
    public class EntidadeClassePJBusiness : BaseBusiness<PessoaJuridica>
    {
        private readonly IPessoaJuridicaRepository repository;
        private Expression<Func<PessoaJuridica, bool>> predicado;
        public IQueryable<PessoaJuridica> Pessoas { get; set; }

        public EntidadeClassePJBusiness()
        {
            repository = new PessoaJuridicaRepository();
        }

        public PessoaJuridica Obter(int id)
        {
            return repository.Obter(x => x.PessoaID == id && x.TipoEmpresaValorID == ETipoEmpresa.Entidade_de_Classe);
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
                Pessoas = repository.ObterUtlilizandoPredicadoPaginandoCrescente(predicado, r => r.Nome, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<PessoaJuridica>();
            predicado = c => true;

            Entidade.CpfCnpj = Funcoes.RemoveMascara(Entidade.CpfCnpj);
            if (!string.IsNullOrEmpty(Entidade.CpfCnpj))
                predicado = predicado.And(e => e.CpfCnpj == Entidade.CpfCnpj);

            if (!string.IsNullOrEmpty(Entidade.Nome))
                predicado = predicado.And(e => e.Nome.Contains(Entidade.Nome));
            
            predicado = predicado.And(e => e.TipoEmpresaValorID == ETipoEmpresa.Entidade_de_Classe);
          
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
