namespace Application.Interfaces.Architecture
{
    using Domain.Architecture;

    public interface IRelatorioApplication<T> where T : Relatorio
    {
        T EntidadeRelatorio { get; set; }
        string UrlRelatorio { get; }
        bool ExisteRelatorio();
        EmissorDeRelatorio EmitirRelatorio();
    }
}