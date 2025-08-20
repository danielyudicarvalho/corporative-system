namespace Application.ViewModel.SistemaLegado
{
    using Base;
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.ConstantTypes.Galera;
    public class ArtLegadoViewModel : BaseViewModel
    {
        public long ArtID { get; set; } // int(16) unsigned NOT NULL auto_increment,
        public string NumeroArt { get; set; } // varchar(30) NOT NULL,
        public byte SituacaoAtual { get; set; } // tinyint(1) NOT NULL,
        public string Contratante { get; set; } // varchar(80) NOT NULL,
        public string CpfCnpjContratante { get; set; } // varchar(18) NOT NULL,
        public string NomeProprietario { get; set; } // varchar(80) NOT NULL,
        public string CpfCnpjProprietario { get; set; } // varchar(18) NOT NULL,
        public ETipoArtGalera TipoArt { get; set; }
        public EModeloARTGalera ModeloArt { get; set; }
        public int ProfissionalID { get; set; } // int(11) NOT NULL,
        public string Sistema { get; set; } // char(1) NOT NULL,
        public DateTime? DataSituacao { get; set; } // date NOT NULL,
        public DateTime? DataBaixa { get; set; } // date NOT NULL,
        public DateTime? DataCadastro { get; set; } // date NOT NULL,
        public decimal Valor { get; set; }
        public string LogradouroObra { get; set; } // varchar(60) NOT NULL,
        public string BairroObra { get; set; } // varchar(60) NOT NULL,
        public string CepObra { get; set; } // varchar(12) NOT NULL,
        public string NumeroArtVinculada { get; set; }
        public string Observacao { get; set; }
        public int EmpresaID { get; set; } // int(11) NOT NULL, //public string emre_t { get; set; } // int(11) NOT NULL,

        public ETipoArt TipoArtValorID { get; set; }
        public ESituacaoART SituacaoValorID { get; set; }
        public bool EstaValida { get; set; }
    }
}
