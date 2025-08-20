using Core.Logic.Cadastro;

namespace Core.Logic.Art
{
    using ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class ObraServicoArt
    {
        public ObraServicoArt()
        {
            Enderecos = new HashSet<EnderecoArt>();
        }

        public int ContratanteArtID { get; set; }
        public DateTime DataCelebracaoContrato { get; set; }
        public string NumeroContrato { get; set; }
        public int? ConvenioID { get; set; }
        public decimal CustoObraValorContrato { get; set; }
        public ETipoAcaoInstitucional? TipoAcaoInstitucionalValorID { get; set; }
        public string NumeroConvenio { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime PrevisaoTermino { get; set; }
        public string Finalidade { get; set; }
        public int? CodigoObraPublica { get; set; }
        public string NomeProprietario { get; set; }
        public string CpfCnpjProprietario { get; set; }
        public bool? AtividadeRealizadaEscritorioProfissional { get; set; }
        public bool EhAposteriori { get; set; }
        public bool EhPericiaJudicial { get; set; }

        public virtual ContratanteArt ContratanteArt { get; set; }
        public virtual Convenio Convenio { get; set; }

        public virtual ICollection<EnderecoArt> Enderecos { get; set; }
    }
}
