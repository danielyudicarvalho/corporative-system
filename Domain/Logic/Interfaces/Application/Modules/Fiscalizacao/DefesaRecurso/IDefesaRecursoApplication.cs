namespace Domain.Logic.Interfaces.Application.Modules.Fiscalizacao.DefesaRecurso
{
    using Entities.Fiscalizacao.DefesaRecurso;
    using Architecture;
    using Entities.Cadastro;

    public interface IDefesaRecursoApplication : IBaseApplication<DefesaRecurso>
    {
        bool PodeApresentarDefesa(Protocolo protocolo, string numero);
        void ApresentarDefesaRecurso(Protocolo protocolo, string nomeDoBancoArquivoAtivo, string enderecoDaAplicacao);
    }
}