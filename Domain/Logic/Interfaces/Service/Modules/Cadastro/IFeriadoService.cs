namespace Domain.Logic.Interfaces.Service.Modules.Cadastro
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using System;

    public interface IFeriadoService : IBaseService<Feriado>
    {
        Feriado CancelarFeriadoAno(int feriadoID, int feriadoAnoID, UsuarioLogado usuarioLogado);
        Feriado InserirFeriadoAno(int feriadoID, DateTime data, string justificativa, UsuarioLogado usuarioLogado);
    }
}