using System.Collections.Generic;
using System;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Cadastro;

namespace Domain.Logic.Entities.Receituario
{
    public class LocalDescarteEmbalagem
    {
        public int LocalDescarteEmbalagemID { get; set; }
        public string Nome { get; set; }
        public ETipoLocalDescarteEmbalagem TipoLocalDescarteEmbalagemValorID { get; set; }
        public string Endereco { get; set; }
        public string Bairro { get; set; }
        public string Cep { get; set; }
        public int MunicipioID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Municipio Municipio { get; set; }
        public virtual ICollection<ReceitaAgronomica> ReceitasAgronomicas { get; set; }

        public override string ToString()
        {
            return $"{Nome} - {Endereco}";
        }
    }
}
