namespace Business.Logic.Cadastro
{
    using Architecture;
    using Domain.Logic.Entities.Cadastro;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using System.Linq;
    using Domain.Logic.ConstantTypes.Cadastro;

    public class PaisBusiness : BaseBusiness<Pais>
    {
        private readonly IPaisRepository repository;

        public PaisBusiness()
        {
            repository = new PaisRepository();
        }

        public IQueryable<Pais> ObterTodos()
        {
            return repository.ObterTodos();
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public Pais Obter(int paisID)
        {
            return repository.Obter(p => p.PaisID == paisID);
        }

        public bool PaisExterior(EPais pais)
        {
            return pais != EPais.Brasil;
        }
    }
}
