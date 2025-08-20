namespace Application.Logic.Anuidade.Empresa
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Domain.Logic.Interfaces.Service.Modules.Anuidade.Empresa;
    using Interfaces.Modules.Anuidade.Empresa;
    using ViewModel.Anuidade;

    public class GeraAnuidadeEmpresaApplication : BaseApplication<Titulo>, IGeraAnuidadeEmpresaApplication
    {
        private readonly IGeraAnuidadeEmpresaService _service;
        private readonly IEmpresaSistemaRepository _empresaSistemaRepository;

        public GeraAnuidadeEmpresaApplication(IGeraAnuidadeEmpresaService service, IEmpresaSistemaRepository empresaSistemaRepository)
        {
            _service = service;
            _empresaSistemaRepository = empresaSistemaRepository;
        }

        public void GerarAnuidadeIndividual(EmpresaSistema empresaSistema, int exercicioGerarAnuidade, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarAnuidadeIndividual(empresaSistema, exercicioGerarAnuidade, usuarioLogado);
        }

        public void GerarAnuidadeIndividualAutomatica(EmpresaSistema empresaSistema, int exercicioGerarAnuidade, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarAnuidadeIndividualAutomatica(empresaSistema, exercicioGerarAnuidade, usuarioLogado);
        }

        public void GerarAnuidadeCancelamento(int empresaSistemaID, int exercicioGerarAnuidade, EMes eMesCancelamento, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarAnuidadeCancelamento(empresaSistemaID, exercicioGerarAnuidade, eMesCancelamento, usuarioLogado);
        }

        public void GerarAnuidadeRegistro(int empresaPessoaID, int exercicioGerarAnuidade, EMes eMesRegistro, UsuarioLogado usuarioLogado) 
        {
            Entidade = _service.GerarAnuidadeRegistro(_empresaSistemaRepository.ObterEmpresaPorID(empresaPessoaID), exercicioGerarAnuidade, eMesRegistro, usuarioLogado);
        }

        public void GerarAnuidadeReabilitacaoRegistro(int empresaPessoaID, int exercicioGerarAnuidade, EMes eMesRegistro, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarAnuidadeReabilitacaoRegistro(_empresaSistemaRepository.ObterEmpresaPorID(empresaPessoaID), exercicioGerarAnuidade, eMesRegistro, usuarioLogado);
        }

        public void GerarDividaAnuidade(GerarDividaAnuidadeViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarDividaAnuidade(_empresaSistemaRepository.ObterPorID(viewModel.PessoaID), viewModel.Exercicio ?? 0, usuarioLogado);
        }

        public void GerarDividaAnuidadeProporcional(int empresaSistemaID, ETipoAnuidade tipoAnuidade, int ano, EMes eMesRegistro, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarDividaAnuidadeProporcional(_empresaSistemaRepository.ObterPorID(empresaSistemaID), tipoAnuidade, ano, eMesRegistro, usuarioLogado);
        }

        public void AtualizarAnuidadeInterrupcao(int id, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AtualizarAnuidadeInterrupcao(id, usuarioLogado);
        }
    }
}