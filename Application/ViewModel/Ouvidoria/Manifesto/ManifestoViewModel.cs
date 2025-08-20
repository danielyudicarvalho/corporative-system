using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Application.ViewModel.Base;
using Application.ViewModel.Cadastro.Componentes.Endereco;
using Application.ViewModel.Cadastro.Componentes.Telefone;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Ouvidoria.Manifesto
{
    [Serializable]
    public class ManifestoViewModel : BaseViewModel
    {
        public ManifestoViewModel()
        {
            TelefoneViewModel = new TelefoneViewModel();
            EnderecoViewModel = new EnderecoViewModel();
            ManifestoTipos = new List<SelectListItem>();
        }

        public int ManifestoID { get; set; }

        [Display(Name = "É Anônimo?")]
        public bool Anonimo { get; set; }

        [Display(Name = "É Sigiloso?")]
        public bool Sigiloso { get; set; }

        [Display(Name = "Nome Manifestante:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string NomeManifestante { get; set; }

        [Display(Name = "CPF/CNPJ:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Email:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Email { get; set; }

        public TelefoneViewModel TelefoneViewModel { get; set; }

        public EnderecoViewModel EnderecoViewModel { get; set; }

        [Display(Name = "Descrição do Manifesto:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string DescricaoManifesto { get; set; }

        [Display(Name = "Assunto:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int ServicoIDAssunto { get; set; }
        public List<SelectListItem> Assuntos { get; set; }

        [Display(Name = "Data Previsão para Resposta:")]
        public string DataPrevisaoResposta { get; set; }

        [Display(Name = "Protocolo:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string NumeroProtocoloInformado { get; set; }

        [Display(Name = "Origem:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? OrigemManifestoValorID { get; set; }
        public EOrigemManifesto EOrigemManifesto { get; set; }

        [Display(Name = "Tipo Manifesto:")]
        public int? ManifestoTipoID { get; set; }
        public List<SelectListItem> ManifestoTipos { get; set; }

        public bool EhDaOuvidoriaOuNaoEstaLogado { get; set; }

        [Required(ErrorMessage = "Informe o número da figura acima!")]
        [Display(Name = "Verificação de segurança:")]
        public string ValorCaptcha { get; set; }
    }
}