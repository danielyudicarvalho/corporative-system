namespace Business.Logic.Cadastro.Avaliacao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.Avaliacao;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Cadastro.Poco.Avaliacao;
    using LinqKit;
    using Repository.Logic.Modules.Cadastro.Avaliacao;
    using Repository.Logic.Modules.ICadastro.Avaliacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Transactions;
    using static System.DateTime;

    public class AvaliacaoPessoaBusiness : BaseBusiness<AvaliacaoPessoa>
    {
        private readonly IAvaliacaoPessoaRepository repository;
        private readonly PessoaFisicaBusiness pessoaFisicaBusiness;
        public CadastrarParAvaliacao Pares { get; set; }
        public Avaliacao Avaliacao { get; set; }

        private Expression<Func<AvaliacaoPessoa, bool>> predicado;
        public IQueryable<AvaliacaoPessoa> AvaliacoesPessoas { get; set; }

        public AvaliacaoPessoaBusiness()
        {
            repository = new AvaliacaoPessoaRepository();
            pessoaFisicaBusiness = new PessoaFisicaBusiness();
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
                var inicioPesquisa = PaginaAtual > 0 ? (PaginaAtual - 1) * (int)ELimite.MAXIMO_POR_PAGINA : 0;
                AvaliacoesPessoas = repository.ObterUtlilizandoPredicadoPaginandoDecrescente(predicado, r => r.AvaliacaoID, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<AvaliacaoPessoa>();
            predicado = c => true;
            Entidade = new AvaliacaoPessoa {PessoaAvaliadorID = UsuarioLogado.PessoaID};
            predicado = predicado.And(e => e.PessoaAvaliadorID == Entidade.PessoaAvaliadorID);
            predicado = predicado.And(e => e.Avaliacao.SituacaoValorID == ESituacaoAvaliacao.ATIVO);
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        public AvaliacaoPessoa Obter(int id)
        {
            return repository.Obter(x => x.AvaliacaoPessoaID == id);
        }

        public void ObterAvaliacaoPessoa(int id)
        {
            Entidade = repository.Obter(x => x.AvaliacaoPessoaID == id);
        }

        public bool ExisteAvaliacaoPendente(int pessoaID)
        {
           return repository.Existe(x => x.PessoaAvaliadorID == pessoaID
                                   && x.Avaliacao.SituacaoValorID == ESituacaoAvaliacao.ATIVO
                                   && x.Avaliacao.DataInicial <= Today
                                   && x.Avaliacao.DataFinal >= Today
                                   && x.RespostasPares.All(r => r.AvaliacaoPessoaID != x.AvaliacaoPessoaID));
        }

        protected override bool EstadoValido()
        {
            throw new System.NotImplementedException();
        }

        public void Inserir()
        {
            if (!EstadoValidoCadastrarEditarPar())
                return;

            using (var transacao = new TransactionScope())
            {
                var avaliador = (PessoaFisica)pessoaFisicaBusiness.Obter(Pares.PessoaAvaliadorID.Value);
                foreach (var avaliadoID in Pares.PessoaAvaliadoID)
                {
                    var par = new AvaliacaoPessoa
                    {
                        AvaliacaoID = Pares.AvaliacaoID.Value,
                        PessoaAvaliadorID = Pares.PessoaAvaliadorID.Value,
                        PessoaAvaliadoID = avaliadoID,
                        UsuarioLogado = UsuarioLogado
                    };

                    EhValido = repository.Inserir(par);
                    if (EhValido)
                    {
                        par.Avaliador = avaliador;
                        par.Avaliado = (PessoaFisica)pessoaFisicaBusiness.Obter(par.PessoaAvaliadoID);
                    }
                    else
                        break;
                }

                if (EhValido)
                    transacao.Complete();
            }

            if (EhValido)
                AdicionarMensagem("Par(es) cadastrado(s) com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível cadastrar o(s) par(es)!", ETipoMensagem.ERRO);
        }

        public void Editar()
        {
            if (!EstadoValidoCadastrarEditarPar(true))
                return;

            using (var transacao = new TransactionScope())
            {
                Avaliacao = Pares.Avaliacao;
                RemoverAvaliador(Pares.PessoaAvaliadorID.Value);
                if (EhValido)
                {
                    LimparMensagem(ETipoMensagem.SUCESSO);
                    var avaliador = (PessoaFisica)pessoaFisicaBusiness.Obter(Pares.PessoaAvaliadorID.Value);
                    foreach (var avaliadoID in Pares.PessoaAvaliadoID)
                    {
                        var par = new AvaliacaoPessoa
                        {
                            AvaliacaoID = Pares.AvaliacaoID.Value,
                            PessoaAvaliadorID = Pares.PessoaAvaliadorID.Value,
                            PessoaAvaliadoID = avaliadoID,
                            UsuarioLogado = UsuarioLogado
                        };

                        EhValido = repository.Inserir(par);

                        if (EhValido)
                        {
                            par.Avaliador = avaliador;
                            par.Avaliado = (PessoaFisica)pessoaFisicaBusiness.Obter(par.PessoaAvaliadoID);
                        }
                        else
                            break;
                    }
                }

                if (EhValido)
                    transacao.Complete();
            }

            if (EhValido)
                AdicionarMensagem("Alterações salvas com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível salvar as alterações!", ETipoMensagem.ERRO);
        }

        public void RemoverAvaliado(int avaliacaoPessoaID)
        {
            if (!PodeRemoverValiadoAvaliador(avaliacaoPessoaID, true)) return;

            Entidade = repository.Obter(x => x.AvaliacaoPessoaID == avaliacaoPessoaID);

            if (Entidade == null)
            {
                EhValido = false;
                AdicionarMensagem("Não foi possível localizar a(o) avaliada(o)!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            var nomeAValido = Entidade.Avaliado.Nome;
            Entidade.UsuarioLogado = UsuarioLogado;
            EhValido = repository.Remover(Entidade);
            if (EhValido)
                AdicionarMensagem($"Avaliada(o) {nomeAValido} removida(o) com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem($"Não foi possível remover a(o) avaliada(o) {nomeAValido}!", ETipoMensagem.ERRO);
        }

        public void RemoverAvaliador(int avaliadorID)
        {
            if (!PodeRemoverValiadoAvaliador(avaliadorID)) return;

            var lista = repository.ObterSomente(x => x.AvaliacaoID == Avaliacao.AvaliacaoID && x.PessoaAvaliadorID == avaliadorID).AsEnumerable().Select(x => x.AvaliacaoPessoaID);
            if (!lista.Any())
            {
                EhValido = false;
                AdicionarMensagem("Não foi possível localizar a(o) avaliador(a)!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            var nomeAvaliador = string.Empty;
            using (var transacao = new TransactionScope())
            {
                foreach (var item in lista)
                {
                    var par = repository.Obter(x => x.AvaliacaoPessoaID == item);
                    nomeAvaliador = par.Avaliador.Nome;
                    par.UsuarioLogado = UsuarioLogado;
                    var removeu = repository.Remover(par);
                    EhValido = EhValido ? removeu : EhValido;
                }

                if (EhValido)
                    transacao.Complete();
            }

            if (EhValido)
                AdicionarMensagem($"Avaliador(a) {nomeAvaliador} removida(o) com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem($"Não foi possível remover a(o) avaliador(a) {nomeAvaliador}!", ETipoMensagem.ERRO);
        }

        private bool PodeRemoverValiadoAvaliador(int avaliadoOuAvaliadorPessoaID, bool ehAvaliado = false)
        {
            if (avaliadoOuAvaliadorPessoaID == 0)
            {
                EhValido = false;
                AdicionarMensagem($"Informe a(o) {(ehAvaliado ? "avaliada(o)" : "avaliador(a)")}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }

            if (Avaliacao == null)
            {
                EhValido = false;
                AdicionarMensagem("Informe a avaliação!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido;
            }

            if (!Avaliacao.PodeAlterar)
            {
                EhValido = false;
                AdicionarMensagem($"Não é permitido excluir a(o) {(ehAvaliado ? "avaliada(o)" : "avaliador(a)")} de uma avaliação que não esteja ATIVA!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }

            return EhValido;
        }

        private bool ExisteParCadastrado(int avaliacaoID, int avaliadorID, int avaliadoID)
        {
            return repository.Existe(x => x.AvaliacaoID == avaliacaoID && x.PessoaAvaliadorID == avaliadorID && x.PessoaAvaliadoID == avaliadoID);
        }

        private bool EstadoValidoCadastrarEditarPar(bool edicao = false)
        {
            if (Pares == null)
            {
                EhValido = false;
                AdicionarMensagem("Informe ao menus um Par!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido;
            }

            if (!Pares.AvaliacaoID.HasValue || Pares.AvaliacaoID == 0)
            {
                EhValido = false;
                AdicionarMensagem("Informe a avaliação!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
            else
            {
                if (Avaliacao == null)
                {
                    EhValido = false;
                    AdicionarMensagem("Informe a avaliação!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return EhValido;
                }

                if (!Avaliacao.PodeAlterar)
                {
                    EhValido = false;
                    AdicionarMensagem("Não é permitido associar pares de uma avaliação que não esteja ATIVA!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                }
            }

            if (!Pares.PessoaAvaliadorID.HasValue || Pares.PessoaAvaliadorID == 0)
            {
                EhValido = false;
                AdicionarMensagem("Informe a(o) Avaliador(a)!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }

            if (!Pares.PessoaAvaliadoID.Any())
            {
                EhValido = false;
                AdicionarMensagem("Informe ao menos um(a) Avaliada(o)!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
            else if (EhValido && !edicao)
            {
                foreach (var avaliadoID in Pares.PessoaAvaliadoID)
                {
                    if (ExisteParCadastrado(Pares.AvaliacaoID.Value, Pares.PessoaAvaliadorID.Value, avaliadoID))
                    {
                        var avalidor = pessoaFisicaBusiness.Obter(Pares.PessoaAvaliadorID.Value);
                        var avalido = pessoaFisicaBusiness.Obter(avaliadoID);
                        EhValido = false;
                        AdicionarMensagem($"Já existe um par cadastro com a(o) avalidor(a) {avalidor.Nome} e a(o) avalida(o) {avalido.Nome} para esta avaliação!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    }
                }
            }

            return EhValido;
        }

        public List<AvaliacaoRespostaPessoa> CarregarPerguntas(AvaliacaoPessoa avaliacaoPessoa, List<AvaliacaoRespostaPessoa> listaRespondida, bool carregarRespostasAtivas)
        {
            var lista = new List<AvaliacaoRespostaPessoa>();

            foreach (var pergunta in avaliacaoPessoa.Avaliacao
                                                    .AvaliacaoPerguntas
                                                    .OrderBy(ap => ap.TipoCompetenciaValorID)
                                                    .Where(ap => ap.Pergunta.SituacaoValorID == ESituacao.ATIVO)
                                                    .Select(ap => ap.Pergunta))
            {
                var arp = new AvaliacaoRespostaPessoa();
                arp.PerguntaID = pergunta.PerguntaID;

                if (carregarRespostasAtivas)
                    pergunta.Respostas = pergunta.Respostas.Where(x => x.SituacaoValorID == ESituacao.ATIVO).ToList();

                arp.Pergunta = pergunta;

                // se passou lista da tela, preenche com a resposta caso o usuário tenha selecionado
                if (listaRespondida != null)
                {
                    var perguntaTela = listaRespondida.FirstOrDefault(pt => pt.PerguntaID == pergunta.PerguntaID);
                    if (perguntaTela != null)
                    {
                        var resposta = pergunta.Respostas.FirstOrDefault(x => x.RespostaID == perguntaTela.RespostaID);
                        if (resposta != null)
                            arp.RespostaID = resposta.RespostaID;
                    }

                }

                lista.Add(arp);
            }

            return lista;
        }

        public bool PodeAvaliarPessoa(int id)
        {
            ObterAvaliacaoPessoa(id);
            if (Entidade == null)
            {
                AdicionarMensagem("Avaliação da Pessoa não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (Entidade.PessoaAvaliadorID != UsuarioLogado.PessoaID)
            {
                AdicionarMensagem("Essa avaliação não pertence a você! Você não tem permissão para responder a avaliação de outra pessoa!",
                                  ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            var avaliacaoBusiness = new AvaliacaoBusiness(); // rever essa chamada depois
            EhValido = avaliacaoBusiness.PodeAvaliar(Entidade.Avaliacao);
            if (!EhValido)
                AdicionarMensagens(avaliacaoBusiness.ObterMensagens());

            return EhValido;
        }

        private bool ValidarAvaliacaoPessoa()
        {
            if (Entidade.RespostasPares == null || !Entidade.RespostasPares.Any())
            {
                AdicionarMensagem("Informe as respostas!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (Entidade.RespostasPares.Any(r => r.RespostaID == 0))
            {
                AdicionarMensagem("A avaliação deve ser respondida completamente para ser salva!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EhValido;
        }

        public void AvaliarPessoa(AvaliacaoPessoa AvaliacaoPessoa)
        {
            if (!PodeAvaliarPessoa(AvaliacaoPessoa.AvaliacaoPessoaID))
                return;

            // preenche as respostas
            if (Entidade.RespostasPares.Any())
                EditarRespostas(AvaliacaoPessoa);
            else
            {
                var respostas = MontarRespostas(AvaliacaoPessoa);
                foreach (var item in respostas)
                    Entidade.RespostasPares.Add(item);
            }

            if (!ValidarAvaliacaoPessoa())
                return;

            EhValido = repository.Atualizar(Entidade);

            if (EhValido)
                AdicionarMensagem("Avaliação salva com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Erro ao salvar a avaliação!", ETipoMensagem.ERRO);
        }

        private void EditarRespostas(AvaliacaoPessoa AvaliacaoPessoa)
        {
            var dataOperacao = Now;

            foreach (var respostaBanco in Entidade.RespostasPares)
            {
                var respostaTela = AvaliacaoPessoa.RespostasPares.First(x => x.PerguntaID == respostaBanco.PerguntaID);
                if (respostaBanco.Pergunta.Respostas.Any(x => x.RespostaID == respostaTela.RespostaID))
                    respostaBanco.RespostaID = respostaTela.RespostaID;
                else
                    respostaBanco.RespostaID = 0;

                respostaBanco.DataAtualizacao = dataOperacao;
                respostaBanco.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            }
        }

        private List<AvaliacaoRespostaPessoa> MontarRespostas(AvaliacaoPessoa AvaliacaoPessoa)
        {
            var dataOperacao = Now;
            var listaNova = CarregarPerguntas(Entidade, AvaliacaoPessoa.RespostasPares.ToList(), false);

            listaNova.ToList().ForEach(x =>
            {
                x.DataCadastro = dataOperacao;
                x.UsuarioCadastroID = UsuarioLogado.UsuarioID;
                x.SituacaoValorID = ESituacao.ATIVO;
            });

            return listaNova;
        }
    }
}