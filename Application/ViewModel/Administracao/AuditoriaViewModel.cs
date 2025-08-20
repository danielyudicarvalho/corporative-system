using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;
using Application.ViewModel.Base;
using Domain.Logic.Entities.Administracao;

namespace Application.ViewModel.Administracao
{
    public class AuditoriaViewModel : BaseViewModel
    {
        [Required(ErrorMessage = "Informe a data inicial.")]
        [Display(Name = "Periodo:")]
        public DateTime? DataInicial { get; set; }
        [Required(ErrorMessage = "Informe a data final.")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Filtro:")]
        public string Filtro { get; set; }

        [Display(Name = "Ip:")]
        public string Ip { get; set; }

        [Required(ErrorMessage = "Selecione uma tabela.")]
        [Display(Name = "Tabela:")]
        public string Tabela { get; set; }

        public List<string> Tabelas { get; set; }

        [Display(Name = "Usuário:")]
        public int? UsuarioID { get; set; }
        public SelectList Usuarios { get; set; } 

        public IQueryable<Auditoria> Auditorias { get; set; }

        public Auditoria Auditoria { get; set; }
    }
}