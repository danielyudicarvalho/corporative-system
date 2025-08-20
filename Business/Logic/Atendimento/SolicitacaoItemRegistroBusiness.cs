using Business.Architecture;
using Domain.Logic.Entities.Atendimento;
using Repository.Logic.Modules.Atendimento;
using Repository.Logic.Modules.IAtendimento;
using System;

namespace Business.Logic.Atendimento
{
    public class SolicitacaoItemRegistroBusiness : BaseBusiness<SolicitacaoItemRegistro>
    {
        private ISolicitacaoItemRegistroRepository repository;

        public SolicitacaoItemRegistroBusiness()
        {
            repository = new SolicitacaoItemRegistroRepository();
        }

        public SolicitacaoItemRegistro Obter(int SolicitacaoItemRegistroID)
        {
            return repository.Obter(x => x.SolicitacaoItemRegistroID == SolicitacaoItemRegistroID);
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
