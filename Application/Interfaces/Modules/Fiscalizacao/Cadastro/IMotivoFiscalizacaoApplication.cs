using System.Collections.Generic;
using System.Web.Mvc;
using Application.Interfaces.Architecture;
using Application.ViewModel.Fiscalizacao.Cadastro.MotivoFiscalizacao;
using Domain.Logic.ConstantTypes.Fiscalizacao;
using Domain.Logic.Entities.Fiscalizacao.Cadastro;

namespace Application.Interfaces.Modules.Fiscalizacao.Cadastro
{
    public interface IMotivoFiscalizacaoApplication  : IBaseApplication<MotivoFiscalizacao>
    {
        IEnumerable<MotivoFiscalizacaoViewModel> ObterAtivosPorTipo(ETipoMotivoFiscalizacao tipoMotivoFiscalizacao);
        IEnumerable<SelectListItem> ObterSelectListItemsAtivosPorTipo(ETipoMotivoFiscalizacao tipoMotivoFiscalizacao);
        IEnumerable<SelectListItem> ObterSelectListItemsAtivosMapaFiscalizacao();

    }
}
