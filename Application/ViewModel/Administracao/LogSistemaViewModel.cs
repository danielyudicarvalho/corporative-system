using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Application.ViewModel.Base;
using Domain.Logic.Entities.Administracao;

namespace Application.ViewModel.Administracao
{
    public class LogSistemaViewModel : BaseViewModel
    {
        
        public long LogSistemaId { get; set; }

        [Required(ErrorMessage = "Informe uma data.")]
        [Display(Name = "Data:")]
        public DateTime? DataHora { get; set; }

        public IQueryable<LogSistema> Logs { get; set; }

        public LogSistema LogSistema { get; set; }
    }
}