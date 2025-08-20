namespace Domain.Logic.Interfaces.Repository.Modules.Administracao
{
    using System.Linq;
    using ConstantTypes.Administracao;
    using Entities.Administracao;
    using Architecture;

    public interface IVersaoRepository : IBaseRepositorio<Versao>
    {
        IQueryable<Versao> ObterVersoesPorTipo(ETipoVersao tipoVersao);
        bool ExisteVersaoAtivaDoSistema();
        bool ExisteVersaoMobile(string versao);
        Versao ObterVersaoMobileAtiva();
        Versao ObterUltimaVersaoAtivaPorTipo(ETipoVersao tipoVersao);
    }
}
