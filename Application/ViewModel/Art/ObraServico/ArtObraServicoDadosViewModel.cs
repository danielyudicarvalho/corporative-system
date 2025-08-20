namespace Application.ViewModel.Art.ObraServico
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;

    public class ArtObraServicoDadosViewModel : BaseArtViewModel
    {
        public int ContratanteArtID { get; set; }
        public EnderecoArtViewModel EnderecoArt { get; set; }
        public List<EnderecoArtViewModel> Enderecos { get; set; } = new List<EnderecoArtViewModel>();

        [Display(Name = "Celebrado Em:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataCelebracaoContrato { get; set; }

        [Display(Name = "Número do Contrato:"), StringLength(15, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string NumeroContrato { get; set; }

        [Display(Name = "Custo da Obra/Valor do Contrato:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string CustoObraValorContrato { get; set; }

        [Display(Name = "Tipo de Ação Institucional:")]
        public ETipoAcaoInstitucional? TipoAcaoInstitucionalValorID { get; set; }

        [Display(Name = "Número do Convênio:"), StringLength(15, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string NumeroConvenio { get; set; }

        public int? ConvenioID { get; set; }

        [Display(Name = "Trabalho Relativo à Perícia Judicial?")]
        public bool EhPericiaJudicial { get; set; }

        [Display(Name = "Data de Início:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Previsão de Término:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? PrevisaoTermino { get; set; }

        [Display(Name = "Finalidade:"), StringLength(500, ErrorMessage = "Máximo 500 caracteres!")]
        public string Finalidade { get; set; }

        [Display(Name = "Código de Obra Pública:")]
        public int? CodigoObraPublica { get; set; }

        [Display(Name = "Tipo do Proprietário:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public ETipoContratante? TipoProprietarioID { get; set; }

        [Display(Name = "Proprietário:"), Required(ErrorMessage = "Campo Obrigatório!"), StringLength(300, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string NomeProprietario { get; set; }

        [Display(Name = "CPF/CNPJ do Proprietário:"), Required(ErrorMessage = "Campo Obrigatório!"), StringLength(18, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string CpfCnpjProprietario { get; set; }

        [Display(Name = "Atividade Realizada no Escritório do Profissional?")]
        public bool AtividadeRealizadaEscritorioProfissional { get; set; }

        [Display(Name = "Finalidade:")]
        public int? FinalidadeArtID { get; set; }
        public List<SelectListItem> Finalidades { get; set; } = new List<SelectListItem>();

        public string StyleDivFinalidadeTexto => FinalidadeArtID.HasValue && FinalidadeArtID == (int)EFinalidadeArt.Outro ? string.Empty : "style=display:none";

        public void AdicionarEndereco(EnderecoArtViewModel endereco)
        {
            if (Enderecos.Any(e => e.GetHashcode(endereco)))
            {
                AdicionarQuebraDeRegra($"O endereço {endereco} já foi adicionado!");
                return;
            }

            Enderecos.Add(endereco);
            AdicionarMensagem($"Endereço {endereco} adicionado com sucesso!", ETipoMensagem.SUCESSO);
        }

        public void RemoverEndereco(int enderecoArtID)
        {
            var endereco = Enderecos.FirstOrDefault(e => e.EnderecoArtID == enderecoArtID);
            if (endereco == null)
            {
                AdicionarQuebraDeRegra("Não foi possível remover o endereço!");
                return;
            }

            Enderecos.Remove(endereco);
            AdicionarMensagem($"Endereço {endereco} removido com sucesso!", ETipoMensagem.SUCESSO);
        }
    }
}