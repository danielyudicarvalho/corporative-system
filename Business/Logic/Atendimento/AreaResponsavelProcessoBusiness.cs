namespace Business.Logic.Atendimento
{
    using Architecture;
    using Domain.Logic.Entities.Atendimento;
    using Repository.Logic.Modules.Atendimento;
    using Repository.Logic.Modules.IAtendimento;
    using System;

    public class AreaResponsavelProcessoBusiness : BaseBusiness<AreaResponsavelProcesso>
    {
        private readonly IAreaResponsavelProcessoRepository repository;

        public AreaResponsavelProcessoBusiness()
        {
            repository = new AreaResponsavelProcessoRepository();
        }

        public bool Excluir(int id)
        {
            var r = repository.Obter(x => x.AreaResponsavelProcessoID == id);
            return repository.Remover(r);
        }

        public AreaResponsavelProcesso Obter(int id)
        {
            return repository.Obter(x => x.AreaResponsavelProcessoID == id);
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
