namespace Application.ViewModel.Cadastro.Calendario
{
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using Base;
    using System;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    public class CalendarioViewModel : BaseViewModel
    {
        public CalendarioViewModel() { }
        public CalendarioViewModel(IList<CalendarioPerfilViewModel> perfis)
        {
            PerfisAtivos = perfis;
        }
        public int CalendarioID { get; set; }

        [Required(ErrorMessage = "Informe a Descrição!")]
        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        [Required(ErrorMessage = "Informe a Data de Início!")]
        [Display(Name = "Data Início:")]
        public DateTime? DataInicio { get; set; }

        [Required(ErrorMessage = "Informe a Data Final!")]
        [Display(Name = "Data Final:")]
        public DateTime? DataFim { get; set; }

        [Required(ErrorMessage = "Informe o Tipo!")]
        [Display(Name = "Tipo:")]
        public ETipoCalendario? TipoCalendarioValorID { get; set; }
        public IList<CalendarioPerfilViewModel> PerfisAtivos { get; set; } = new List<CalendarioPerfilViewModel>();

        public void AdicionarPerfil(CalendarioPerfilViewModel perfilViewModel)
        {
            if(PerfisAtivos.Any(x=>x.PerfilID == perfilViewModel.PerfilID))
                AdicionarQuebraDeRegra("Perfil já foi adicionado!");
            else
            {
                PerfisAtivos.Add(perfilViewModel);
                AdicionarMensagemDeSucesso("Perfil adicionado com sucesso!");
            }
        }

        public void RemoverPerfil(int perfilID)
        {
            if (!PerfisAtivos.Any(x => x.PerfilID == perfilID))
                AdicionarQuebraDeRegra("Perfil não foi encontrado!");
            else
            {
                PerfisAtivos.Remove(PerfisAtivos.First(x=>x.PerfilID == perfilID));
                AdicionarMensagemDeSucesso("Perfil removido com sucesso!");
            }
        }
    }
}
