using Business.Architecture;
using Domain.Logic.Entities.Autenticacao;
using Repository.Logic.Modules.Autenticacao;
using Repository.Logic.Modules.IAutenticacao;
using System;
using System.Linq;
using System.Linq.Expressions;
using Commons.Util;
using Domain.Logic.ConstantTypes;
using LinqKit;

namespace Business.Logic.Autenticacao
{
    public class ModuloBusiness : BaseBusiness<Modulo>
    {
        private readonly IModuloRepository repository;
        private Expression<Func<Modulo, bool>> predicado;
        public IQueryable<Modulo> Modulos { get; set; }

        public ModuloBusiness()
        {
            repository = new ModuloRepository();
        }

        public IQueryable<Modulo> ObterTodos() {

            return repository.ObterTodos();
        }

        public void Inserir()
        {
            if(!EstadoValido())return;
            if (repository.Inserir(Entidade))
                AdicionarMensagem("Módulo cadastrado com sucesso.",ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cadastrar o módulo",ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
        }


        public void Editar()
        {
            if (!EstadoValido()) return;
            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Módulo atualizado com sucesso.", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível atualizar o módulo", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
        }



        public void Obter(int id)
        {
            Entidade = repository.Obter(x => x.ModuloID == id);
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
                Modulos = repository.ObterUtlilizandoPredicadoPaginandoCrescente(predicado, r => r.Descricao, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }



        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }


        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<Modulo>();
            predicado = c => true;
            if (!string.IsNullOrEmpty(Entidade.Descricao))
                predicado = predicado.And(e => e.Descricao.Contains(Entidade.Descricao));

            //if (Entidade.SituacaoID != 0)
            //    predicado = predicado.And(e => e.SituacaoID == Entidade.SituacaoID);

        }

        protected override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(Entidade.Descricao))
            {
                AdicionarMensagem("Informe o Nome",ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            return EhValido;
        }

    }
}
