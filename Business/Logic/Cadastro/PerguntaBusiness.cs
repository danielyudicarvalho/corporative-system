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
    public class PerguntaBusiness : BaseBusiness<Pergunta>
    {
        private readonly IPerguntaRepository repository;
        private Expression<Func<Pergunta, bool>> predicado;
        public IQueryable<Pergunta> Perguntas { get; set; }

        public PerguntaBusiness()
        {
            repository = new PerguntaRepository(); 
        }

        public void Inserir()
        {
            if (!EstadoValido()) return;

            Entidade.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            Entidade.DataCadastro = DateTime.Now;
            Entidade.SituacaoValorID = ESituacao.ATIVO;

            if (repository.Inserir(Entidade))
                AdicionarMensagem("Pergunta cadastrada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cadastrar a Pergunta", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void Editar()
        {
            if (!EstadoValido()) return;

            var pergunta = repository.Obter(x => x.PerguntaID == Entidade.PerguntaID);

            if (pergunta == null)
            {
                AdicionarMensagem("Pergunta não encontrada.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (!pergunta.PerguntaPodeSerEditada())
            {
                AdicionarMensagem("Pergunta não pode ser editada pois já foi utilizada.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }


            Entidade.UsuarioCadastroID = pergunta.UsuarioCadastroID;
            Entidade.DataCadastro = pergunta.DataCadastro;
            Entidade.SituacaoValorID = pergunta.SituacaoValorID;
            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Pergunta editada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível editar a Pergunta!", ETipoMensagem.ERRO);
                EhValido = false;
            }

        }

        public void Cancelar(int id)
        {
            Entidade = Obter(id);

            if (Entidade == null)
            {
                AdicionarMensagem("Pergunta não encontrada.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;
            Entidade.SituacaoValorID = ESituacao.CANCELADO;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Pergunta cancelada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cancelar a Pergunta!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public Pergunta Obter(int id)
        {
            return repository.Obter(x => x.PerguntaID == id);
        }

        public IQueryable<Pergunta> ObterPerguntaAtivaComResposta(string descricao) {
            var str = descricao.SoNumeros();
            var id = string.IsNullOrEmpty(str) ? 0 : int.Parse(str);

            return repository.ObterSomente(x => (x.Descricao.Contains(descricao) || x.PerguntaID == id)
                && x.SituacaoValorID == ESituacao.ATIVO 
                && x.Respostas.Any(y=>y.SituacaoValorID == ESituacao.ATIVO));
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
                Perguntas = repository.ObterUtlilizandoPredicadoPaginandoCrescente(predicado, r => r.Descricao, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<Pergunta>();
            predicado = c => true;
            if (!string.IsNullOrEmpty(Entidade.Descricao))
                predicado = predicado.And(e => e.Descricao.Contains(Entidade.Descricao));

            if (Entidade.SituacaoValorID != 0)
                predicado = predicado.And(e => e.SituacaoValorID == Entidade.SituacaoValorID);

            if (Entidade.PerguntaID != 0)
                predicado = predicado.And(e => e.PerguntaID == Entidade.PerguntaID);

        }

        protected override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Entidade.Descricao))
            {
                AdicionarMensagem("Informe a pergunta.",ETipoMensagem.ERRO_DE_VALIDAÇÃO);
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
