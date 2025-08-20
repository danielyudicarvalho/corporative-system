namespace Application.Interfaces.Modules.Administracao
{
    using Domain.Logic.Entities;
    using System.Collections.Generic;
    using Architecture;
    using ViewModel.Administracao.Versao;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Administracao;
    public interface IVersaoApplication : IBaseApplication<Versao>
    {
        IEnumerable<VisualizarVersaoViewModel> ObterVersoesPorTipo(ETipoVersao tipoVersao);
        IEnumerable<Select2> ObterVersoesPorTipoSelect2(ETipoVersao tipoVersao);
        VisualizarVersaoViewModel ObterUltimaVersaoAtivaPorTipo(ETipoVersao tipoVersao);
        VisualizarVersaoViewModel ObterPorID(int versaoID);
        bool ExisteVersaoAtivaDoSistema();
        bool AplicativoPodeTransmitir(string versao);
        bool AplicativoPodeSincronizar(string versao);
    }
}
