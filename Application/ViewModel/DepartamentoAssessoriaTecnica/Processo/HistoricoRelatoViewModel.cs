namespace Application.ViewModel.DepartamentoAssessoriaTecnica.Processo
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System;

    public class HistoricoRelatoViewModel : BaseViewModel
    {
        public int ProcessoID { get; set; }
        public int ServicoID { get; set; }
        public ETipoEmpresa TipoEmpresaValorID { get; set; }
        public string NomeUsuario { get; set; }
        public string DescricaoArea { get; set; }
        public int AreaID { get; set; }

        public int HistoricoRelatoID { get; set; }
        public int AreaResponsavelProcessoID { get; set; }
        public int? RelatoID { get; set; }
        public int? DiligenciaRelatoID { get; set; }
        public int? AprovacaoAdReferendumID { get; set; }
        public int? RespostaRelatoCamaraID { get; set; }
        public DateTime DataCadastro { get; set; }
        public ESituacaoHistoricoRelato SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public int? HistoricoRelatoAnteriorID { get; set; }
        public int? HistoricoRelatoProximoID { get; set; }
        public ETipoPessoa TipoPessoaRelato { get; set; }

        //public AreaResponsavelProcessoViewModel AreaResponsavelProcesso { get; set; }
        public RelatoViewModel Relato { get; set; }
        public DiligenciaRelatoViewModel DiligenciaRelato { get; set; }
        public AprovacaoAdReferendumViewModel AprovacaoAdReferendum { get; set; }
        public RespostaRelatoCamaraViewModel RespostaRelatoCamara { get; set; }
        public RespostaRelatoPlenarioViewModel RespostaRelatoPlenario { get; set; }
        public HistoricoRelatoViewModel HistoricoRelatoAnterior { get; set; }
        public HistoricoRelatoViewModel HistoricoRelatoProximo { get; set; }
    }
}