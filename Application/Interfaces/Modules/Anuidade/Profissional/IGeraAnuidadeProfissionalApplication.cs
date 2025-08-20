namespace Application.Interfaces.Modules.Anuidade.Profissional
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Financeiro;
    using ViewModel.Anuidade;
    public interface IGeraAnuidadeProfissionalApplication : IBaseApplication<Titulo>
    {
        void GerarAnuidadeIndividual(ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, UsuarioLogado usuarioLogado);
        void GerarAnuidadeIndividualAutomatica(ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, UsuarioLogado usuarioLogado);
        void GerarAnuidadeRegistro(int profissionalPessoaID, int exercicioGerarAnuidade, EMes eMesRegistro, UsuarioLogado usuarioLogado);
        void GerarAnuidadeReabilitacaoRegistro(int profissionalPessoaID, int exercicioGerarAnuidade, EMes eMesRegistro, UsuarioLogado usuarioLogado);
        void GerarAnuidadeInterrupcao(int profissionalSistema, int exercicioGerarAnuidade, EMes eMesInterrupcao, UsuarioLogado usuarioLogado);
        void AtualizarAnuidadeInterrupcao(int tituloID, UsuarioLogado usuarioLogado);
        void GerarAnuidadeInclusaoDeTitulo(int profissionalPessoaID, int exercicioGerarAnuidade, EMes eMesInclusao, UsuarioLogado usuarioLogado);
        void GerarAnuidadeConversaoProrrogacao(int profissionalSistemaPessoaID, ProfissionalTitulo profissionalTitulo, int exercicioAnuidade, EMes mes, UsuarioLogado usuarioLogado);
        void GerarDividaAnuidade(GerarDividaAnuidadeViewModel viewModel, UsuarioLogado usuarioLogado);
        void GerarDividaAnuidadeProporcional(int profissionalSistemaID, ETipoAnuidade tipoAnuidade, int ano, EMes eMesRegistro, UsuarioLogado usuarioLogado);
    }
}