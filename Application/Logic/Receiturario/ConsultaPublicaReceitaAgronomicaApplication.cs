
using Application.Interfaces.Modules.Receiturario;
using Application.ViewModel.Receituario.ConsultaPublica;
using Application.ViewModel.Receituario.Visualizar;
using AutoMapper;
using Commons.Util;
using Domain.Logic.Interfaces.Repository.Modules.Receiturario;

namespace Application.Logic.Receiturario
{
    public class ConsultaPublicaReceitaAgronomicaApplication : IConsultaPublicaReceitaAgronomicaApplication
    {
        private readonly IReceitaAgronomicaRepository repository;
        public ConsultaPublicaReceitaAgronomicaApplication(IReceitaAgronomicaRepository repository)
        {
            this.repository = repository;
        }

        public ConsultaPublicaReceitaAgronomicaViewModel ConsultarReceita(ConsultaPublicaReceitaAgronomicaViewModel viewModel)
        {
            if (viewModel == null) return null;

            viewModel.ReceitaViewModel = Mapper.Map<VisualizarReceitaAgronomicaViewModel>(repository.ObterReceitaAgronomicaAtivaOuCanceladaPorNumero(viewModel.NumeroReceita.RemoveMascara()));

            return viewModel;
        }
    }
}
