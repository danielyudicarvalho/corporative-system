using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.Entities.Cadastro.Postagem;

namespace Application.ViewModel.Fiscalizacao.Postagem
{
    public class ImpressaoRelatorioPostagemViewModel : BaseViewModel
    {   
        public EConsultaRelatorioPostagemOrigem ConsultaRelatorioPostagemOrigem { get { return EConsultaRelatorioPostagemOrigem.Auto_Infração; }  }
        
        [Display(Name = "Data Início Postagem:")]
        public DateTime? DataInicialPostagem { get; set; }
        [Display(Name = "Data Final Postagem:")]
        public DateTime? DataFinalPostagem { get; set; }
        
        [Display(Name = "Data Início Cadastro:")]
        public DateTime? DataInicialCadastro { get; set; }
        [Display(Name = "Data Final Cadastro:")]
        public DateTime? DataFinalCadastro { get; set; }

        [Display(Name = "Nº Relatório:")]
        public int? RelatorioPostagemID { get; set; }
        
        [Display(Name = "Nº AI:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Nº AR:")]
        public string NumeroAR { get; set; }
        
        public List<RelatorioPostagem> Relatorios { get; set; }
    }
}