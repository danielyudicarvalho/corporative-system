namespace Business.Logic.Galera
{
    using Architecture;
    using Domain.Logic.Entities.Galera;
    using Repository.Logic.Modules.Galera;
    using Repository.Logic.Modules.IGalera;
    using System;
    using System.Linq;

    public class ProfissionalEmpresaGaleraBusiness : BaseBusiness<ProfissionalEmpresaGaleraPoco>
    {
        protected readonly IProfissionalEmpresaGaleraRepository repository;

        public ProfissionalEmpresaGaleraBusiness()
        {
            DateTime now = DateTime.Now;
            repository = new ProfissionalEmpresaGaleraRepository();
        }

        public ProfissionalEmpresaGaleraPoco Obter(int sequencial)
        {
            return repository.Obter(x => x.Sequencial == sequencial);
        }

        public IQueryable<ProfissionalEmpresaGaleraPoco> ObterTodos()
        {
            return repository.ObterTodos();
        }

        public IQueryable<ProfissionalEmpresaGaleraPoco> ObterTodos(EmpresaSistemaLegado empresa)
        {
            string registroparcial = empresa.NumeroRegistro + "P";
            string registrodefinitivo = empresa.NumeroRegistro + "D";
            return repository.ObterSomente(x => x.EmpresaID == empresa.EmpresaPocoID
                && (x.NumeroRegistroEmpresa == empresa.NumeroRegistro || x.NumeroRegistroEmpresa == registroparcial || x.NumeroRegistroEmpresa == registrodefinitivo));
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
