namespace Domain.Logic.Interfaces.Service.Modules.Anuidade.Empresa
{
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Entities.Autenticacao;
    using Entities.Cadastro.PJ.Empresa;
    using Entities.Financeiro;

    public interface IGeraAnuidadeEmpresaService : IBaseService<Titulo>
    {
        Titulo GerarAnuidadeIndividual(EmpresaSistema empresaSistema, int exercicioGerarAnuidade, UsuarioLogado usuarioLogado);
        Titulo GerarAnuidadeCancelamento(int empresaSistemaID, int exercicioGerarAnuidade, EMes eMesCancelamento, UsuarioLogado usuarioLogado);
        Titulo GerarAnuidadeCancelamento(EmpresaSistema empresaSistema, int exercicioGerarAnuidade, EMes eMesCancelamento, UsuarioLogado usuarioLogado);
        Titulo AtualizarAnuidadeInterrupcao(int tituloID, UsuarioLogado usuarioLogado);
        Titulo GerarAnuidadeRegistro(EmpresaSistema empresaSistema, int exercicioGerarAnuidade, EMes eMesRegistro, UsuarioLogado usuarioLogado);
        Titulo GerarAnuidadeReabilitacaoRegistro(EmpresaSistema empresaSistema, int exercicioGerarAnuidade, EMes eMesRegistro, UsuarioLogado usuarioLogado);
        Titulo GerarAnuidadeIndividualAutomatica(EmpresaSistema empresaSistema, int exercicioGerarAnuidade, UsuarioLogado usuarioLogado);
        Titulo GerarDividaAnuidade(EmpresaSistema empresaSistema, int exercicioDivida, UsuarioLogado usuarioLogado);
        Titulo GerarDividaAnuidadeProporcional(EmpresaSistema empresaSistema, ETipoAnuidade tipoAnuidade, int ano, EMes eMesRegistro, UsuarioLogado usuarioLogado);
        Titulo AtualizarDividaExercicio(int empresaSistemaID, int ano, UsuarioLogado usuarioLogado);
    }
}