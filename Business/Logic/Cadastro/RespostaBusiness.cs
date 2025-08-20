using System;
using System.Linq;
using System.Linq.Expressions;
using Business.Architecture;
using Commons.Util;
using Domain.Logic.Entities.Cadastro;
using Domain.Logic.ConstantTypes;
using LinqKit;
using Repository.Logic.Modules.Cadastro;
using Repository.Logic.Modules.ICadastro;

namespace Business.Logic.Cadastro
{
    public class RespostaBusiness : BaseBusiness<Resposta>
    {
        private readonly IRespostaRepository repository;
        private Expression<Func<Resposta, bool>> predicado;
        public IQueryable<Resposta> Respostas { get; set; }

        public RespostaBusiness()
        {
            repository = new RespostaRepository(); 
        }

        public void Inserir()
        {
            if (!EstadoValido()) return;

            Entidade.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            Entidade.DataCadastro = DateTime.Now;
            Entidade.SituacaoValorID = ESituacao.ATIVO;

            if (repository.InserirComProxy(Entidade))
                AdicionarMensagem("Resposta cadastrada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cadastrar a Resposta", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public IQueryable<Resposta> ObterRespostasPorPergunta(int perguntaID)
        {
            return repository.ObterSomente(x => x.PerguntaID == perguntaID);
        }

        public void Editar()
        {
            if (!EstadoValido()) return;

            var g = repository.Obter(x => x.RespostaID == Entidade.RespostaID);

            if (g == null)
            {
                AdicionarMensagem("Resposta não encontrada.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (g.Pergunta.Respostas.Any())
            {
                AdicionarMensagem("Resposta não pode ser editada pois já foi utilizada.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }


            Entidade.UsuarioCadastroID = g.UsuarioCadastroID;
            Entidade.DataCadastro = g.DataCadastro;
            Entidade.SituacaoValorID = g.SituacaoValorID;
            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Resposta editada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível editar a Resposta!", ETipoMensagem.ERRO);
                EhValido = false;
            }

        }

        public void Cancelar(int id)
        {
            Entidade = Obter(id);

            if (Entidade == null)
            {
                AdicionarMensagem("Resposta não encontrada.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;
            Entidade.SituacaoValorID = ESituacao.CANCELADO;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Resposta cancelada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cancelar a Resposta!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public Resposta Obter(int id)
        {
            return repository.Obter(x => x.RespostaID == id);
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
                Respostas = repository.ObterUtlilizandoPredicadoPaginandoCrescente(predicado, r => r.Descricao, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<Resposta>();
            predicado = c => true;
            if (!string.IsNullOrEmpty(Entidade.Descricao))
                predicado = predicado.And(e => e.Descricao.Contains(Entidade.Descricao));

            if (Entidade.SituacaoValorID != 0)
                predicado = predicado.And(e => e.SituacaoValorID == Entidade.SituacaoValorID);

        }

        protected override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Entidade.Descricao))
            {
                AdicionarMensagem("Informe a resposta.",ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.PerguntaID == 0)
            {
                AdicionarMensagem("Informe a pergunta da resposta.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            //if (!Entidade.Respostas.Any())
            //{
            //    AdicionarMensagem("Uma pergunta deve conter ao menos uma resposta.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            //    EhValido = false;
            //}

            return EhValido;
        }
    }
}
