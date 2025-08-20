using System;
using System.Linq;
using System.Linq.Expressions;
using Business.Architecture;
using Commons.Util;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Receituario;
using LinqKit;
using Repository.Logic.Modules.IReceiturario;
using Repository.Logic.Modules.Receituario;

namespace Business.Logic.Receiturario
{
    public class DiagnosticoBusiness : BaseBusiness<Diagnostico>
    {
        private readonly IDiagnosticoRepository repository;

        private Expression<Func<Diagnostico, bool>> predicado;
        public IQueryable<Diagnostico> Diagnosticos { get; set; }

        public DiagnosticoBusiness()
        {
            repository = new DiagnosticoRepository();
        }

        public void Inserir()
        {
            if (!EstadoValido()) return;

            if (repository.Existe(x => x.Nome == Entidade.Nome && x.SituacaoValorID != ESituacao.CANCELADO))
            {
                AdicionarMensagem("Já existe esse diagnóstico "+Entidade.Nome+" cadastrado!",ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            Entidade.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            Entidade.DataCadastro = DateTime.Now;
            Entidade.SituacaoValorID = ESituacao.PENDENTE;

            if (repository.Inserir(Entidade))
                AdicionarMensagem("Diagnóstico cadastrado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cadastrar o diagnóstico.", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void Editar()
        {
            if (!EstadoValido()) return;

            var g = repository.Obter(x => x.CodigoDiagnosticoIagroID == Entidade.CodigoDiagnosticoIagroID);

            if (g == null)
            {
                AdicionarMensagem("Diagnóstico não encontrado.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            Entidade.UsuarioCadastroID = g.UsuarioCadastroID;
            Entidade.DataCadastro = g.DataCadastro;
            Entidade.SituacaoValorID = g.SituacaoValorID;
            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;
            Entidade.UsuarioLogado = UsuarioLogado;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Diagnóstico editado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível editar o diagnóstico!", ETipoMensagem.ERRO);
                EhValido = false;
            }

        }

        public void Cancelar(int id)
        {
            Entidade = repository.Obter(x => x.CodigoDiagnosticoIagroID == id);

            if (Entidade == null)
            {
                AdicionarMensagem("Diagnóstico não encontrado.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (Entidade.UsuarioCadastroID == 1)
            {
                AdicionarMensagem("Diagnóstico não pode ser cancelado, pois veio da ADAPAR.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }


            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;
            Entidade.SituacaoValorID = ESituacao.CANCELADO;
            Entidade.UsuarioLogado = UsuarioLogado;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Diagnóstico cancelado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cancelar diagnóstico!", ETipoMensagem.ERRO);
                EhValido = false;
            }

        }

        public void Ativar(int id)
        {
            Entidade = repository.Obter(x => x.CodigoDiagnosticoIagroID == id);

            if (Entidade == null || Entidade.UsuarioCadastroID == 1)
            {
                AdicionarMensagem("Diagnóstico não encontrado.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }
            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;
            Entidade.SituacaoValorID = ESituacao.ATIVO;
            Entidade.UsuarioLogado = UsuarioLogado;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Diagnóstico ativado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível ativar o diagnóstico!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public Diagnostico Obter(int id)
        {
            return repository.Obter(x => x.CodigoDiagnosticoIagroID == id);
        }

        public IQueryable<Diagnostico> ObterTodosAtivos()
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO && x.Nome != string.Empty).OrderBy(x=>x.Nome);
        }

        public IQueryable<Diagnostico> ObterTodosAtivosPorCultura(int culturaID)
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO 
            && x.ProdutoCulturaDiagnosticos.Any(_=>_.CodigoCulturaIagroID == culturaID && _.SituacaoValorID == ESituacao.ATIVO)).OrderBy(x => x.Nome);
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
                Diagnosticos = repository.ObterUtlilizandoPredicadoPaginandoCrescente(predicado, r => r.Nome, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<Diagnostico>();
            predicado = c => true;
            if (!string.IsNullOrEmpty(Entidade.Nome))
                predicado = predicado.And(e => e.Nome.Contains(Entidade.Nome));

            if (Entidade.SituacaoValorID != 0)
                predicado = predicado.And(e => e.SituacaoValorID == Entidade.SituacaoValorID);

        }

        protected override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Entidade.Nome))
            {
                AdicionarMensagem("Informe o nome do diagnóstico.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }
    }
}
