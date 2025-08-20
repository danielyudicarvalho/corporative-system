namespace Business.Logic.Atendimento
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Atendimento;
    using Repository.Logic.Modules.Atendimento;
    using Repository.Logic.Modules.IAtendimento;
    using System;

    public class SolicitacaoItemArtBusiness : BaseBusiness<SolicitacaoItemArt>
    {
        private ISolicitacaoItemArtRepository _repository;
        private ISolicitacaoItemArtRepository repository => _repository ?? (_repository = new SolicitacaoItemArtRepository());

        public void Obter(int id)
        {
            Entidade = repository.Obter(x => x.SolicitacaoItemArtID == id);
        }

        public void Remover(int SolicitacaoItemArtID)
        {
            Obter(SolicitacaoItemArtID);

            if (repository.Remover(Entidade))
                AdicionarMensagem("Item Art removido com sucesso", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível remover o item Art!", ETipoMensagem.ERRO);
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
