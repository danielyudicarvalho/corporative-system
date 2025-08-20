namespace Application.Interfaces.Modules.Fiscalizacao.Cadastro
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Fiscalizacao;
    using System.Collections.Generic;
    using System.Web.Mvc;

    public interface IIrregularidadeFiscalizadaApplication : IBaseApplication<IrregularidadeFiscalizada>
    {
        List<SelectListItem> ObterTodasAtivasSelectList();
        List<SelectListItem> ObterTodasAtivasExibindoInfracaoPenalidadeSelectList();
        List<SelectListItem> ObterAtivasPorTipoPessoaSelectList(ETipoPessoa tipoPessoaValorID);
        List<SelectListItem> ObterAtivasExibindoInfracaoPenalidadePorTipoPessoaSelectList(ETipoPessoa tipoPessoaValorID);
        List<SelectListItem> ObterAtivasECanceladasExibindoInfracaoPenalidadePorTipoPessoaSelectList(ETipoPessoa tipoPessoaValorID);
    }
}