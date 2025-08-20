using System.Linq;
using Application.ViewModel.Anuidade.Empresa;
using Application.ViewModel.Anuidade.Profissional;

namespace Application.ViewModel.Anuidade
{
    public class AtualizarAnuidadeBaixadaAutomaticaPorRetornoBancarioViewModel
    {
        public IQueryable<AnuidadeProfissionalParcelaViewModel> AnuidadeProfissionalParcelas { get; set; }
        public IQueryable<AnuidadeEmpresaParcelaViewModel> AnuidadeEmpresaParcelas { get; set; }
    }
}