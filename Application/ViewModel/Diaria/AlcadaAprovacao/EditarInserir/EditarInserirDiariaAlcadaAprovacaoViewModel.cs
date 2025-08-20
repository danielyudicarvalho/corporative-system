namespace Application.ViewModel.Diaria.AlcadaAprovacao.EditarInserir
{
    using Administracao;
    using Base;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities.Diaria.AlcadaAprovacao;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;

    public class EditarInserirDiariaAlcadaAprovacaoViewModel : BaseViewModel
    {
        public int DiariaAlcadaAprovacaoID { get; set; }

        [Display(Name = "Área:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? AreaID { get; set; }
        public List<AreaViewModel> Areas { get; set; } = new List<AreaViewModel>();

        [Display(Name = "Tipo de Participação:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ETipoParticipacao? TipoParticipacaoValorID { get; set; }

        public List<EditarInserirDiariaAlcadaAprovacaoAprovadorViewModel> Aprovadores { get; set; } = new List<EditarInserirDiariaAlcadaAprovacaoAprovadorViewModel>();

        public void AdicionarAprovador(EditarInserirDiariaAlcadaAprovacaoAprovadorViewModel viewModel)
        {
            Aprovadores.Add(viewModel);

            EstadoValidoAprovadores();
            if (!EhValido)
            {
                Aprovadores.Remove(viewModel);
                return;
            }

            AdicionarMensagem("Aprovador adicionado com sucesso!", ETipoMensagem.SUCESSO);
        }

        public void RemoverAprovador(EditarInserirDiariaAlcadaAprovacaoAprovadorViewModel aprovador)
        {
            aprovador = Aprovadores.LastOrDefault(a => a.AreaID == aprovador.AreaID && a.CargoID == aprovador.CargoID);
            if (aprovador == null)
            {
                AdicionarQuebraDeRegra("Não foi possível remover o aprovador!");
                return;
            }

            Aprovadores.Remove(aprovador);
            AdicionarMensagem("Aprovador removido com sucesso!", ETipoMensagem.SUCESSO);
        }

        private void EstadoValidoAprovadores()
        {
            if (Aprovadores.Min(a => a.Ordem) != DiariaAlcadaAprovacao.MenorNumeroOrdemAprovador)
                AdicionarQuebraDeRegra($"A ordem inicial deve ser {DiariaAlcadaAprovacao.MenorNumeroOrdemAprovador}!");

            var aprovadoresDuplicadosPorCargoArea = Aprovadores.GroupBy(a => new { a.AreaID, a.CargoID }).ToList();
            if (aprovadoresDuplicadosPorCargoArea.Any(a => a.Count() > 1))
            {
                AdicionarQuebraDeRegra($"Os aprovadores '{string.Join(", ", aprovadoresDuplicadosPorCargoArea.Select(a => $"{a.First().Area} - {a.First().Cargo}"))}' estão duplicados!");
                return;
            }

            if (!Aprovadores.GroupBy(a => a.Ordem).Any(a => a.Count() > 1)) return;

            AdicionarQuebraDeRegra("A ordem dos aprovadores está duplicada!");
        }
    }
}