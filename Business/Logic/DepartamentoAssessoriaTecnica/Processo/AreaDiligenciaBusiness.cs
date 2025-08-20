namespace Business.Logic.DepartamentoAssessoriaTecnica.Processo
{
    using Application.ViewModel.DepartamentoAssessoriaTecnica.Processo;
    using Architecture;
    using AutoMapper;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using Repository.Logic.Modules.DepartamentoAssessoriaTecnica;
    using Repository.Logic.Modules.IDepartamentoAssessoriaTecnica;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class AreaDiligenciaBusiness : BaseBusiness<AreaDiligencia>
    {
        private IAreaDiligenciaRepository _repository;
        private IAreaDiligenciaRepository repository { get { return _repository ?? (_repository = new AreaDiligenciaRepository()); } }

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

        public IQueryable<AreaDiligencia> ObterTodosAtivos()
        {
            return repository.ObterSomente(ad => ad.SituacaoValorID == ESituacao.ATIVO).OrderBy(a => a.Area.Descricao);
        }

        public AreaDiligencia Obter(int areaDiligenciaID)
        {
            return repository.Obter(ad => ad.AreaDiligenciaID == areaDiligenciaID);
        }

        public List<AreaDiligenciaViewModel> ObterTodosUtilizadosEmDiligencias()
        {
            return Mapper.Map<List<AreaDiligenciaViewModel>>(repository.ObterTodosUtilizadosEmDiligencias());
        }
    }
}