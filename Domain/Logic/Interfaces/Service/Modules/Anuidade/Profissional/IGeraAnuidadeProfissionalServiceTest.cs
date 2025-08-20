namespace Domain.Logic.Interfaces.Service.Modules.Anuidade.Profissional
{
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Financeiro;
    using System;

    public interface IGeraAnuidadeProfissionalServiceTest : IBaseService<Titulo>
    {
        Titulo GerarAnuidadeIndividual(ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, DateTime dataInicioOperacao, bool ehGeracaoAnuidadeAutomatica, UsuarioLogado usuarioLogado);
        Titulo GerarAnuidadeIndividual(ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, DateTime dataInicioOperacao, UsuarioLogado usuarioLogado);
        Titulo GerarAnuidadeRegistro(ProfissionalSistema profissional, int exercicioGerarAnuidade, EMes eMesRegistro, UsuarioLogado usuarioLogado);
        Titulo GerarAnuidadeReabilitacaoRegistro(ProfissionalSistema profissional, int exercicioGerarAnuidade, EMes eMesRegistro, UsuarioLogado usuarioLogado);
        Titulo GerarAnuidadeInterrupcao(ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, EMes eMesInterrupcao, UsuarioLogado usuarioLogado);

        Titulo AtualizarAnuidadeInterrupcao(int tituloID, UsuarioLogado usuarioLogado);

        Titulo GerarAnuidadeConversaoDeTitulo(ProfissionalSistema profissionalSistema, ProfissionalTitulo profissionalTitulo, DateTime dataInicioOperacao, int exercicioAnuidade, EMes mes, UsuarioLogado usuarioLogado);
        Titulo GerarAnuidadeInclusaoDeTitulo(ProfissionalSistema profissional, int exercicioGerarAnuidade, EMes eMesInclusao, UsuarioLogado usuarioLogado);
        Titulo GerarDividaAnuidade(ProfissionalSistema profissionalSistema, int exercicioDivida, UsuarioLogado usuarioLogado);
        Titulo GerarDividaAnuidadeProporcional(ProfissionalSistema profissionalSistema, ETipoAnuidade tipoAnuidade, int ano, EMes eMesRegistro, UsuarioLogado usuarioLogado);
        Titulo AtualizarDividaExercicio(int profissionalSistemaID, int ano, UsuarioLogado usuarioLogado);
    }
}