namespace Application.ViewModel.Art.Visualizar
{
    using Cadastro.Convenio;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class VisualizarObraServicoArtViewModel
    {
        public int ContratanteArtID { get; set; }
        public DateTime DataCelebracaoContrato { get; set; }
        public string NumeroContrato { get; set; }
        public int? ConvenioID { get; set; }
        public decimal CustoObraValorContrato { get; set; }
        public ETipoAcaoInstitucional? TipoAcaoInstitucionalValorID { get; set; }
        public string NumeroConvenio { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime PrevisaoTermino { get; set; }
        public string Finalidade { get; set; }
        public int? FinalidadeArtID { get; set; }
        public string FinalidadeArt { get; set; }
        public int? CodigoObraPublica { get; set; }
        public string NomeProprietario { get; set; }
        public ETipoContratante TipoProprietarioID { get; set; }
        public string CpfCnpjProprietario { get; set; }
        public bool? AtividadeRealizadaEscritorioProfissional { get; set; }
        public bool EhAposteriori { get; set; }
        public bool EhPericiaJudicial { get; set; }

        //public VisualizarContratanteArtViewModel ContratanteArt { get; set; }
        public ConvenioViewModel Convenio { get; set; }

        public List<EnderecoArtViewModel> Enderecos { get; set; } = new List<EnderecoArtViewModel>();
    }
}
