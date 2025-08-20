namespace Domain.Logic.Entities.Galera
{
    using Commons.Util;
    using Financeiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class EmpresaSistemaLegado // tabela ddono007
    {
        public int EmpresaPocoID { get; set; }                          // codigo - INT(11)
        public string NumeroRegistro { get; set; }                      // nreg   - VARCHAR(20)
        public string NumeroVisto { get; set; }                         // numvi  - VARCHAR(20)
        public string RazaoSocial { get; set; }                         // raso   - VARCHAR(55)
        public string CNPJ { get; set; }                                // cgc    - VARCHAR(14)
        public string TipoEmpresa { get; set; }                         // tiem   - CHAR(1)  
        public DateTime DataValidade { get; set; }                      // valvis - DATE
        public int SituacaoPocoID { get; set; }                         // siem   - INT(4)
        public string Complemento { get; set; }                         //`comple` varchar(10) NOT NULL,
        public string Endereco { get; set; }                            //`ende` varchar(50) NOT NULL,
        public string Bairro { get; set; }                              //`bair` varchar(50) NOT NULL,
        public string Estado { get; set; }                              //`esta` char(2) NOT NULL,
        public int CidadeID { get; set; }                               //`cida` int(3) unsigned NOT NULL,
        public string Cep { get; set; }                                 //`cep` varchar(10) NOT NULL,
        public string Telefone { get; set; }                            //`tele` varchar(30) NOT NULL,
        public string DDD { get; set; }                                 //`ddd` char(3) NOT NULL,
        public string Fax { get; set; }                                 //`fax` varchar(30) NOT NULL,
        public string Email { get; set; }                               //`mail` varchar(60) NOT NULL,
        public string CaixaPostal { get; set; }                         //`caixapost` char(1) NOT NULL,
        public string SituEndereco { get; set; }                        //`situend` char(1) NOT NULL,
        public string NomeFantasia { get; set; }                        //public object nofa { get; set; }//`nofa` varchar(55) NOT NULL,

        public virtual SituacaoResponsavelGaleraPoco Situacao { get; set; }

        public virtual ICollection<AnuidadeEmpresaGaleraPoco> Anuidades { get; set; } = new List<AnuidadeEmpresaGaleraPoco>();

        public List<AnuidadeEmpresaGaleraPoco> ObterAnuidadesPorCnpjEExercicios(int[] exercicios)
        {
            return Anuidades.Where(a => exercicios.Contains(a.ExercicioAnuidade)).ToList();
        }

        //public string EnderecoCorrespondencia { get; set; }//`ende_corres` varchar(50) NOT NULL default '',
        //public string BairroCorrespondencia { get; set; }//`bair_corres` varchar(30) NOT NULL default '',
        //public int CidadeCorrespondencia { get; set; }//`cida_corres` int(10) NOT NULL,
        //public string EstadoCorrespondencia { get; set; }//`esta_corres` char(2) NOT NULL default '',
        //public string CepCorrespondencia { get; set; }//`cep_corres` varchar(10) NOT NULL default '',
        //public string DDDCorrespondencia { get; set; }//`ddd_corres` varchar(4) NOT NULL default '',
        //public string TelefoneCorrespondencia { get; set; }//`tele_corres` varchar(12) NOT NULL default '',
        //public string ViuCorrespondencia { get; set; }//`viu_corres` enum('S','N') NOT NULL default 'N',
        //public string ViuCorrespondenciax { get; set; }//`viu_corresx` enum('S','N') NOT NULL default 'S',
        //public object cne { get; set; }//`cne` varchar(12) NOT NULL,
        //public object uatu { get; set; }//`uatu` date NOT NULL,
        //public object fivi { get; set; }//`fivi` enum('L','O') default 'O',
        //public object obs { get; set; }//`obs` text NOT NULL,
        //public object dtsi { get; set; }//`dtsi` date NOT NULL,
        //public object senha { get; set; }//`senha` varchar(15) NOT NULL,
        //public object reg_junta { get; set; }//`reg_junta` varchar(20) NOT NULL,
        //public object mase { get; set; }//`mase` enum('S','N') default 'N',
        //public object artmm { get; set; }//`artmm` enum('N','S') default 'N',
        //public object nulo { get; set; }//`nulo` varchar(8) NOT NULL,
        //public object grupoempr { get; set; }//`grupoempr` char(3) NOT NULL,
        //public object coment01 { get; set; }//`coment01` varchar(70) NOT NULL,
        //public object coment02 { get; set; }//`coment02` varchar(70) NOT NULL,
        //public object avaliacao { get; set; }//`avaliacao` char(1) NOT NULL,
        //public object dtavaliacao { get; set; }//`dtavaliacao` date NOT NULL,
        //public object gap_tip_cap { get; set; }//`gap_tip_cap` varchar(13) NOT NULL,
        //public object gap_dt_insc { get; set; }//`gap_dt_insc` varchar(20) NOT NULL,
        //public object gap_faixa_cap { get; set; }//`gap_faixa_cap` varchar(16) NOT NULL,
        //public object gap_parcelas { get; set; }//`gap_parcelas` tinyint(3) unsigned NOT NULL,
        //public object obs2 { get; set; }//`obs2` text NOT NULL,        
        //public object tire { get; set; }//`tire` char(3) NOT NULL,
        //public object dtex { get; set; }//`dtex` date NOT NULL,
        //public object dtva { get; set; }//`dtva` date NOT NULL,
        //public object mafi { get; set; }//`mafi` char(1) NOT NULL,
        //public object cafi { get; set; }//`cafi` decimal(14,2) NOT NULL,
        //public object cama { get; set; }//`cama` decimal(14,2) NOT NULL,
        //public object dtca { get; set; }//`dtca` date NOT NULL,

        public override string ToString()
        {
            return $"{CNPJ.FormatarCNPJ()} - {RazaoSocial ?? NomeFantasia}";
        }
    }
}