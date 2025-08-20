namespace Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Art
{
    using Architecture;
    using ConstantTypes.Galera;
    using Entities.Galera;
    using System.Collections.Generic;
    using System.Linq;

    public interface IArtSistemaLegadoRepository : IBaseRepositorio<ArtSistemaLegado>
    {
        bool ExistePorNumeroECpf(string numero, string cpf);
        bool ArtJaFoiSubstituida(string numero, string cpf);
        ArtSistemaLegado ObterPorID(int artID);
        ArtSistemaLegado ObterPorNumeroECpf(string numero, string cpf);
        ArtSistemaLegado ObterBaixadaPorNumeroECpfESistema(string numero, string cpf, string sistema);
        List<ArtSistemaLegado> ObterTodosCargoFuncao(string cpfCnpjContratante = null, string cpfCnpjProfissional = null, string numero = null);
        IQueryable<ArtSistemaLegado> ObterArtsPorSituacaoECpfDoProfissional(ESituacaoArtGalera situacao, string cpf);
        ArtSistemaLegado ObterPorCodigoVerificacao(string codigoVerificacao);
    }
}