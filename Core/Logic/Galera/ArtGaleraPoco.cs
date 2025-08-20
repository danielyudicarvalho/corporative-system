using Core.Logic.ConstantTypes.Art;

namespace Core.Logic.Galera
{
    using ConstantTypes.Galera;
    using System;
    using System.Collections.Generic;
    using ConstantTypes;
    using Art;
    using Cadastro;

    public class ArtGaleraPoco
    {
        public ArtGaleraPoco()
        {
            Atividades = new HashSet<AtividadeArtGaleraPoco>();
        }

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
        public ArtWebGaleraPoco ArtWeb { get; set; }
        public decimal Valor { get; set; }
        public string LogradouroObra { get; set; } // varchar(60) NOT NULL,
        public string BairroObra { get; set; } // varchar(60) NOT NULL,
        public string CepObra { get; set; } // varchar(12) NOT NULL,
        public string NumeroArtVinculada { get; set; }
        public string Observacao { get; set; }
        public int EmpresaID { get; set; } // int(11) NOT NULL, //public string emre_t { get; set; } // int(11) NOT NULL,

        public ETipoArt TipoArtValorID => TipoArt == ETipoArtGalera.CARGO_FUNÇÃO ? ETipoArt.CARGO__FUNÇÃO : ModeloArt == EModeloARTGalera.ART_MM ? ETipoArt.MULTIPLA_MENSAL : ETipoArt.OBRA_SERVIÇO;
        public ESituacaoART SituacaoValorID => SituacaoAtual == (byte)ESituacaoArtGalera.VÁLIDA ? ESituacaoART.ATIVA : SituacaoAtual == (byte)ESituacaoArtGalera.BAIXADA ? ESituacaoART.BAIXADA : SituacaoAtual == (byte)ESituacaoArtGalera.CANCELADA ? ESituacaoART.CANCELADA : ESituacaoART.PENDENTE;
        public virtual ProfissionalGaleraPoco Profissional { get; set; }
        public virtual EmpresaGaleraPoco EmpresaContratada { get; set; }
        public virtual ICollection<AtividadeArtGaleraPoco> Atividades { get; set; }

        public Art CopiarArt()
        {
            return new Art
            {
                Numero = NumeroArt,
                TipoArtValorID = TipoArtValorID,
                Contratantes = new List<ContratanteArt>
                {
                    new ContratanteArt
                    {
                        CpfCnpjContratante = CpfCnpjContratante,
                        NomeContratante = NomeProprietario,
                        EnderecoArt = new EnderecoArt
                        {
                            Bairro = BairroObra,
                            Cep = CepObra,
                            Logradouro = LogradouroObra,
                            Numero = string.Empty,
                            Cidade = string.Empty,
                            Estado = string.Empty,
                            Complemento = string.Empty
                        }
                    }
                },
                SituacaoValorID = SituacaoValorID,
                DataConclusao = DataCadastro,
                NumeroArtVinculada = NumeroArtVinculada,
                Observacao = Observacao,
                Profissional = new ProfissionalSistema
                {
                    CpfCnpj = Profissional.CPF,
                    Nome = Profissional.Nome,
                    NumeroRegistro = Profissional.NumeroRegistro,
                    NumeroVisto = Profissional.NumeroVisto,
                    Email = Profissional.Email
                }
            };
        }
        //public string sisart { get; set; } // char(1) NOT NULL,
        //public string dtpr { get; set; } // date NOT NULL,
        //public string ncar { get; set; } // varchar(20) NOT NULL,

        //public string ttpr_t { get; set; } // int(6) NOT NULL,
        //public string prfone { get; set; } // varchar(30) NOT NULL,
        //public string prmail { get; set; } // varchar(80) NOT NULL,
        //public string ereg_t { get; set; } // varchar(12) NOT NULL,
               
        
        //public string endp { get; set; } // varchar(60) NOT NULL,
        //public string baip { get; set; } // varchar(60) NOT NULL,
        //public string cidacont_t { get; set; } // int(4) unsigned NOT NULL,
        //public string cepcont { get; set; } // varchar(12) NOT NULL,
        //public string foco { get; set; } // varchar(30) NOT NULL,
        //public string emco { get; set; } // varchar(80) NOT NULL,
        //public string fopr { get; set; } // varchar(30) NOT NULL,
        //public string caract2 { get; set; } // int(1) unsigned NOT NULL,
        //public string caract3 { get; set; } // int(3) unsigned NOT NULL,
        //public string pare { get; set; } // int(3) unsigned NOT NULL,
        //public string tipo { get; set; } // int(3) unsigned NOT NULL,
        //public string tpre { get; set; } // int(3) unsigned NOT NULL,
        //public string siob { get; set; } // int(3) unsigned NOT NULL,
        //public string arvi { get; set; } // varchar(16) NOT NULL,

        //public string foneobra { get; set; } // varchar(30) NOT NULL,
        //public string vlobra { get; set; } // decimal(10,2) NOT NULL,
        //public string vlhono { get; set; } // varchar(20) NOT NULL,
        //public string vltaxa { get; set; } // decimal(10,2) NOT NULL,
        //public string vain { get; set; } // date NOT NULL,
        //public string vaif { get; set; } // date NOT NULL,
        //public string nupa { get; set; } // int(6) NOT NULL,
        //public string area { get; set; } // decimal(10,3) NOT NULL,
        //public string acre { get; set; } // decimal(10,3) NOT NULL,
        //public string enre_t { get; set; } // tinyint(3) NOT NULL,
        //public string more { get; set; } // int(3) NOT NULL,
        //public string dese { get; set; } // text NOT NULL,
        //public string obsc { get; set; } // text NOT NULL,
        //public string dare { get; set; } // date NOT NULL,
        //public string atribuicao { get; set; } // int(3) NOT NULL,
        //public string nrnai { get; set; } // int(10) unsigned NOT NULL,
        //public string motsitu { get; set; } // text NOT NULL,
        //public string inf_compl { get; set; } // varchar(120) NOT NULL COMMENT 'informacoes complementares para CAT',
        //public string userid { get; set; } // int(10) unsigned NOT NULL,
    }
}
