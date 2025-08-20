using System.Collections.Generic;
using Core.Logic.Cadastro;
using Core.Logic.ConstantTypes;
using System;

namespace Core.Logic.Receituario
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


    }
}
