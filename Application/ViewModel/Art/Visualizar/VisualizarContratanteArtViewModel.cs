namespace Application.ViewModel.Art.Visualizar
{
    using System;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;

    public class VisualizarContratanteArtViewModel
    {
        public VisualizarContratanteArtViewModel()
        {
            QuantidadeAtividades = new List<VisualizarArtQuantidadeAtividadeContratanteViewModel>();
        }

        public int ContratanteArtID { get; set; }
        public int ArtID { get; set; }
        public string NomeContratante { get; set; }
        public string CpfCnpjContratante { get; set; }
        public ETipoContratante TipoContratanteValorID { get; set; }
        public int EnderecoArtID { get; set; }
        public int? Ordem { get; set; }
        public int? ContratanteSubstituidoID { get; set; }

        public VisualizarObraServicoArtViewModel ObraServicoArt { get; set; }
        public VisualizarObraServicoArtMultiplaMensalViewModel ObraServicoArtMultiplaMensal { get; set; }
        public VisualizarVinculoContratualViewModel VinculoContratual { get; set; }
        public EnderecoArtViewModel EnderecoArt { get; set; }
        public VisualizarContratanteArtViewModel ContratanteSubstituido { get; set; }

        public List<VisualizarArtQuantidadeAtividadeContratanteViewModel> QuantidadeAtividades { get; set; }

        public bool NomeContratanteFoiAlterado(VisualizarContratanteArtViewModel viewModel)
        {
            return NomeContratante != viewModel.NomeContratante;
        }

        public bool CpfCnpjContratanteFoiAlterado(VisualizarContratanteArtViewModel viewModel)
        {
            return CpfCnpjContratante != viewModel.CpfCnpjContratante;
        }

        public bool TipoContratanteValorIDFoiAlterado(VisualizarContratanteArtViewModel viewModel)
        {
            return TipoContratanteValorID != viewModel.TipoContratanteValorID;
        }

        public bool GetHashcode(Object obj)
        {
            if (!(obj is VisualizarContratanteArtViewModel contratanteArt)) return false;

            return NomeContratante == contratanteArt.NomeContratante
                   && CpfCnpjContratante == contratanteArt.CpfCnpjContratante
                   && TipoContratanteValorID == contratanteArt.TipoContratanteValorID
                   && EnderecoArt.GetHashcode(contratanteArt.EnderecoArt);
        }

        public bool TrocouNomeOuEndereco(VisualizarContratanteArtViewModel contratanteArt)
        {
            return contratanteArt.NomeContratante != NomeContratante
                   || contratanteArt.CpfCnpjContratante != CpfCnpjContratante
                   || !contratanteArt.EnderecoArt.GetHashcode(EnderecoArt);
        }
    }
}