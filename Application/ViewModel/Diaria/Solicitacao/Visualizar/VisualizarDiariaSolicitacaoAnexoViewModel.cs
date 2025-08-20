namespace Application.ViewModel.Diaria.Solicitacao.Visualizar
{
    using System;
    using Cadastro.Arquivo.Anexo.Sumario;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Processo.Administrativo.Documento;
    public class VisualizarDiariaSolicitacaoAnexoViewModel
    {
        public int DiariaSolicitacaoAnexoID { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public int SumarioAnexoID { get; set; }
        public int? ProcessoAdmDocumentoID { get; set; }
        public int Ordem { get; set; }
        public ETipoAnexoSolicitacaoDiaria TipoAnexoValorID { get; set; }
        public ETipoAssinaturaDocumento? TipoAssinaturaValorID { get; set; }
        public int? UsuarioDeveAssinarID { get; set; }
        public bool Cancelado { get; set; }
        public ESituacaoDiariaSolicitacaoSumarioAnexo SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public SumarioAnexoViewModel SumarioAnexo { get; set; }
        public ProcessoAdmDocumentoViewModel ProcessoAdmDocumento { get; set; }
        public  string UsuarioDeveAssinar { get; set; }
        public  string UsuarioCadastro { get; set; }
        public  string UsuarioAtualizacao { get; set; }

    }
}
