using System;
using System.ComponentModel.DataAnnotations;
using Domain.Logic.Entities.Fiscalizacao.Comunicado;

namespace Application.ViewModel.Fiscalizacao.Comunicado
{
    public class InformarDataEnvioPostagemComunicadoFiscalizacaoViewModel
    {
        public int ComunicadoFiscalizacaoID { get; set; }

        [Display(Name = "Data de Envio/Postagem:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataEnvioPostagem { get; set; }

        [Display(Name = "Deseja informar um endereço diferente do informado no comunicado?"), Required(ErrorMessage = "Campo Obrigatório!")]
        public bool InformarEnderecoDiferenteDoComunicado { get; set; }

        [Display(Name = "Cep:")]
        public string Cep { get; set; }

        [Display(Name = "Nº Caixa Postal:")]
        public string CaixaPostal { get; set; }

        [Display(Name = "Cadastrar Caixa Postal?")]
        public bool CadastrarCaixaPostal { get; set; }

        public EnderecoComunicadoViewModel EnderecoComunicado { get; set; }
        public ComunicadoFiscalizacao Comunicado { get; set; }
    }
}