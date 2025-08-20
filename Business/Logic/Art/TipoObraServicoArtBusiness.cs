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

    public class TipoObraServicoArtBusiness : BaseBusiness<TipoObraServicoArt>
    {
        private readonly ITipoObraServicoArtRepository repository;
        private readonly IAreaRepository _areaRepository;
        private Expression<Func<TipoObraServicoArt, bool>> predicado;
        public IQueryable<TipoObraServicoArt> TiposObraServicoArts { get; set; }

        public TipoObraServicoArtBusiness()
        {
            repository = new TipoObraServicoArtRepository();
            _areaRepository = new AreaRepository();
        }

        public void Inserir()
        {
            if (!EstadoValido()) return;

            Entidade.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            Entidade.DataCadastro = DateTime.Now;
            Entidade.SituacaoValorID = ESituacaoTipoObraServicoArt.PENDENTE;

            if (repository.Inserir(Entidade))
                AdicionarMensagem("Obra/Serviço ou complemento cadastrado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cadastrar Obra/Serviço ou complemento", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void Editar()
        {
            if (!EstadoValido()) return;

            var g = repository.Obter(x => x.GrupoArtID == Entidade.GrupoArtID);

            if (g == null)
            {
                AdicionarMensagem("Obra/Serviço ou complemento não encontrado.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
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
                AdicionarMensagem("Obra/Serviço ou complemento editado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível editar Obra/Serviço ou complemento!", ETipoMensagem.ERRO);
                EhValido = false;
            }

        }

        public void Cancelar(int id)
        {
            Entidade = ObterPorID(id);

            if (Entidade == null)
            {
                AdicionarMensagem("Obra/Serviço ou complemento não encontrado.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }
            if (string.IsNullOrEmpty(Entidade.NumeroDecisao))
            {
                AdicionarMensagem("Obra/Serviço ou complemento não pode ser cancelado, pois veio do CONFEA.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }


            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;
            Entidade.SituacaoValorID = ESituacaoTipoObraServicoArt.CANCELADO;
            Entidade.UsuarioLogado = UsuarioLogado;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Obra/Serviço ou complemento cancelado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cancelar Obra/Serviço ou complemento!", ETipoMensagem.ERRO);
                EhValido = false;
            }

        }

        public void Ativar(int id)
        {
            Entidade = ObterPorID(id);

            if (Entidade == null || Entidade.UsuarioCadastroID == 1)
            {
                AdicionarMensagem("Obra/Serviço ou complemento não encontrado.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }
            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;
            Entidade.SituacaoValorID = ESituacaoTipoObraServicoArt.ATIVO;
            Entidade.UsuarioLogado = UsuarioLogado;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Obra/Serviço ou complemento ativado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível ativar Obra/Serviço ou complemento!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public TipoObraServicoArt ObterPorID(int tipoObraServicoArtID)
        {
            return repository.ObterPorID(tipoObraServicoArtID);
        }

        public IQueryable<TipoObraServicoArt> ObterTodosTiposObraServico(int grupoArtID)
        {
            return repository.ObterSomente(x => x.GrupoArtID == grupoArtID && x.TipoObraServicoArtPaiID == null && x.SituacaoValorID == ESituacaoTipoObraServicoArt.ATIVO).OrderBy(u => u.Descricao);
        }

        public IQueryable<TipoObraServicoArt> ObterTodosComplementos(int tipoObraServicoArtID)
        {
            return repository.ObterSomente(x => x.TipoObraServicoArtPaiID == tipoObraServicoArtID && x.SituacaoValorID == ESituacaoTipoObraServicoArt.ATIVO).OrderBy(u => u.Descricao);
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
                TiposObraServicoArts = repository.ObterUtlilizandoPredicadoPaginandoCrescente(predicado, r => r.Descricao, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<TipoObraServicoArt>();
            predicado = c => true;
            if (!string.IsNullOrEmpty(Entidade.Descricao))
                predicado = predicado.And(e => e.Descricao.Contains(Entidade.Descricao));

            if (Entidade.SituacaoValorID != 0)
                predicado = predicado.And(e => e.SituacaoValorID == Entidade.SituacaoValorID);

            if (Entidade.TipoObraServicoArtPai != null)
                predicado = predicado.And(e => e.TipoObraServicoArtPai == Entidade.TipoObraServicoArtPai);

            if (Entidade.GrupoArtID != 0)
                predicado = predicado.And(e => e.GrupoArtID == Entidade.GrupoArtID);

            if (Entidade.AreaID != null)
                predicado = predicado.And(e => e.AreaID == Entidade.AreaID);

            if (!string.IsNullOrEmpty(Entidade.NumeroDecisao))
                predicado = predicado.And(e => e.NumeroDecisao.Equals(Entidade.NumeroDecisao));

        }

        protected override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Entidade.Descricao))
            {
                AdicionarMensagem("Informe a descrição.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.GrupoArtID == 0)
            {
                AdicionarMensagem("Informe o Subgrupo.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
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