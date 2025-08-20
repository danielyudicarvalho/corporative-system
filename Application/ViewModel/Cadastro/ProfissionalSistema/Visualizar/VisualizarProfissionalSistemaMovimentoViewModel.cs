namespace Application.ViewModel.Cadastro.ProfissionalSistema.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Cadastro.PF;
    using System;
    using System.Linq;
    public class VisualizarProfissionalSistemaMovimentoViewModel
    {
        public int ProfissionalSistemaMovimentoID { get; set; }
        public int PessoaID { get; set; }
        public EAcaoProfissionalSistema? AcaoValorID { get; set; }
        public string NumeroRegistro { get; set; }
        public string NumeroVisto { get; set; }
        public int? Pontuacao { get; set; }
        public string RegistroNacionalProfissional { get; set; }
        public EUF? UFRegistroID { get; set; }
        public DateTime? DataInicioDesconto { get; set; }
        public ETipoDataDeDescontoProfissional? TipoDataDeDescontoValorID { get; set; }
        public ESituacaoProfissionalSistema? SituacaoProfissionalValorID { get; set; }
        public EMotivoSituacaoProfissionalSistema? MotivoSituacaoValorID { get; set; }
        public DateTime? DataRegistro { get; set; }
        public DateTime? DataSolicitacaoRegistro { get; set; }
        public bool? TeveDescontoPrimeiroRegistro { get; set; }
        public string Observacao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioCadastro { get; set; }

        public bool AcaoPodeSerDetalhada => AcaoValorID == null || new[] { EAcaoProfissionalSistema.Novo, EAcaoProfissionalSistema.Alteração_de_Dados }.Contains(AcaoValorID.Value) || !string.IsNullOrWhiteSpace(Observacao) && Observacao.Length > 100;
    }
}