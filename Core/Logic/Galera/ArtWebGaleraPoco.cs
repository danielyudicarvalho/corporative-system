namespace Core.Logic.Galera
{
    using ConstantTypes.Galera;
    using System;
    using System.Collections.Generic;

    public class ArtWebGaleraPoco
    {
        public ArtWebGaleraPoco()
        {
            this.Contratantes = new List<ArtContratanteGaleraPoco>();
            //Arts = new List<ArtGaleraPoco>();
        }

        public int ArtID { get; set; }
        public string NumeroArt { get; set; }
        public string Registro { get; set; }
        public int Visto { get; set; }
        public string Nome { get; set; }
        public int Titulo { get; set; }
        public string CpfCnpjProfissional { get; set; }
        public string Endereco { get; set; }
        public string Bairro { get; set; }
        public int Cidade { get; set; }
        public string Cep { get; set; }
        public string Fone { get; set; }
        public string Empresa { get; set; }
        public string CnpjEmpresa { get; set; }
        public string Contratante { get; set; }
        public string CpfCnpjContratante { get; set; }
        public string EnderecoContratante { get; set; }
        public string BairroContratante { get; set; }
        public int CidadeContratante { get; set; }
        public string CepContratante { get; set; }
        public string FoneContratante { get; set; }
        public string Proprietario { get; set; }
        public string CpfCnpjProprietario { get; set; }
        public string EnderecoObra { get; set; }
        public string BairroObra { get; set; }
        public int CidadeObra { get; set; }
        public string CepObra { get; set; }
        public string FoneObra { get; set; }
        public decimal Taxa { get; set; }
        public int CidadeArt { get; set; }
        public int Situacao { get; set; }
        public string SituacaoNome
        {
            // Situações do registro na 'Galera'
            // 1 - Pode Editar
            // 2 - Não Pode Editar
            // 3 - Pago
            // 4 - Substituida
            // 9 - Excluída
            get
            {
                switch (Situacao)
                {
                    case 1:
                        return "Pode Editar";
                    case 2:
                        return "Não Pode Editar";
                    case 3:
                        return "Pago";
                    case 4:
                        return "Substituido";
                    case 9:
                        return "Excluído";
                    default:
                        return " - ";
                }
            }
        }
        public DateTime? DataPagamento { get; set; }
        public DateTime? DataEmissao { get; set; }        
        public decimal ValorPagamento { get; set; }
        public ETipoArtWebGalera TipoArt { get; set; }

        //public virtual ICollection<ArtGaleraPoco> Arts { get; set; }
        public virtual ICollection<ArtContratanteGaleraPoco> Contratantes { get; set; }
    }
}
