namespace Application.Interfaces.Modules.Anuidade.Empresa
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Financeiro;
    using ViewModel.Anuidade;

    public interface IGeraAnuidadeEmpresaApplication : IBaseApplication<Titulo>
    {
        void GerarAnuidadeIndividual(EmpresaSistema empresaSistema, int exercicioGerarAnuidade, UsuarioLogado usuarioLogado);
        void GerarAnuidadeIndividualAutomatica(EmpresaSistema empresaSistema, int exercicioGerarAnuidade, UsuarioLogado usuarioLogado);
        void GerarAnuidadeCancelamento(int empresaSistemaID, int exercicioGerarAnuidade, EMes eMesCancelamento, UsuarioLogado usuarioLogado);
        void GerarAnuidadeRegistro(int empresaPessoaID, int exercicioGerarAnuidade, EMes eMesRegistro, UsuarioLogado usuarioLogado);
        void GerarAnuidadeReabilitacaoRegistro(int empresaPessoaID, int exercicioGerarAnuidade, EMes eMesRegistro, UsuarioLogado usuarioLogado);
        void GerarDividaAnuidade(GerarDividaAnuidadeViewModel viewModel, UsuarioLogado usuarioLogado);
        void GerarDividaAnuidadeProporcional(int empresaSistemaID, ETipoAnuidade tipoAnuidade, int ano, EMes eMesRegistro, UsuarioLogado usuarioLogado);
        void AtualizarAnuidadeInterrupcao(int id, UsuarioLogado usuarioLogado);
    }
}