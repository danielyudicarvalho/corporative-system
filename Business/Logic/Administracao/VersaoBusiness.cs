using System;
using System.Linq;
using Business.Architecture;
using Commons.Util;
using Domain.Logic.Entities.Administracao;
using Repository.Logic.Modules.Administracao;
using Repository.Logic.Modules.IAdministracao;
using System.Linq.Expressions;
using System.Transactions;
using Business.Logic.Cadastro;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Administracao;
using LinqKit;

namespace Business.Logic.Administracao
{
    public class VersaoBusiness : BaseBusiness<Versao>
    {
        private readonly IVersaoRepository repository;
        private readonly AnexoBusiness anexoBusiness;

        private Expression<Func<Versao, bool>> predicado;

        public IQueryable<Versao> Versoes { get; set; }

        public VersaoBusiness()
        {
            repository = new VersaoRepository();
            anexoBusiness = new AnexoBusiness();
        }

        public Versao Obter(int id)
        {
            return repository.Obter(x => x.VersaoID == id);
        }

        public bool ExisteVersaoAtivaDoSistema()
        {
            return repository.Existe(x => x.SituacaoValorID == ESituacao.ATIVO && x.TipoVersaoValorID == ETipoVersao.VERSÃO_DO_SISTEMA);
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
                Versoes = repository.ObterUtlilizandoPredicadoPaginandoDecrescente(predicado, r => r.VersaoID, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<Versao>();
            predicado = c => true;

            if (Entidade.DataCadastro != new DateTime())
                predicado = predicado.And(e => e.DataCadastro >= Entidade.DataCadastro);

            if (Entidade.DataAtualizacao != null && Entidade.DataAtualizacao != new DateTime())
            {
                var dataFinal = Entidade.DataAtualizacao.Value.AddDays(1);
                predicado = predicado.And(e => e.DataCadastro < dataFinal);
            }

            if (!string.IsNullOrEmpty(Entidade.NomeVersao))
                predicado = predicado.And(e => e.NomeVersao.Contains(Entidade.NomeVersao));

            if (Entidade.SituacaoValorID != 0)
                predicado = predicado.And(e => e.SituacaoValorID == Entidade.SituacaoValorID);

            if (Entidade.TipoVersaoValorID != 0)
                predicado = predicado.And(e => e.TipoVersaoValorID == Entidade.TipoVersaoValorID);
        }

        public void InserirEditar(string nomeBanco)
        {
            if (!EstadoValido()) return;

            if (Entidade.VersaoID == 0)
                Inserir(nomeBanco);
            else
                Editar();
        }

        private void Inserir(string nomeBanco)
        {
            using (var transacao = new TransactionScope())
            {
               Entidade.ConfigurarCadastro(UsuarioLogado.UsuarioID);

                EhValido = repository.Inserir(Entidade);
                if (EhValido)
                {
                    if (Entidade.Anexo != null)
                    {
                        Entidade.ConfiguraCadastroAnexo();

                        anexoBusiness.UsuarioLogado = UsuarioLogado;
                        anexoBusiness.Entidade = Entidade.Anexo;

                        anexoBusiness.Inserir(nomeBanco);

                        if (!anexoBusiness.EhValido)
                        {
                            AdicionarMensagens(anexoBusiness.ObterMensagens());
                            EhValido = false;
                        }
                        else
                        {
                            Entidade.SumarioAnexoID = anexoBusiness.Entidade.SumarioAnexo.SumarioAnexoID;
                            EhValido = repository.Atualizar(Entidade);
                        }

                    }
                }

                if (EhValido)
                {
                    AdicionarMensagem("Versão cadastrada com sucesso.", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                {
                    AdicionarMensagem("Não foi possível cadastrar a versão.", ETipoMensagem.ERRO);
                    EhValido = false;
                    transacao.Dispose();
                }
            }
        }

        private void Editar()
        {
            var versao = repository.Obter(x => x.VersaoID == Entidade.VersaoID);

            if(versao == null)
            {
                AdicionarMensagem("Versão não encontrada.", ETipoMensagem.ERRO);
                EhValido = false;
                return;
            }

            Entidade.ConfiguraEdicao(versao,UsuarioLogado.UsuarioID);

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Versão atualizada com sucesso.", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível atualizar a versão.", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void AtivaInativa()
        {
            var versao = repository.Obter(x => x.VersaoID == Entidade.VersaoID);
            if (versao == null)
            {
                AdicionarMensagem("Versão não encontrada.", ETipoMensagem.ERRO);
                EhValido = false;
                return;
            }

            versao.AtivaInativa(UsuarioLogado.UsuarioID);

            var msg = versao.SituacaoValorID == ESituacao.ATIVO ? "Versão foi ativada com sucesso." : "Versão inativada com sucesso.";

            if (repository.Atualizar(versao))
                AdicionarMensagem(msg, ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível alterar a situação da versão.", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        protected override bool EstadoValido()
        {
            EhValido = Entidade.EstadoValido();
            if (!EhValido)
                AdicionarMensagens(Entidade.ObterMensagens());

            return EhValido;
        }
    }
}
