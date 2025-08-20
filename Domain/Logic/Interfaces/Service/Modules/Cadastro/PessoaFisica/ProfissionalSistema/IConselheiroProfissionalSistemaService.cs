namespace Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using System;

    public interface IConselheiroProfissionalSistemaService : IBaseService<ProfissionalSistemaConselheiro>
    {
        ProfissionalSistemaConselheiro Inserir(ProfissionalSistemaConselheiro conselheiro, UsuarioLogado usuarioLogado);
        ProfissionalSistema InserirSuplente(int profissionalSistemaEfetivoID, int profissionalSistemaSuplenteID, UsuarioLogado usuarioLogado);
        ProfissionalSistemaConselheiro ObterParaVisualizar(int profissionalSistemaConselheiroID);
        ProfissionalSistemaConselheiro Cancelar(int profissionalSistemaConselheiroID, int motivoID, string justificativa, UsuarioLogado usuarioLogado);
        ProfissionalSistemaConselheiro ObterParaEncerrarLicenciarRenunciarMandato(int profissionalSistemaConselheiroID);
        ProfissionalSistemaConselheiro EncerrarMandato(int profissionalSistemaConselheiroID, DateTime dataFinal, int? motivoID, string justificativa, UsuarioLogado usuarioLogado);
        ProfissionalSistemaConselheiro LicenciarMandato(int profissionalSistemaConselheiroID, DateTime dataInicio, DateTime dataFinal, int motivoID, string justificativa, UsuarioLogado usuarioLogado);
        ProfissionalSistemaConselheiro RenunciarMandato(int profissionalSistemaConselheiroID, DateTime dataFinal, bool promoverSuplenteConselheiroTitular, int motivoID, string justificativa, UsuarioLogado usuarioLogado);
        ProfissionalSistemaConselheiro ObterParaProrrogarLicenciamentoMandato(int profissionalSistemaConselheiroID);
        ProfissionalSistemaConselheiro ProrrogarLicenciamentoMandato(int profissionalSistemaConselheiroID, DateTime dataFinal, int motivoID, string justificativa, UsuarioLogado usuarioLogado);
        ProfissionalSistemaConselheiro RetornarLicenciamento(int profissionalSistemaConselheiroID, DateTime dataRetorno, UsuarioLogado usuarioLogado);
    }
}