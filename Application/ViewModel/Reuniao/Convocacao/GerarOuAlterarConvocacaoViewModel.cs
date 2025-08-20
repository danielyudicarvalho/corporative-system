namespace Application.ViewModel.Reuniao.Convocacao
{
    using Agenda.Visualizar;
    using Base;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;

    public class GerarOuAlterarConvocacaoViewModel : BaseViewModel
    {
        public int ReuniaoPautaID { get; set; }
        public int AreaID { get; set; }
        public int ReuniaoConvocacaoID { get; set; }
        public VisualizarAgendaReuniaoViewModel Agenda { get; set; }
        public AdicionarConvocadoIntegranteViewModel Presidente { get; set; }

        [Display(Name = "Área:")]
        public string Area { get; set; }

        [Display(Name = "Texto:"), Required(ErrorMessage = "Campo obrigatório!"), AllowHtml]
        public string Texto { get; set; }

        public List<AdicionarConvocadoViewModel> ConvocadosAdicionados { get; set; } = new List<AdicionarConvocadoViewModel>();
        public List<AdicionarConvocadoConselheiroViewModel> Conselheiros { get; set; } = new List<AdicionarConvocadoConselheiroViewModel>();
        public List<AdicionarConvocadoIntegranteViewModel> Integrantes { get; set; } = new List<AdicionarConvocadoIntegranteViewModel>();

        public void AdicionarConvocado(AdicionarConvocadoViewModel viewModel)
        {
            if (ConvocadosAdicionados.Any(c => c.PessoaFisicaID == viewModel.PessoaFisicaID))
            {
                AdicionarQuebraDeRegra($"O convocado {viewModel.Nome} já foi adicionado!");
                return;
            }

            if (ConvocadosAdicionados.Any(c => c.Email == viewModel.Email))
            {
                AdicionarQuebraDeRegra($"O e-mail {viewModel.Email} já foi adicionado para outro convocado!");
                return;
            }

            ConvocadosAdicionados.Add(viewModel);
            AdicionarMensagemDeSucesso($"Convocado {viewModel.Nome} adicionado com sucesso!");
        }

        public void RemoverConvocado(Guid codigo)
        {
            var convocado = ConvocadosAdicionados.FirstOrDefault(c => c.Codigo == codigo);
            if (convocado == null)
            {
                AdicionarQuebraDeRegra("Não foi possível remover o convocado!");
                return;
            }

            ConvocadosAdicionados.Remove(convocado);
            AdicionarMensagemDeSucesso($"Convocado {convocado.Nome} removido com sucesso!");
        }

        public List<int> ObterListaConselheirosOuIntegrantesSelecionados()
        {
            var conselheirosOuIntegrantes = new[] { EFinalidadeReuniao.Plenária, EFinalidadeReuniao.Câmara_especializada }.Contains(Agenda.FinalidadeValorID) ?
                Conselheiros.Where(c => c.ConselheiroSelecionado || c.ConselheiroSuplenteSelecionado).Select(conselheiro => conselheiro.ConselheiroSelecionado ? conselheiro.ProfissionalSistemaConselheiroID : conselheiro.ProfissionalSistemaConselheiroSuplenteID ?? 0).ToList() :
                new[] { EFinalidadeReuniao.Diretoria, EFinalidadeReuniao.Comissão }.Contains(Agenda.FinalidadeValorID) ?
                Integrantes.Where(c => c.Selecionado).Select(integrante => integrante.PessoaAreaID).ToList() : new List<int>();

            return conselheirosOuIntegrantes;
        }
    }
}