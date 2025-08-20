namespace Domain.Logic.Entities.Galera
{
    using Commons.Util;
    using System;
    using System.Collections.Generic;

    public class ProfissionalSistemaLegado // tabela ddono001
    {
        public int ProfissionalPocoID { get; set; }                       //cdpr_t - INT(10)
        public string Nome { get; set; }                                  // nome  - VARCHAR(50)
        public string CPF { get; set; }                                   // cpf   - VARCHAR(11)
        public string NumeroRegistro { get; set; }                        // ncar  - VARCHAR(15)
        public string NumeroVisto { get; set; }                           // nuvi  - INT(4)
        public string TipoProfissional { get; set; }                      // tipo  - CHAR(2)
        public DateTime? DataValidadeProfissionalProvisorio { get; set; } // dtva  - DATE
        public int SituacaoPocoID { get; set; }                           // moti  - INT(4)
        public string Naturalidade { get; set; }                          //`natu` varchar(30) NOT NULL,
        public int CidadeID { get; set; }                                 //`cida` int(5) NOT NULL default '0',
        public string Complemento { get; set; }                           //`complemento` varchar(30) NOT NULL default '',
        public string Endereco { get; set; }                              //`ende` varchar(80) NOT NULL,
        public string Bairro { get; set; }                                //`bair` varchar(50) NOT NULL,
        public string Estado { get; set; }                                //`esta` char(2) NOT NULL,
        public string TipoEndereco { get; set; }                          //`sien` char(1) NOT NULL default '0',
        public string Cep { get; set; }                                   //`cep` varchar(8) NOT NULL,
        public string DDD { get; set; }                                   //`ddd` varchar(5) NOT NULL,
        public string Ramal { get; set; }                                 //`raml` smallint(5) NOT NULL default '0',
        public string Celular { get; set; }                               //`celular` varchar(30) NOT NULL,
        public string Fax { get; set; }                                   //`fax` varchar(30) NOT NULL default '0',
        public string Email { get; set; }                                 //`mail` varchar(50) NOT NULL,
        public string Pais { get; set; }                                  //`pais` varchar(20) NOT NULL,
        public string Senha { get; set; }                                 //public object senha { get; set; } //`senha` varchar(50) NOT NULL,
        public DateTime DataValidadeAnuidade { get; set; }                // dte1

        public virtual SituacaoResponsavelGaleraPoco Situacao { get; set; }

        public virtual ICollection<ProfissionalTituloSistemaLegado> Titulos { get; set; } = new List<ProfissionalTituloSistemaLegado>();

        public override string ToString()
        {
            return $"{CPF.FormatarCPF()} - {Nome}";
        }

        //public object naut { get; set; } //`naut` varchar(50) NOT NULL,
        //public object nopa { get; set; } //`nopa` varchar(50) NOT NULL,
        //public object noma { get; set; } //`noma` varchar(50) NOT NULL,
        //public object dtna { get; set; } //`dtna` date NOT NULL,
        //public object sexo { get; set; } //`sexo` char(1) NOT NULL,
        //public object naci { get; set; } //`naci` varchar(30) NOT NULL,
        //public object esci { get; set; } //`esci` char(1) NOT NULL,
        //public object tisa { get; set; } //`tisa` char(2) NOT NULL,
        //public object farh { get; set; } //`farh` char(1) NOT NULL,
        //public object iden { get; set; } //`iden` varchar(18) NOT NULL,
        //public object expe { get; set; } //`expe` varchar(6) NOT NULL,
        //public object esem { get; set; } //`esem` char(2) NOT NULL,
        //public object dtem { get; set; } //`dtem` date NOT NULL,
        //public object tere { get; set; } //`tere` varchar(30) NOT NULL default '0',
        //public object teco { get; set; } //`teco` varchar(30) NOT NULL default '0',
        //public object dtex { get; set; } //`dtex` date NOT NULL,
        //public object dtvi { get; set; } //`dtvi` date NOT NULL,
        //public object nca1 { get; set; } //`nca1` varchar(15) NOT NULL,
        //public object tip1 { get; set; } //`tip1` char(2) NOT NULL,
        //public object dte1 { get; set; } //`dte1` date NOT NULL,
        //public object dtv1 { get; set; } //`dtv1` date NOT NULL,
        //public object dtpr { get; set; } //`dtpr` date NOT NULL,
        //public object dtfi { get; set; } //`dtfi` date NOT NULL,
        //public object dtca { get; set; } //`dtca` date NOT NULL,
        //public object dtis { get; set; } //`dtis` date NOT NULL,
        //public object dtfs { get; set; } //`dtfs` date NOT NULL,
        //public object cnp { get; set; } //`cnp` varchar(15) NOT NULL,
        //public object dtat { get; set; } //`dtat` date NOT NULL,
        //public object atde { get; set; } //`atde` tinyint(1) NOT NULL default '0',
        //public object obs { get; set; } //`obs` longtext NOT NULL,
        //public object senha { get; set; } //`senha` varchar(50) NOT NULL,
        //public object bloquear_art { get; set; } //`bloquear_art` enum('0','1') NOT NULL default '0',
        //public object bloquear_ra { get; set; } //`bloquear_ra` enum('0','1') NOT NULL default '0',
        //public object titele { get; set; } //`titele` varchar(15) NOT NULL,
        //public object zona { get; set; } //`zona` char(3) NOT NULL,
        //public object sessao { get; set; } //`sessao` varchar(4) NOT NULL,
        //public object municipio { get; set; } //`municipio` int(5) NOT NULL,
        //public object uf { get; set; } //`uf` char(2) NOT NULL,
        //public object dtinicontrato { get; set; } //`dtinicontrato` date NOT NULL,
        //public object dtfimcontrato { get; set; } //`dtfimcontrato` date NOT NULL,
        //public object rnpassiste { get; set; } //`rnpassiste` varchar(20) NOT NULL,
        //public object cpfassiste { get; set; } //`cpfassiste` varchar(18) NOT NULL,
        //public object nomeassiste { get; set; } //`nomeassiste` varchar(45) NOT NULL,
        //public object dtinivinculo { get; set; } //`dtinivinculo` date NOT NULL,
        //public object dtfimvinculo { get; set; } //`dtfimvinculo` date NOT NULL,
        //public object portador { get; set; } //`portador` enum('N','V','A','L','O') NOT NULL default 'N',
        //public object data_cad { get; set; } //`data_cad` date NOT NULL,
        //public object mase { get; set; } //`mase` enum('S','N') NOT NULL default 'N',
        //public object ra_envio_ra { get; set; } //`ra_envio_ra` tinyint(1) NOT NULL,
        //public object datatu { get; set; } //`datatu` date NOT NULL,
        //public object valvis { get; set; } //`valvis` date NOT NULL,
        //public object sic { get; set; } //`sic` enum('N','S') NOT NULL default 'N',
        //public object nreg { get; set; } //`nreg` varchar(7) NOT NULL,
        //public object tipo_reg { get; set; } //`tipo_reg` char(2) NOT NULL,
        //public object dt_reg_prov { get; set; } //`dt_reg_prov` varchar(8) NOT NULL,
        //public object caixa_postal { get; set; } //`caixa_postal` char(0) NOT NULL,
        //public object situacao_processo { get; set; } //`situacao_processo` varchar(4) NOT NULL,
        //public object remido { get; set; } //`remido` char(1) NOT NULL,
        //public object remido_uf { get; set; } //`remido_uf` char(2) NOT NULL,
        //public object remido_data { get; set; } //`remido_data` varchar(8) NOT NULL,
        //public object gap_codnatu { get; set; } //`gap_codnatu` varchar(18) NOT NULL,
        //public object loc_trab { get; set; } //`loc_trab` int(5) NOT NULL,
        //public object gap_parcelas { get; set; } //`gap_parcelas` tinyint(3) NOT NULL,
        //public object codent { get; set; } //`codent` tinyint(3) unsigned NOT NULL,
        //public object ende_corres { get; set; } //`ende_corres` varchar(50) NOT NULL default '',
        //public object bair_corres { get; set; } //`bair_corres` varchar(30) NOT NULL default '',
        //public object cida1_corres { get; set; } //`cida1_corres` int(10) NOT NULL,
        //public object esta_corres { get; set; } //`esta_corres` char(2) NOT NULL default '',
        //public object cep_corres { get; set; } //`cep_corres` varchar(10) NOT NULL default '',
        //public object ddd_corres { get; set; } //`ddd_corres` varchar(4) NOT NULL default '',
        //public object tere_corres { get; set; } //`tere_corres` varchar(12) NOT NULL default '',
        //public object complemento_corres { get; set; } //`complemento_corres` varchar(30) NOT NULL,
        //public object viu_corres { get; set; } //`viu_corres` enum('S','N') NOT NULL default 'N',
        //public object caixa_postal_corres { get; set; } //`caixa_postal_corres` varchar(30) NOT NULL,
        //public object mail_corres { get; set; } //`mail_corres` varchar(50) NOT NULL,
        //public object raml_corres { get; set; } //`raml_corres` varchar(5) NOT NULL,
        //public object celular_corres { get; set; } //`celular_corres` varchar(30) NOT NULL,
        //public object teco_corres { get; set; } //`teco_corres` varchar(30) NOT NULL,
        //public object viu_corresx { get; set; } //`viu_corresx` enum('S','N') NOT NULL default 'S',
        //public object data_atua_corres { get; set; } //`data_atua_corres` date NOT NULL,
    }
}