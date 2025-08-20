namespace Business.Logic.Art
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Art.Tos;
    using LinqKit;
    using Repository.Logic.Modules.Administracao;
    using Repository.Logic.Modules.Art;
    using Repository.Logic.Modules.IAdministracao;
    using Repository.Logic.Modules.IArt;
    using System;
    using System.Linq;
    using System.Linq.Expressions;

    public class GrupoArtBusiness : BaseBusiness<GrupoArt>
    {
        private readonly IGrupoArtRepository _repository;
        private readonly IAreaRepository _areaRepository;
        private Expression<Func<GrupoArt, bool>> _predicado;
        public IQueryable<GrupoArt> GruposArt { get; set; }

        public GrupoArtBusiness()
        {
            _repository = new GrupoArtRepository();
            _areaRepository = new AreaRepository();
        }

        public void Inserir()
        {
            if (!EstadoValido()) return;

            Entidade.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            Entidade.DataCadastro = DateTime.Now;
            Entidade.SituacaoValorID = ESituacaoGrupoArt.PENDENTE;

            if (_repository.Inserir(Entidade))
                AdicionarMensagem("Grupo/Subgrupo ART cadastrado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cadastrar o Grupo/Subgrupo ART!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void Editar()
        {
            if (!EstadoValido()) return;

            var g = _repository.Obter(x => x.GrupoArtID == Entidade.GrupoArtID);
            if (g == null)
            {
                AdicionarMensagem("Grupo/Subgrupo ART não encontrado.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            Entidade.UsuarioCadastroID = g.UsuarioCadastroID;
            Entidade.DataCadastro = g.DataCadastro;
            Entidade.SituacaoValorID = g.SituacaoValorID;
            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;
            Entidade.UsuarioLogado = UsuarioLogado;

            if (_repository.Atualizar(Entidade))
                AdicionarMensagem("Grupo/Subgrupo ART editado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível editar o Grupo/Subgrupo ART!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void Cancelar(int id)
        {
            Obter(id);

            if (Entidade == null)
            {
                AdicionarMensagem("Grupo/Subgrupo ART não encontrado.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }
            if (string.IsNullOrEmpty(Entidade.NumeroDecisao))
            {
                AdicionarMensagem("Grupo/Subgrupo não pode ser cancelado, pois veio do CONFEA.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }


            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;
            Entidade.SituacaoValorID = ESituacaoGrupoArt.CANCELADO;
            Entidade.UsuarioLogado = UsuarioLogado;

            if (_repository.Atualizar(Entidade))
                AdicionarMensagem("Grupo/Subgrupo ART cancelado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cancelar o Grupo/Subgrupo ART!", ETipoMensagem.ERRO);
                EhValido = false;
            }

        }

        public void Ativar(int id)
        {
            Obter(id);

            if (Entidade == null || Entidade.UsuarioCadastroID == 1)
            {
                AdicionarMensagem("Grupo/Subgrupo ART não encontrado.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }
            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;
            Entidade.SituacaoValorID = ESituacaoGrupoArt.ATIVO;
            Entidade.UsuarioLogado = UsuarioLogado;

            if (_repository.Atualizar(Entidade))
                AdicionarMensagem("Grupo/Subgrupo ART ativado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível ativar o Grupo/Subgrupo ART!", ETipoMensagem.ERRO);
                EhValido = false;
            }

        }

        public IQueryable<GrupoArt> ObtemGrupoArtPorDescricao(string descricao)
        {
            return _repository.ObterSomente(x => x.Descricao.Contains(descricao) && x.SituacaoValorID != ESituacaoGrupoArt.CANCELADO && x.GrupoArtPaiID == null);
        }

        public IQueryable<GrupoArt> ObterTodosGrupos()
        {
            return _repository.ObterSomente(x => x.GrupoArtPaiID == null && x.SituacaoValorID == ESituacaoGrupoArt.ATIVO).OrderBy(x => x.Descricao);
        }

        public IQueryable<GrupoArt> ObterSubGrupos(int grupoArtID)
        {
            return _repository.ObterSomente(x => x.GrupoArtPaiID == grupoArtID && x.SituacaoValorID == ESituacaoGrupoArt.ATIVO).OrderBy(x => x.Descricao);
        }

        public GrupoArt ObterPorID(int grupoArtID)
        {
            return _repository.ObterPorID(grupoArtID);
        }

        public void Obter(int id)
        {
            Entidade = _repository.Obter(x => x.GrupoArtID == id);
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
                GruposArt = _repository.ObterUtlilizandoPredicadoPaginandoCrescente(_predicado, r => r.Descricao, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override int ContarPaginacao()
        {
            return _repository.ContarUtilizandoPredicado(_predicado);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            _predicado = PredicateBuilder.New<GrupoArt>();
            _predicado = c => true;
            if (!string.IsNullOrEmpty(Entidade.Descricao))
                _predicado = _predicado.And(e => e.Descricao.Contains(Entidade.Descricao));

            if (Entidade.SituacaoValorID != 0)
                _predicado = _predicado.And(e => e.SituacaoValorID == Entidade.SituacaoValorID);

            if (Entidade.GrupoArtPaiID != null)
                _predicado = _predicado.And(e => e.GrupoArtPaiID == Entidade.GrupoArtPaiID);

            if (Entidade.AreaID != null)
                _predicado = _predicado.And(e => e.AreaID == Entidade.AreaID);

            if (!string.IsNullOrEmpty(Entidade.NumeroDecisao))
                _predicado = _predicado.And(e => e.NumeroDecisao.Equals(Entidade.NumeroDecisao));

        }

        protected override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Entidade.Descricao))
            {
                AdicionarMensagem("Informe a descrição.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.AreaID == null)
            {
                AdicionarMensagem("Informe a Câmara.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            else
            {
                var area = _areaRepository.ObterPorID((int)Entidade.AreaID);
                if (area == null)
                {
                    AdicionarMensagem("Não foi possível obter a câmara", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                }
                else
                {
                    area.VerificaSeEstaComSituacao(ESituacaoArea.ATIVA);
                    if (!area.EhValido)
                    {
                        EhValido = false;
                        AdicionarMensagens(area.ObterMensagens());
                    }
                }
            }

            if (string.IsNullOrEmpty(Entidade.NumeroDecisao))
            {
                AdicionarMensagem("Informe o número da decisão.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }
    }
}