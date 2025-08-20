namespace Business.Logic.Art
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Art;
    using Repository.Logic.Modules.Art;
    using Repository.Logic.Modules.IArt;
    using System;

    public abstract class ArtBaseBusiness : BaseBusiness<Art>
    {
        private IArtRepository _repository;
        protected IArtRepository repository => _repository ?? (_repository = new ArtRepository());

        protected ArtBaseBusiness()
        {
            LimitePorPagina = (int)ELimite.MAXIMO_POR_PAGINA;
        }

        public void Atualizar()
        {
            Entidade.AtribuirDataAtualizacaoUsuarioAtualizacao(UsuarioLogado.UsuarioID);
            if (repository.Atualizar(Entidade))
            {
                AdicionarMensagem("ART atualizada com sucesso!", ETipoMensagem.SUCESSO);
                EhValido = true;
            }
            else
            {
                AdicionarMensagem("Erro ao atualizar ART!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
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

    }
}