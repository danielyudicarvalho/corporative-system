namespace Domain.Logic.Interfaces.Service.Modules.Anuidade.Profissional
{
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Financeiro;
    using System.Collections.Generic;

    public interface IGeraAnuidadeProfissionalService : IBaseService<Titulo>
    {
        Titulo GerarAnuidadeIndividual(ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, UsuarioLogado usuarioLogado);
        Titulo GerarAnuidadeIndividualAutomatica(ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, UsuarioLogado usuarioLogado);
        Titulo GerarAnuidadeRegistro(ProfissionalSistema profissional, int exercicioGerarAnuidade, EMes eMesRegistro, UsuarioLogado usuarioLogado);
        Titulo GerarAnuidadeReabilitacaoRegistro(ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, EMes eMesRegistro, UsuarioLogado usuarioLogado);
        Titulo GerarAnuidadeInterrupcao(int profissionalID, int exercicioGerarAnuidade, EMes eMesInterrupcao, UsuarioLogado usuarioLogado);
        Titulo AtualizarAnuidadeInterrupcao(int tituloID, UsuarioLogado usuarioLogado);
        Titulo GerarAnuidadeInterrupcao(ProfissionalSistema profissionalSistema, int exercicioGerarAnuidade, EMes eMesInterrupcao, UsuarioLogado usuarioLogado);
        Titulo GerarAnuidadeConversaoProrrogacao(ProfissionalSistema profissionalSistema, ProfissionalTitulo profissionalTitulo, int exercicioAnuidade, EMes mes, UsuarioLogado usuarioLogado);
        Titulo GerarAnuidadeInclusaoDeTitulo(ProfissionalSistema profissional, int exercicioGerarAnuidade, EMes eMesInclusao, UsuarioLogado usuarioLogado);
        Titulo GerarDividaAnuidade(ProfissionalSistema profissionalSistema, int exercicioDivida, UsuarioLogado usuarioLogado);
        Titulo GerarDividaAnuidadeProporcional(ProfissionalSistema profissionalSistema, ETipoAnuidade tipoAnuidade, int ano, EMes eMesRegistro, UsuarioLogado usuarioLogado);
        bool InserirAnuidadeEmLote(List<Titulo> anuidades);
        Titulo AtualizarDividaExercicio(int profissionalSistemaID, int ano, UsuarioLogado usuarioLogado);
    }
}