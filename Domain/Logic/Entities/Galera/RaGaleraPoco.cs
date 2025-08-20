namespace Domain.Logic.Entities.Galera
{
    public class RaGaleraPoco
    {
        public long Codigo { get; set; } // codigo        
        public string Cpf { get; set; } // cpf
        public string NumeroRegistro { get; set; } // registro
        public string Numero { get; set; } // numero
        public int SituacaoCodigo { get; set; } // situacao
        public string ProfissionalNome { get; set; } // nome
        public string PropriedadeNome { get; set; } // propriedade        
        public string ProdutorNome { get; set; } // produtor
        public string CpfCnpjProdutor { get; set; } // cpfcnpj
        public string CidadePropriedadeCodigo { get; set; } // cidprop
        public string Endereco { get; set; } // localizacao
        public long TituloCodigo { get; set; } // titulo
        public int CulturaCodigo { get; set; } // codcultura
        public decimal AreaATratarCodigo { get; set; } // areatratar
        public int DiagnosticoCodigo { get; set; } // tpdiagn        
    }
}
