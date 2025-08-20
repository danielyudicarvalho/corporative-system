namespace Application.ViewModel.Processo.Administrativo.Postagem.Relatorio
{
    using System;

    public class ResulatadoConsultaGerarRelatorioPostagemProcessoAdmViewModel
    {
        public bool Selecionado { get; set; }
        public int ProcessoAdmPostagemID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string TituloDocumento { get; set; }
        public string NumeroAR { get; set; }
        public string Nome { get; set; }
        public string CpfCnpj { get; set; }
        public bool MaoPropria { get; set; }
        public string EnderecoCompleto { get; set; }
        public string UsuarioCadastroDocumento { get; set; }
        public DateTime DataLimite { get; set; }
    }
}