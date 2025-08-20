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
    public class AtividadeFiscalizadaBusiness : BaseBusiness<AtividadeFiscalizada>
    {
        private readonly IAtividadeFiscalizadaRepository repository;
        private Expression<Func<AtividadeFiscalizada, bool>> predicado;
        public IQueryable<AtividadeFiscalizada> Atividades { get; set; }

        public AtividadeFiscalizadaBusiness()
        {
            repository = new AtividadeFiscalizadaRepository();
        }

        public void Obter(int id)
        {
            Entidade = repository.Obter(x => x.AtividadeFiscalizadaID == id);
        }

        public AtividadeFiscalizada ObterPendente(int id)
        {
            return repository.Obter(x => x.AtividadeFiscalizadaID == id && x.SituacaoValorID == ESituacaoAtividadeFiscalizada.PENDENTE);
        }

        public IQueryable<AtividadeFiscalizada> ObterAtividadesAtivas()
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacaoAtividadeFiscalizada.ATIVO);
        }

        public bool ExisteAtividadeAtiva(string descricao)
        {
            return repository.Existe(x => x.Descricao.Equals(descricao) &&
                                          x.SituacaoValorID == ESituacaoAtividadeFiscalizada.ATIVO);
        }

        public void Inserir()
        {
            if (!EstadoValido())
                return;

            if (ExisteAtividadeAtiva(Entidade.Descricao.Trim()))
            {
                AdicionarMensagem("Esta Atividade já foi cadastrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            Entidade.DataCadastro = DateTime.Now;
            Entidade.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            Entidade.SituacaoValorID = ESituacaoAtividadeFiscalizada.PENDENTE;

            if (repository.Inserir(Entidade))
                AdicionarMensagem("Atividade cadastrada com sucesso.", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cadastrar a Atividade!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void Editar()
        {
            if (!EstadoValido())
                return;

            var atividade = ObterPendente(Entidade.AtividadeFiscalizadaID);

            if (atividade == null)
            {
                AdicionarMensagem("Atividade não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            Entidade.UsuarioCadastroID = atividade.UsuarioCadastroID;
            Entidade.DataCadastro = atividade.DataCadastro;
            Entidade.SituacaoValorID = atividade.SituacaoValorID;
            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;
            Entidade.UsuarioLogado = UsuarioLogado;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Atividade editada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível editar a Atividade!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void Cancelar(int id)
        {
            Obter(id);

            if (Entidade == null)
            {
                AdicionarMensagem("Atividade não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;
            Entidade.SituacaoValorID = ESituacaoAtividadeFiscalizada.CANCELADO;
            Entidade.UsuarioLogado = UsuarioLogado;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Atividade cancelada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cancelar a Atividade!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void Ativar(int id)
        {
            Obter(id);

            if (Entidade == null)
            {
                AdicionarMensagem("Atividade não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }
            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;
            Entidade.SituacaoValorID = ESituacaoAtividadeFiscalizada.ATIVO;
            Entidade.UsuarioLogado = UsuarioLogado;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Atividade ativada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível ativar a Atividade!", ETipoMensagem.ERRO);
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
                Atividades = repository.ObterUtlilizandoPredicadoPaginandoCrescente(predicado, r => r.Descricao, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<AtividadeFiscalizada>();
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
                AdicionarMensagem("Informe a Atividade!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }
    }
}