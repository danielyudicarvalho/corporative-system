namespace Business.Logic.Cadastro.Avaliacao
{
    using Architecture;
    using ICadastro;
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro.Avaliacao;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Relatorios.Cadastro;
    using LinqKit;
    using Repository.Logic.Modules.Cadastro.Avaliacao;
    using Repository.Logic.Modules.ICadastro.Avaliacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using Domain.Architecture;
    using static System.DateTime;

    public class AvaliacaoBusiness : BaseBusiness<Avaliacao>, IAvaliacaoRelatorioBusiness
    {
        private readonly IAvaliacaoRepository repository;
        private readonly PerguntaBusiness perguntaBusiness;

        private Expression<Func<Avaliacao, bool>> predicado;
        public IQueryable<Avaliacao> Avaliacoes { get; set; }

        public AvaliacaoRelatorio EntidadeRelatorio { get; set; }

        public string UrlRelatorio => "Cadastro/Avaliacao/Avaliacao";

        public AvaliacaoBusiness()
        {
            repository = new AvaliacaoRepository();
            perguntaBusiness = new PerguntaBusiness();
        }

        public Avaliacao Obter(int id)
        {
            return repository.Obter(x => x.AvaliacaoID == id);
        }

        public void ObterAvaliacao(int id)
        {
            Entidade = repository.Obter(x => x.AvaliacaoID == id);
        }

        public void ObterParaEdicao(int id)
        {
            ObterAvaliacao(id);
            if (Entidade == null)
            {
                AdicionarMensagem("Avaliação não encontrada.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }
            PodeAlterar(Entidade);
        }

        public void Inserir()
        {
            if (!EstadoValido()) return;

            Entidade.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            Entidade.DataCadastro = Now;
            Entidade.SituacaoValorID = ESituacaoAvaliacao.PENDENTE;

            if (repository.Inserir(Entidade))
                AdicionarMensagem("Avaliação cadastrada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cadastrar a Avaliação", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void AssociarPergunta(int avaliacaoID,List<int> perguntas, ETipoCompetencia tipoCompetencia)
        {
            ObterAvaliacao(avaliacaoID);

            if (Entidade == null)
            {
                AdicionarMensagem("Avaliação não encontrada.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if(!PodeAlterar(Entidade)) return;

            foreach (var perguntaID in perguntas)
            {
                if (!ValidarPergunta(perguntaID)) return;

                    Entidade.AvaliacaoPerguntas.Add(new AvaliacaoPergunta
                    {
                        AvaliacaoID = Entidade.AvaliacaoID,
                        PerguntaID = perguntaID,
                        TipoCompetenciaValorID = tipoCompetencia
                    });
                    Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
                    Entidade.DataAtualizacao = Now;
                    Entidade.UsuarioLogado = UsuarioLogado;
            }

            if (repository.Atualizar(Entidade))
            {
                AdicionarMensagem("Pergunta associada com sucesso!", ETipoMensagem.SUCESSO);
                CarregaPergunta();
            }
            else
            {
                AdicionarMensagem("Não foi possível associar a Pergunta!", ETipoMensagem.ERRO);
                EhValido = false;
            }

        }

        private void CarregaPergunta()
        {
            foreach (var pergunta in Entidade.AvaliacaoPerguntas)
            {
                if (pergunta.Pergunta == null)
                    pergunta.Pergunta = perguntaBusiness.Obter(pergunta.PerguntaID);
            }
        }

        private bool ValidarPergunta(int perguntaID)
        {
            if(Entidade.AvaliacaoPerguntas.Any(x=>x.PerguntaID == perguntaID))
            {
                AdicionarMensagem($"A Pergunta de código {perguntaID}  já foi associada!", ETipoMensagem.ERRO);
                EhValido = false;
            }

            return EhValido;
        }

        private bool PodeAlterar(Avaliacao avaliacao)
        {
            if (!avaliacao.PodeAlterar)
            {

                AdicionarMensagem("Avaliação não está mais pendente.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }

        public void RemoverPergunta(int avaliacaoID,int perguntaID)
        {
            ObterAvaliacao(avaliacaoID);

            if (Entidade == null)
            {
                AdicionarMensagem("Avaliação não encontrada.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (!PodeAlterar(Entidade)) return;

            if (Entidade.AvaliacaoPerguntas.All(x => x.PerguntaID != perguntaID))
            {
                AdicionarMensagem("Pergunta não encontrada.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            Entidade.AvaliacaoPerguntas.Remove(Entidade.AvaliacaoPerguntas.First(x=>x.PerguntaID == perguntaID));
            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = Now;
            Entidade.UsuarioLogado = UsuarioLogado;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Pergunta removida com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível remover a Pergunta!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void Editar()
        {
            if (!EstadoValido()) return;

            var avaliacao = Obter(Entidade.AvaliacaoID);

            if (avaliacao == null)
            {
                AdicionarMensagem("Avaliação não encontrada.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if(!PodeAlterar(avaliacao)) return;

            avaliacao.Descricao = Entidade.Descricao;
            avaliacao.DataInicial = Entidade.DataInicial;
            avaliacao.DataFinal = Entidade.DataFinal;
            avaliacao.TipoAvaliacaoID = Entidade.TipoAvaliacaoID;
            avaliacao.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            avaliacao.DataAtualizacao = Now;
            avaliacao.UsuarioLogado = UsuarioLogado;

            if (repository.Atualizar(avaliacao))
                AdicionarMensagem("Avaliação editada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível editar a Avaliação!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void Cancelar(int id)
        {
            ObterAvaliacao(id);

            if (Entidade == null)
            {
                AdicionarMensagem("Avaliação não encontrada.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (!Entidade.PodeCancelar())
            {
                AdicionarQuebraDeRegra("Não é permitida cancelar avaliação que foi respondida!");
                return;
            }

            Entidade.Cancelar(UsuarioLogado.UsuarioID);
            Entidade.UsuarioLogado = UsuarioLogado;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Avaliação cancelada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cancelar a Avaliação!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void Ativar(int id)
        {
            ObterAvaliacao(id);

            if (Entidade == null)
            {
                AdicionarMensagem("Avaliação não encontrada.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (!PodeAlterar(Entidade)) return;

            if(!EstadoValido()) return;

            if (!Entidade.AvaliacaoPerguntas.Any())
            {
                AdicionarMensagem("Informe ao menos uma Pergunta para a Avaliação!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = Now;
            Entidade.SituacaoValorID = ESituacaoAvaliacao.ATIVO;
            Entidade.UsuarioLogado = UsuarioLogado;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Avaliação ativada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível ativar a Avaliação!", ETipoMensagem.ERRO);
                EhValido = false;
            }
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
                Avaliacoes = repository.ObterUtlilizandoPredicadoPaginandoDecrescente(predicado, r => r.AvaliacaoID, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<Avaliacao>();
            predicado = c => true;
            if (Entidade.DataInicial != new DateTime())
                predicado = predicado.And(e => e.DataInicial >= Entidade.DataInicial);

            if (Entidade.DataFinal != new DateTime())
            {
                var data = Entidade.DataFinal.AddDays(1);
                predicado = predicado.And(e => e.DataFinal < data);
            }

            if (Entidade.AvaliacaoID != 0)
                predicado = predicado.And(e => e.AvaliacaoID == Entidade.AvaliacaoID);

            if (Entidade.SituacaoValorID != 0)
                predicado = predicado.And(e => e.SituacaoValorID == Entidade.SituacaoValorID);

            if (!string.IsNullOrEmpty(Entidade.Descricao))
                predicado = predicado.And(x => x.Descricao.Contains(Entidade.Descricao));

            if (Entidade.TipoAvaliacaoID > 0)
                predicado = predicado.And(x => x.TipoAvaliacaoID == Entidade.TipoAvaliacaoID);
           
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        protected override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Entidade.Descricao))
            {
                AdicionarMensagem("Informe a Descrição da avaliação!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.DataInicial == new DateTime())
            {
                AdicionarMensagem("Informe a Data Inicial!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.DataFinal == new DateTime())
            {
                AdicionarMensagem("Informe a Data Final!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.DataFinal < Entidade.DataInicial)
            {
                AdicionarMensagem("A Data Inicial não pode ser maior que a Data Final!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.DataInicial < Today)
            {
                AdicionarMensagem($"A Data Inicial não pode ser menor que {Today}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.DataInicial.Year != Now.Year || Entidade.DataFinal.Year != Now.Year)
            {
                AdicionarMensagem($"A Data Inicial e Final deve pertencer ao ano de {Now.Year}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.TipoAvaliacaoID == 0)
            {
                AdicionarMensagem("Informe o Tipo da Avaliação!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }
        
        public bool PodeAvaliar(int id)
        {
            if (!PodeAlterar(id))
                return EhValido;

            PodeAvaliar(Entidade);
            return EhValido;
        }
        
        public bool PodeAvaliar(Avaliacao avaliacao)
        {            
            if (Today < avaliacao.DataInicial.Date)
            {
                AdicionarMensagem($"Esta avaliação ainda não está liberada para ser avaliada! (Data Inicial: {avaliacao.DataInicial.Date.ToShortDateString()}) (Data Final: {avaliacao.DataFinal.Date.ToShortDateString()})", 
                                  ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (avaliacao.DataFinal.Date < Today)
            {
                AdicionarMensagem($"Esta avaliação já passou do prazo para ser respondida! (Data Inicial: {avaliacao.DataInicial.Date.ToShortDateString()}) (Data Final: {avaliacao.DataFinal.Date.ToShortDateString()})",
                                  ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }
            
            return EhValido;
        }

        public bool PodeAlterar(int id)
        {
            Entidade = Obter(id);
            if (Entidade == null)
            {
                AdicionarMensagem("Avaliação não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (!Entidade.PodeAlterar)
            {
                AdicionarMensagem($"A avaliação não pode ser alterada, pois a mesma está {Entidade.SituacaoValorID.Descricao()}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }

        public bool ExisteRelatorio()
        {
            var avaliacao = Obter(EntidadeRelatorio.AvaliacaoID);

            if (avaliacao == null)
            {
                AdicionarMensagem("Avaliação não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (avaliacao.ParesAvaliacao.All(x => x.AvaliacaoPessoaID != EntidadeRelatorio.AvaliacaoPessoaID))
            {
                AdicionarMensagem("Você não tem permissão para acessar essa avaliação!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (Today > avaliacao.DataFinal.Date) return EhValido;

            AdicionarMensagem("Só é permitido imprimir a avaliação após a data final! Data final: " + avaliacao.DataFinal.Date.ToShortDateString(), ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            return EhValido = false;
        }

        public EmissorDeRelatorio EmitirRelatorio()
        {
            var relatorio = new EmissorDeRelatorio();
            relatorio.AdicionarParametro("AvaliacaoPessoaID", EntidadeRelatorio.AvaliacaoPessoaID.ToString());
            relatorio.Formato = EntidadeRelatorio.Formato;
            relatorio.Arquivo = UrlRelatorio;
            return relatorio;
        }
    }
}