namespace Business.Logic.Autenticacao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using LinqKit;
    using Repository.Logic.Modules.Autenticacao;
    using Repository.Logic.Modules.IAutenticacao;
    using System;
    using System.Linq;
    using System.Linq.Expressions;
    using static System.DateTime;

    public class MetodoBusiness : BaseBusiness<Metodo>
    {
        private readonly IMetodoRepository repository;
        private Expression<Func<Metodo, bool>> predicado;
        public IQueryable<Metodo> Metodos { get; set; }

        public MetodoBusiness()
        {
            repository = new MetodoRepository();
        }

        public IQueryable<Modulo> ObterModulos()
        {
            return new ModuloBusiness().ObterTodos().OrderBy(x=>x.Descricao);
        }

        public void Inserir(UsuarioLogado usuario)
        {
            if (!EstadoValido()) return;

            Entidade.UsuarioID = usuario.UsuarioID;
            Entidade.DataCadastro = Now;
            Entidade.SituacaoID = ESituacao.ATIVO;
            Entidade.UrlAcesso = "/" + Entidade.Controle + "/" + Entidade.Acao;

            if (repository.Inserir(Entidade))
                AdicionarMensagem("Metodo cadastrado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cadastrar o metodo!", ETipoMensagem.ERRO);
                EhValido = false;
            }

        }

        public void Editar(UsuarioLogado usuario)
        {
            if (!EstadoValido()) return;

            var metodoDb = repository.Obter(x => x.MetodoID == Entidade.MetodoID);

            Entidade.UsuarioID = metodoDb.UsuarioID;
            Entidade.DataCadastro = metodoDb.DataCadastro;
            Entidade.SituacaoID = metodoDb.SituacaoID;
            Entidade.UrlAcesso = "/" + Entidade.Controle + "/" + Entidade.Acao;
            Entidade.DataAtualizacao = Now;
            Entidade.UsuarioAtualizacaoID = usuario.UsuarioID;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Método atualizado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível atualizar o metodo!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void Cancelar(int id, UsuarioLogado usuario)
        {
            Obter(id);
            if (Entidade == null)
            {
                AdicionarMensagem("Método não encontrado.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido=false;
                return;
            }
            Entidade.UsuarioAtualizacaoID = usuario.UsuarioID;
            Entidade.DataAtualizacao = Now;
            Entidade.SituacaoID = ESituacao.CANCELADO;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Metodo cancelado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possivel cancelar o metodo!", ETipoMensagem.ERRO);
                EhValido = false;
            }

        }

        public IQueryable<Metodo>  ObterMetodosPai()
        {
            return repository.ObterSomente(x => x.MetodoPaiID == null && x.SituacaoID == ESituacao.ATIVO).OrderBy(x=>x.NomeApresentacao);
        }

        public void Obter(int id)
        {
            Entidade = repository.Obter(x => x.MetodoID == id);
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
                Metodos = repository.ObterUtlilizandoPredicadoPaginandoCrescente(predicado, r => r.NomeApresentacao, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        public IQueryable<Metodo> ObterTodosAtivos()
        {
            return repository.ObterSomente(x => x.SituacaoID == ESituacao.ATIVO);
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<Metodo>();
            predicado = c => true;
            if (!string.IsNullOrEmpty(Entidade.Acao))
                predicado = predicado.And(e => e.Acao.Contains(Entidade.Acao));

            if (!string.IsNullOrEmpty(Entidade.Controle))
                predicado = predicado.And(e => e.Controle.Contains(Entidade.Controle));

            if (!string.IsNullOrEmpty(Entidade.NomeApresentacao))
                predicado = predicado.And(e => e.NomeApresentacao.Contains(Entidade.NomeApresentacao));

            if (Entidade.ModuloID > 0)
                predicado = predicado.And(e => e.ModuloID == Entidade.ModuloID);

            predicado = predicado.And(e => e.Visivel== Entidade.Visivel);
        }

        protected override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Entidade.Acao))
            {
                AdicionarMensagem("Informe a acão.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (string.IsNullOrEmpty(Entidade.NomeApresentacao))
            {
                AdicionarMensagem("Informe o nome de apresentação.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (string.IsNullOrEmpty(Entidade.Controle))
            {
                AdicionarMensagem("Informe o controle.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.OperacaoID == 0)
            {
                AdicionarMensagem("Informe a operação.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.Ordem < 0)
            {
                AdicionarMensagem("Informe a ordem.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.ModuloID == 0)
            {
                AdicionarMensagem("Informe o módulo.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }
    }
}
