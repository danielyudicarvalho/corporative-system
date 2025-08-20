using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Business.Architecture;
using Commons.Util;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Receituario;
using LinqKit;
using Repository.Logic.Modules.IReceiturario;
using Repository.Logic.Modules.Receituario;

namespace Business.Logic.Receiturario
{
    public class ProdutoComercialBusiness : BaseBusiness<ProdutoComercial>
    {
        private readonly IProdutoComercialRepository repository;

        private Expression<Func<ProdutoComercial, bool>> predicado;
        public IQueryable<ProdutoComercial> Produtos { get; set; }

        public ProdutoComercialBusiness()
        {
            repository = new ProdutoComercialRepository();
        }

        public void Inserir()
        {
            if (!EstadoValido()) return;


            if (repository.Existe(x => x.Nome == Entidade.Nome && x.SituacaoValorID != ESituacao.CANCELADO))
            {
                AdicionarMensagem("Já existe esse produto " + Entidade.Nome + " cadastrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            var unidades = Entidade.Unidades;
            var classes = Entidade.ClasseAgronomicas;
            Entidade.Unidades = new List<UnidadeMedidaAgrotoxico>();
            Entidade.ClasseAgronomicas = new List<ClasseAgronomica>();
            var unidadeBusiness = new UnidadeMedidaAgrotoxicoBusiness();
            var classeBusiness = new ClasseAgronomicaBusiness();

            foreach (var un in unidades)
                Entidade.Unidades.Add(unidadeBusiness.Obter(un.CodigoUnidadeMedidaIagroID));

            foreach (var cl in classes)
                Entidade.ClasseAgronomicas.Add(classeBusiness.Obter(cl.CodigoClasseIagroID));

            Entidade.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            Entidade.DataCadastro = DateTime.Now;
            Entidade.SituacaoValorID = ESituacao.PENDENTE;

            if (repository.Inserir(Entidade))
                AdicionarMensagem("Produto comercial cadastrado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cadastrar o produto comercial.", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void Editar()
        {
            if (!EstadoValido()) return;

            var produto = repository.Obter(x => x.CodigoProdutoIagroID == Entidade.CodigoProdutoIagroID);

            if (produto == null)
            {
                AdicionarMensagem("Produto comercial não encontrado.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            var unidadeBusiness = new UnidadeMedidaAgrotoxicoBusiness();
            var classeBusiness = new ClasseAgronomicaBusiness();

            var unidades = Entidade.Unidades.Select(x => x.CodigoUnidadeMedidaIagroID).ToList();
            var classes = Entidade.ClasseAgronomicas.Select(x => x.CodigoClasseIagroID).ToList();


            foreach (var un in unidades.Where(un => produto.Unidades.All(x => x.CodigoUnidadeMedidaIagroID != un)))
                produto.Unidades.Add(unidadeBusiness.Obter(un));

            foreach (var un in new List<UnidadeMedidaAgrotoxico>(produto.Unidades.Where(x => !unidades.Contains(x.CodigoUnidadeMedidaIagroID))))
                produto.Unidades.Remove(un);

            foreach (var cl in classes.Where(cl => produto.ClasseAgronomicas.All(x => x.CodigoClasseIagroID != cl)))
                produto.ClasseAgronomicas.Add(classeBusiness.Obter(cl));

            foreach (var cl in new List<ClasseAgronomica>(produto.ClasseAgronomicas.Where(x=> !classes.Contains(x.CodigoClasseIagroID))))
                produto.ClasseAgronomicas.Remove(cl);


            produto.Nome = Entidade.Nome;
            produto.NumeroRegistro = Entidade.NumeroRegistro;
            produto.CodigoClasseToxicologicaIagroID = Entidade.CodigoClasseToxicologicaIagroID;
            produto.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            produto.DataAtualizacao = DateTime.Now;
            produto.UsuarioLogado = UsuarioLogado;

            if (repository.Atualizar(produto))
                AdicionarMensagem("Produto comercial editado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível editar o produto comercial!", ETipoMensagem.ERRO);
                EhValido = false;
            }

        }

        public void Cancelar(int id)
        {
            Entidade = repository.Obter(x => x.CodigoProdutoIagroID == id);

            if (Entidade == null)
            {
                AdicionarMensagem("Produto comercial não encontrado.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (Entidade.UsuarioCadastroID == 1)
            {
                AdicionarMensagem("Produto comercial não pode ser cancelado, pois veio da ADAPAR.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }


            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;
            Entidade.SituacaoValorID = ESituacao.CANCELADO;
            Entidade.UsuarioLogado = UsuarioLogado;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Produto comercial cancelado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cancelar produto comercial!", ETipoMensagem.ERRO);
                EhValido = false;
            }

        }

        public void Ativar(int id)
        {
            Entidade = repository.Obter(x => x.CodigoProdutoIagroID == id);

            if (Entidade == null || Entidade.UsuarioCadastroID == 1)
            {
                AdicionarMensagem("Produto comercial não encontrado.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }
            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;
            Entidade.SituacaoValorID = ESituacao.ATIVO;
            Entidade.UsuarioLogado = UsuarioLogado;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Produto comercial ativado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível ativar o produto comercial!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public ProdutoComercial Obter(int id)
        {
            return repository.Obter(x => x.CodigoProdutoIagroID == id);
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
                Produtos = repository.ObterUtlilizandoPredicadoPaginandoCrescente(predicado, r => r.Nome, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<ProdutoComercial>();
            predicado = c => true;
            if (!string.IsNullOrEmpty(Entidade.Nome))
                predicado = predicado.And(e => e.Nome.Contains(Entidade.Nome));

            if (!string.IsNullOrEmpty(Entidade.NumeroRegistro))
                predicado = predicado.And(e => e.Nome.Equals(Entidade.NumeroRegistro));

            if (Entidade.SituacaoValorID != 0)
                predicado = predicado.And(e => e.SituacaoValorID == Entidade.SituacaoValorID);

        }

        public IQueryable<ProdutoComercial> ObterTodosAtivos()
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO).OrderBy(x => x.Nome);
        }
        public IQueryable<ProdutoComercial> ObterTodosPorDiagnostico(int diagnosticoID)
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO &&
            x.ProdutoCulturaDiagnosticos.Any(_ => _.CodigoDiagnosticoIagroID == diagnosticoID && _.SituacaoValorID == ESituacao.ATIVO)).OrderBy(x => x.Nome);
        }

        protected override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Entidade.Nome))
            {
                AdicionarMensagem("Informe o nome.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.CodigoClasseToxicologicaIagroID == 0)
            {
                AdicionarMensagem("Informe a classe toxicológica.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (!Entidade.Unidades.Any())
            {
                AdicionarMensagem("Informe ao menos uma unidade de medida.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (!Entidade.ClasseAgronomicas.Any())
            {
                AdicionarMensagem("Informe ao menos uma classe agronômica.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }


            return EhValido;
        }
    }
}
