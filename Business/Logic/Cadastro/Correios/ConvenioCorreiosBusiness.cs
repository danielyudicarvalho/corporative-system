using System;
using System.Linq;
using System.Linq.Expressions;
using Business.Architecture;
using Commons.Util;
using Domain.Logic.Entities.Cadastro.Correios;
using Domain.Logic.ConstantTypes;
using LinqKit;
using Repository.Logic.Modules.Cadastro.Correios;
using Repository.Logic.Modules.ICadastro.ICorreios;

namespace Business.Logic.Cadastro.Correios
{
    public class ConvenioCorreiosBusiness : BaseBusiness<ConvenioCorreios>
    {
        private readonly IConvenioCorreiosRepository repository;

        private Expression<Func<ConvenioCorreios, bool>> predicado;
        public IQueryable<ConvenioCorreios> Convenios { get; set; }

        public ConvenioCorreiosBusiness()
        {
            repository = new ConvenioCorreiosRepository();
        }

        public ConvenioCorreios ObterConvenioAtivo()
        {
            return repository.Obter(x => x.SituacaoValorID == ESituacao.ATIVO);
        }

        public ConvenioCorreios Obter(int id)
        {
            return repository.Obter(x => x.ConvenioCorreiosID == id);
        }

        public void Inserir()
        {
            if (!EstadoValido()) return;

            Entidade.SituacaoValorID = ESituacao.ATIVO;
            Entidade.DataCadastro = DateTime.Now;
            Entidade.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            Entidade.PessoaJuridicaID = CreaPessoaJuridicaID; 
            EhValido = repository.Inserir(Entidade);
            if (EhValido)
                AdicionarMensagem("Convênio cadastrado com sucesso.", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível cadastrar o convênio", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
        }

        public void Cancelar()
        {
            Entidade = Obter(Entidade.ConvenioCorreiosID);

            if(!ValidarCancelamento()) return;

            Entidade.SituacaoValorID = ESituacao.CANCELADO;
            Entidade.DataAtualizacao = DateTime.Now;
            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.UsuarioLogado = UsuarioLogado;

            EhValido = repository.Atualizar(Entidade);

            if (EhValido)
                AdicionarMensagem("Convênio dos Correios cancelado com sucesso!", ETipoMensagem.SUCESSO);

            else
                AdicionarMensagem("Não foi possível cancelar o Convênio dos Correiso!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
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
                Convenios = repository.ObterUtlilizandoPredicadoPaginandoDecrescente(predicado, r => r.ConvenioCorreiosID, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<ConvenioCorreios>();
            predicado = c => true;

            if (!string.IsNullOrEmpty(Entidade.NumeroContrato))
                predicado = predicado.And(e => e.NumeroContrato.Contains(Entidade.NumeroContrato));

            if (!string.IsNullOrEmpty(Entidade.CartaoPostagem))
                predicado = predicado.And(e => e.CartaoPostagem.Contains(Entidade.CartaoPostagem));

            if (!string.IsNullOrEmpty(Entidade.CodigoAdministrativo))
                predicado = predicado.And(e => e.CodigoAdministrativo.Contains(Entidade.CodigoAdministrativo));

            if (Entidade.SituacaoValorID != 0)
                predicado = predicado.And(e => e.SituacaoValorID == Entidade.SituacaoValorID);

        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }


        private bool ValidarCancelamento()
        {
            if (Entidade == null)
            {
                AdicionarMensagem("Convênio dos Correios não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;

            }
            if (Entidade.SituacaoValorID == ESituacao.CANCELADO)
            {
                AdicionarMensagem("Convênio dos Correios já está cancelado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;

            }

            return EhValido;
        }

        protected override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Entidade.NumeroContrato))
            {
                AdicionarMensagem("Informe o Número do Contrato!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (string.IsNullOrEmpty(Entidade.CodigoAdministrativo))
            {
                AdicionarMensagem("Informe o Código Administrativo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (string.IsNullOrEmpty(Entidade.CartaoPostagem))
            {
                AdicionarMensagem("Informe o Nº do cartão de postagem!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (string.IsNullOrEmpty(Entidade.UnidadePostagem))
            {
                AdicionarMensagem("Informe a Unidade de postagem!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }
    }
}
