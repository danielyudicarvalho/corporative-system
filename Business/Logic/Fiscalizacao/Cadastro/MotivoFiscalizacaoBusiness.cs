namespace Business.Logic.Fiscalizacao.Cadastro
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.Cadastro;
    using LinqKit;
    using Repository.Logic.Modules.Fiscalizacao.Cadastro;
    using Repository.Logic.Modules.IFiscalizacao.Cadastro;
    using System;
    using System.Linq;
    using System.Linq.Expressions;
    public class MotivoFiscalizacaoBusiness : BaseBusiness<MotivoFiscalizacao>
    {
        private readonly IMotivoFiscalizacaoRepository repository;
        private Expression<Func<MotivoFiscalizacao, bool>> predicado;
        public IQueryable<MotivoFiscalizacao> Motivos { get; set; }

        public MotivoFiscalizacaoBusiness()
        {
            repository = new MotivoFiscalizacaoRepository();
        }

        public void Obter(int id)
        {
            Entidade = repository.Obter(x => x.MotivoFiscalizacaoID == id);
        }

        public MotivoFiscalizacao ObterPendente(int id)
        {
            return repository.Obter(x => x.MotivoFiscalizacaoID == id && x.SituacaoValorID == ESituacaoMotivoFiscalizacao.PENDENTE);
        }

        public IQueryable<MotivoFiscalizacao> ObterAtivos(ETipoMotivoFiscalizacao tipo)
        {
            return repository.ObterSomente(x => x.TipoMotivoFiscalizacaoValorID == tipo && x.SituacaoValorID == ESituacaoMotivoFiscalizacao.ATIVO).OrderBy(x => x.Descricao);
        }

        private bool ExisteMotivoDeDiferenteID(int id, ETipoMotivoFiscalizacao tipo, string descricao)
        {
            return repository.Existe(x => x.MotivoFiscalizacaoID != id && x.TipoMotivoFiscalizacaoValorID == tipo && x.Descricao.Equals(descricao));
        }

        public bool ExisteMotivo(ETipoMotivoFiscalizacao tipo, string descricao)
        {
            return repository.Existe(x => x.TipoMotivoFiscalizacaoValorID == tipo && x.Descricao.Equals(descricao));
        }

        public void Inserir()
        {
            if (!EstadoValido()) return;

            Entidade.ConfigurarCamposInsersao(UsuarioLogado.UsuarioID);

            if (repository.Inserir(Entidade))
                AdicionarMensagem("Motivo cadastrado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cadastrar o Motivo!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void Editar()
        {
            if (!EstadoValido()) return;

            var motivo = ObterPendente(Entidade.MotivoFiscalizacaoID);
            if (motivo == null)
            {
                AdicionarQuebraDeRegra("Motivo não encontrado!");
                return;
            }

            motivo.Editar(Entidade, UsuarioLogado.UsuarioID);
            motivo.UsuarioLogado = UsuarioLogado;

            if (repository.Atualizar(motivo))
                AdicionarMensagem("Motivo editado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível editar o Motivo!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        private bool PodeCancelar()
        {
            if (Entidade == null)
            {
                AdicionarMensagem("Motivo não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EhValido;
        }

        public void Cancelar(int id)
        {
            Obter(id);
            if (!PodeCancelar()) return;

            Entidade.Cancelar(UsuarioLogado.UsuarioID);
            Entidade.UsuarioLogado = UsuarioLogado;

            if (!Entidade.EhValido)
            {
                AdicionarQuebrasDeRegra(Entidade.ObterMensagens());
                return;
            }

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Motivo cancelado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cancelar o Motivo!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        private bool ValidaAtivar()
        {
            if (Entidade == null)
            {
                AdicionarMensagem("Motivo não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EhValido;
        }

        public void Ativar(int id)
        {
            Obter(id);
            if (!ValidaAtivar()) return;

            Entidade.Ativar(UsuarioLogado.UsuarioID);
            Entidade.UsuarioLogado = UsuarioLogado;

            if (!Entidade.EhValido)
            {
                AdicionarQuebrasDeRegra(Entidade.ObterMensagens());
                return;
            }

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Motivo ativado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível ativar o Motivo!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public override void ConsultarPaginacao()
        {
            PrepararParametrosDaConsulta();

            QtdtItens = ContarPaginacao();
            QtdPaginas = (QtdtItens > (int)ELimite.MAXIMO_POR_PAGINA ? (QtdtItens / (int)ELimite.MAXIMO_POR_PAGINA) : 0);

            if ((QtdtItens % (int)ELimite.MAXIMO_POR_PAGINA) > 0) QtdPaginas++;

            if (QtdtItens > 0)
            {
                int inicioPesquisa = (PaginaAtual > 0) ? (PaginaAtual - 1) * (int)ELimite.MAXIMO_POR_PAGINA : 0;
                Motivos = repository.ObterUtlilizandoPredicadoPaginandoCrescente(predicado, r => r.Descricao, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<MotivoFiscalizacao>();
            predicado = c => true;

            if (!string.IsNullOrEmpty(Entidade.Descricao))
                predicado = predicado.And(e => e.Descricao.Contains(Entidade.Descricao));

            if (Entidade.TipoMotivoFiscalizacaoValorID != 0)
                predicado = predicado.And(e => e.TipoMotivoFiscalizacaoValorID == Entidade.TipoMotivoFiscalizacaoValorID);

            if (Entidade.SituacaoValorID != 0)
                predicado = predicado.And(e => e.SituacaoValorID == Entidade.SituacaoValorID);

            if (Entidade.PermiteVisualizarMapa)
                predicado = predicado.And(e => e.PermiteVisualizarMapa == Entidade.PermiteVisualizarMapa);

        }

        protected override bool EstadoValido()
        {
            if (!Entidade.EstadoValido())
            {
                AdicionarQuebrasDeRegra(Entidade.ObterMensagens());
                return false;
            }

            Entidade.Descricao = Entidade.Descricao.Trim();
            if (Entidade.MotivoFiscalizacaoID == 0)
            {
                if (ExisteMotivo(Entidade.TipoMotivoFiscalizacaoValorID, Entidade.Descricao))
                {
                    AdicionarMensagem("Essa descrição já existe para o tipo informado! Você pode ativar esse motivo na página de manutenção!",
                                      ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return EhValido = false;
                }
            }
            else if (ExisteMotivoDeDiferenteID(Entidade.MotivoFiscalizacaoID, Entidade.TipoMotivoFiscalizacaoValorID, Entidade.Descricao))
            {
                AdicionarMensagem("Essa descrição já existe!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }


            return EhValido;
        }
    }
}