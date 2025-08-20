using System;
using System.Linq;
using Business.Architecture;
using Commons.Util;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Receituario;
using Repository.Logic.Modules.IReceiturario;
using Repository.Logic.Modules.Receituario;

namespace Business.Logic.Receiturario
{
    public class ProdutoCulturaDiagnosticoBusiness : BaseBusiness<ProdutoCulturaDiagnostico>
    {
        private readonly IProdutoCulturaDiagnosticoRepository repository;

        public ProdutoCulturaDiagnosticoBusiness()
        {
            repository = new ProdutoCulturaDiagnosticoRepository();
        }

        public IQueryable<ProdutoCulturaDiagnostico> ObterTodos(int produtoID)
        {
            return repository.ObterSomente(x => x.CodigoProdutoIagroID == produtoID);
        }

        public bool Existe(int produtoID, int culturaID, int diagnosticoID)
        {
            return
                repository.Existe(x =>
                                        x.CodigoProdutoIagroID == produtoID && x.CodigoCulturaIagroID == culturaID &&
                                        x.CodigoDiagnosticoIagroID == diagnosticoID);
        }

        public void Inserir()
        {
            if (Existe(Entidade.CodigoProdutoIagroID, Entidade.CodigoCulturaIagroID, Entidade.CodigoDiagnosticoIagroID))
            {
                AdicionarMensagem("Já existe esta combinação.",ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            Entidade.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            Entidade.DataCadastro = DateTime.Now;
            Entidade.SituacaoValorID = ESituacao.ATIVO;

            if (repository.InserirComProxy(Entidade))
                AdicionarMensagem("Cultura e Diagnóstico associado ao Produto com sucesso.",ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível associar a Cultura e o Diagnóstico ao Produto.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
        }


        public void AtivarCancelar()
        {
            Entidade = repository.Obter(x =>
                                        x.CodigoProdutoIagroID == Entidade.CodigoProdutoIagroID && x.CodigoCulturaIagroID == Entidade.CodigoCulturaIagroID &&
                                        x.CodigoDiagnosticoIagroID == Entidade.CodigoDiagnosticoIagroID);

            if (Entidade == null)
            {
                AdicionarMensagem("Produto comercial não encontrado.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;
            Entidade.SituacaoValorID = Entidade.SituacaoValorID == ESituacao.ATIVO ? ESituacao.CANCELADO : ESituacao.ATIVO;
            Entidade.UsuarioLogado = UsuarioLogado;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Cultura/Diagnóstico "+Entidade.SituacaoValorID.Descricao()+" com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível " + Entidade.SituacaoValorID.Descricao() + " Cultura/Diagnóstico!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }


        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }
    }
}
