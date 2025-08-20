namespace Application.Logic.GestaoDocumento
{
    using Architecture;
    using Domain.Logic.Entities.GestaoDocumento;
    using Domain.Logic.Interfaces.Repository.Modules.GestaoDocumento;
    using Domain.Logic.Interfaces.Service.Modules.GestaoDocumento;
    using global::AutoMapper;
    using Interfaces.Modules.GestaoDocumento;
    using System;
    using ViewModel.GestaoDocumento.Passo;
    using ViewModel.GestaoDocumento.Visualizar;

    public partial class GeDocApplication : BaseApplication<GeDoc>, IGeDocApplication
    {
        private readonly IGeDocRepository _repository;
        private readonly IGeDocService _service;

        public GeDocApplication(IGeDocRepository repository, IGeDocService service)
        {
            _repository = repository;
            _service = service;
        }

        public VisualizarGeDocViewModel ObterParaVisualizar(Guid id)
        {
            return Mapper.Map<VisualizarGeDocViewModel>(_repository.ObterPorGuid(id));
        }

        public GeDocMenuViewModel ObterPassosParaMenu(Guid codigo)
        {
            return Mapper.Map<GeDocMenuViewModel>(_repository.ObterPorGuid(codigo)) ?? new GeDocMenuViewModel { Codigo = codigo };
        }
    }
}