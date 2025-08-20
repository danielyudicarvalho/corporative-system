namespace Domain.Logic.Entities.DepartamentoAssessoriaTecnica
{
    // classe para auxiliar a funcionalidade de inserir/ tramitar area de relato

    public class ProcessoInserirTramitarArea
    {
        public int ProcessoID { get; set; }
        public int? AreaResponsavelProcessoIDOrigem { get; set; }
        public int AreaID { get; set; } // destino(tramitar) ou nova area(inserir)
        public int? PessoaAreaID { get; set; } // se as areas do processo já foram distribuidas, vai ter que setar o relator
        public int? TituloProfissionalID { get; set; } // se o serviço pedir titulo, deve ser informado         
    }
}