namespace Business.Logic.Mobile
{
    using Architecture;
    using Domain.Logic.Entities.Galera;
    using Repository.Logic.MySql.Repository;
    using System;
    using System.Collections.Generic;

    public class AutenticacaoBusiness : BaseBusiness<ArtWebGaleraPoco>
    {
        public AutenticacaoBusiness()
        {
            artRepository = new ArtRepository();
        }

        private ArtRepository artRepository { get; set; }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }
        public List<ArtWebGaleraPoco> ObterTodos()
        {
            return artRepository.ObterTodos();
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
