namespace Application.ViewModel.SistemaLegado.Art.Manutencao
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Galera;

    public class ResultadoConsultaArtSistemaLegadoViewModel
    {
        public long ArtID { get; set; }
        public string NumeroArt { get; set; }
        public ESituacaoArtGalera SituacaoAtual { get; set; }
        public string Contratante { get; set; }
        public string CpfCnpjContratante { get; set; }
        public string NomeProprietario { get; set; }
        public string CpfCnpjProprietario { get; set; }
        public ETipoArtGalera TipoArt { get; set; }
        public EModeloARTGalera ModeloArt { get; set; }
        public ESistemaArtSistemaLegado SistemaID { get; set; }
        public string CpfProfissional { get; set; }
        public string NomeProfissional { get; set; }
        public string NumeroRegistroVistoProfissional { get; set; }
        public string CnpjEmpresaContratada { get; set; }
        public string RazaoSocialEmpresaContratada { get; set; }

        public string ProfissionalFormatado => !string.IsNullOrWhiteSpace(CpfProfissional) && !string.IsNullOrWhiteSpace(NomeProfissional) ? $"{CpfProfissional.FormatarCPF()} - {NomeProfissional}" : !string.IsNullOrWhiteSpace(CpfProfissional) ? CpfProfissional.FormatarCPF() : NomeProfissional;
        public string ContratanteFormatado => !string.IsNullOrWhiteSpace(CpfCnpjContratante) && !string.IsNullOrWhiteSpace(Contratante) ? $"{CpfCnpjContratante.FormatarIeCpfCnpj()} - {Contratante}" : !string.IsNullOrWhiteSpace(CpfCnpjContratante) ? CpfCnpjContratante.FormatarIeCpfCnpj() : Contratante;
        public string ProprietarioFormatado => !string.IsNullOrWhiteSpace(CpfCnpjProprietario) && !string.IsNullOrWhiteSpace(NomeProprietario) ? $"{CpfCnpjProprietario.FormatarIeCpfCnpj()} - {NomeProprietario}" : !string.IsNullOrWhiteSpace(CpfCnpjProprietario) ? CpfCnpjProprietario.FormatarIeCpfCnpj() : NomeProprietario;
        public string EmpresaContratadaFormatada => !string.IsNullOrWhiteSpace(CnpjEmpresaContratada) && !string.IsNullOrWhiteSpace(RazaoSocialEmpresaContratada) ? $"{CnpjEmpresaContratada.FormatarIeCpfCnpj()} - {RazaoSocialEmpresaContratada}" : !string.IsNullOrWhiteSpace(CnpjEmpresaContratada) ? CnpjEmpresaContratada.FormatarIeCpfCnpj() : RazaoSocialEmpresaContratada;
    }
}