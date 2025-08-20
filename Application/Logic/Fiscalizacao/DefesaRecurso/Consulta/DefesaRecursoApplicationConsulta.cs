namespace Application.Logic.Fiscalizacao.DefesaRecurso.Consulta
{
    using Domain.Logic.Entities.Fiscalizacao.DefesaRecurso;
    using Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.DefesaRecurso;
    using Interfaces.Modules.Fiscalizacao.DefesaRecurso.Consulta;
    using Domain.Logic.ConstantTypes;
    using System;
    using Architecture;

    public class DefesaRecursoApplicationConsulta : BaseConsultaApplication<DefesaRecurso>, IConsultaDefesaRecursoApplication
    {
        private readonly IDefesaRecursoService _defesaRecursoService;

        public DefesaRecursoApplicationConsulta(IDefesaRecursoService defesaRecursoService)
        {
            this._defesaRecursoService = defesaRecursoService;
            LimitePorPagina = (int)ELimite.MINIMO_POR_PAGINA;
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
    }
}