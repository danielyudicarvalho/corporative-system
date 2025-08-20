namespace Application.ViewModel.Fiscalizacao.FichaVisita.Visualizar
{
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using System;
    using System.Collections.Generic;

    public class VisualizarResponsavelFichaVisitaViewModel
    {
        public int ResponsavelFichaVisitaID { get; set; }
        public int FichaVisitaID { get; set; }
        public ETipoResponsavelFiscalizacao? TipoResponsavelValorID { get; set; }
        public string CpfCnpj { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string NumeroRegistro { get; set; }
        public EUF? UFRegistroID { get; set; }
        public string NumeroVisto { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public bool EhDoSistema { get; set; }
        public bool FoiAdicionadoComoNovo { get; set; }
        public int? PessoaID { get; set; }
        public string ObservacaoEndereco { get; set; }
        public bool EhContratante { get; set; }
        public int? SumarioAnexoPdfAssinadoID { get; set; }
        public int? UsuarioAssinaturaID { get; set; }
        public DateTime? DataAssinatura { get; set; }
        public Guid? ArquivoPdfAssinadoID { get; set; }
        public string Pessoa { get; set; }
        public string Endereco { get; set; }
        public string UsuarioAssinatura { get; set; }

        public IEnumerable<VisualizarAtividadeResponsavelViewModel> Atividades { get; set; } = new List<VisualizarAtividadeResponsavelViewModel>();
    }
}