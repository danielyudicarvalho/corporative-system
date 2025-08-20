using Business.Architecture;
using Commons.Util;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Fiscalizacao.Cadastro;
using LinqKit;
using Repository.Logic.Modules.Fiscalizacao.Cadastro;
using Repository.Logic.Modules.IFiscalizacao.Cadastro;
using System;
using System.Linq;
using System.Linq.Expressions;

namespace Business.Logic.Fiscalizacao.Cadastro
{
    public class FaseExecucaoFiscalizacaoBusiness : BaseBusiness<FaseExecucaoFiscalizacao>
    {
        private readonly IFaseExecucaoFiscalizacaoRepository repository;
        private Expression<Func<FaseExecucaoFiscalizacao, bool>> predicado;
        public IQueryable<FaseExecucaoFiscalizacao> Fases { get; set; }

        public FaseExecucaoFiscalizacaoBusiness()
        {
            repository = new FaseExecucaoFiscalizacaoRepository();
        }

        public void Obter(int id)
        {
            Entidade = repository.Obter(x => x.FaseExecucaoFiscalizacaoID == id);
        }

        public FaseExecucaoFiscalizacao ObterPendente(int id)
        {
            return repository.Obter(x => x.FaseExecucaoFiscalizacaoID == id && x.SituacaoValorID == ESituacaoFaseExecucaoFiscalizada.PENDENTE);
        }

        public IQueryable<FaseExecucaoFiscalizacao> ObterFasesExecucaoAtivas()
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacaoFaseExecucaoFiscalizada.ATIVO);
        }

        public bool ExisteFaseExecucaoAtiva(string descricao)
        {
            return repository.Existe(x => x.Descricao.Equals(descricao) &&
                                          x.SituacaoValorID == ESituacaoFaseExecucaoFiscalizada.ATIVO);
        }

        public void Inserir()
        {
            if (!EstadoValido())
                return;

            if (ExisteFaseExecucaoAtiva(Entidade.Descricao.Trim()))
            {
                AdicionarMensagem("Esta Fase de Execução já foi cadastrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            Entidade.DataCadastro = DateTime.Now;
            Entidade.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            Entidade.SituacaoValorID = ESituacaoFaseExecucaoFiscalizada.PENDENTE;

            if (repository.Inserir(Entidade))
                AdicionarMensagem("Fase de Execução cadastrada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cadastrar a Fase de Execução!", ETipoMensagem.ERRO);
                EhValido = false;
            }

        }

        public void Editar()
        {
            if (!EstadoValido())
                return;

            var fase = ObterPendente(Entidade.FaseExecucaoFiscalizacaoID);

            if (fase == null)
            {
                AdicionarMensagem("Fase de Execução não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            Entidade.UsuarioCadastroID = fase.UsuarioCadastroID;
            Entidade.DataCadastro = fase.DataCadastro;
            Entidade.SituacaoValorID = fase.SituacaoValorID;
            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;
            Entidade.UsuarioLogado = UsuarioLogado;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Fase de Execução editada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível editar a Fase de Execução!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void Cancelar(int id)
        {
            Obter(id);

            if (Entidade == null)
            {
                AdicionarMensagem("Fase de Execuçao não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;
            Entidade.SituacaoValorID = ESituacaoFaseExecucaoFiscalizada.CANCELADO;
            Entidade.UsuarioLogado = UsuarioLogado;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Fase de Execução cancelada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cancelar a Fase de Execução!", ETipoMensagem.ERRO);
                EhValido = false;
            }

        }

        public void Ativar(int id)
        {
            Obter(id);

            if (Entidade == null)
            {
                AdicionarMensagem("Fase de Execução não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }
            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;
            Entidade.SituacaoValorID = ESituacaoFaseExecucaoFiscalizada.ATIVO;
            Entidade.UsuarioLogado = UsuarioLogado;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Fase de Execução ativada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível ativar a Fase de Execução!", ETipoMensagem.ERRO);
                EhValido = false;
            }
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
                Fases = repository.ObterUtlilizandoPredicadoPaginandoCrescente(predicado, r => r.Descricao, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<FaseExecucaoFiscalizacao>();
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
                AdicionarMensagem("Informe a Fase de Execução!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }
    }
}