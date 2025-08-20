namespace Application.Logic.Fiscalizacao.Cadastro
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Cadastro;
    using Interfaces.Modules.Fiscalizacao.Cadastro;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public class IrregularidadeFiscalizadaApplication : BaseApplication<IrregularidadeFiscalizada>, IIrregularidadeFiscalizadaApplication
    {
        private readonly IIrregularidadeFiscalizadaRepository _repository;

        public IrregularidadeFiscalizadaApplication(IIrregularidadeFiscalizadaRepository repository)
        {
            _repository = repository;
        }

        public List<SelectListItem> ObterTodasAtivasSelectList()
        {
            return _repository.ObterTodasAtivas().Select(i => new SelectListItem { Text = i.Nome, Value = i.IrregularidadeFiscalizadaID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public List<SelectListItem> ObterTodasAtivasExibindoInfracaoPenalidadeSelectList()
        {
            return _repository.ObterTodasAtivas().ToList().Select(i => new SelectListItem { Text = i.InfracaoPenalidade, Value = i.IrregularidadeFiscalizadaID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public List<SelectListItem> ObterAtivasPorTipoPessoaSelectList(ETipoPessoa tipoPessoaValorID)
        {
            return _repository.ObterAtivasPorTipoPessoa(tipoPessoaValorID).Select(i => new SelectListItem { Text = i.Nome, Value = i.IrregularidadeFiscalizadaID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public List<SelectListItem> ObterAtivasExibindoInfracaoPenalidadePorTipoPessoaSelectList(ETipoPessoa tipoPessoaValorID)
        {
            return _repository.ObterAtivasPorTipoPessoa(tipoPessoaValorID).AsEnumerable().Select(i => new SelectListItem { Text = $"Infração: {i.Infracao.Nome}, Penalidade: {i.Penalidade.Nome}", Value = i.IrregularidadeFiscalizadaID.ToString() }).OrderBy(x => x.Text).ToList();
        }

        public List<SelectListItem> ObterAtivasECanceladasExibindoInfracaoPenalidadePorTipoPessoaSelectList(ETipoPessoa tipoPessoaValorID)
        {
            return _repository.ObterAtivasECanceladasPorTipoPessoa(tipoPessoaValorID).AsEnumerable().Select(i => new SelectListItem { Text = $"Infração: {i.Infracao.Nome}, Penalidade: {i.Penalidade.Nome}", Value = i.IrregularidadeFiscalizadaID.ToString() }).OrderBy(x => x.Text).ToList();
        }
    }
}