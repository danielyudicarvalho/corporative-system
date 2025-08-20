namespace Application.ViewModel.GestaoDocumento.ConsultaPublica
{
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class ResultadoConsultaPublicaGeDocViewModel
    {
        public int GeDocID { get; set; }
        public Guid Id { get; set; }
        public int? GeDocSubstitutoID { get; set; }
        public int? GeDocSubstituidoID { get; set; }
        public int AreaID { get; set; }
        public int ServicoID { get; set; }
        public string Descricao { get; set; }
        public bool PermiteConsultaExterna { get; set; }
        public DateTime? DataProximaRevisao { get; set; }
        public int? Versao { get; set; }
        public ESituacaoGeDoc SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public Guid SumarioAnexoVisualizacaoArquivoID { get; set; }
        public string Area { get; set; }
        public string Servico { get; set; }

        public List<string> Palavras { get; set; } = new List<string>();
        

       
    }
}