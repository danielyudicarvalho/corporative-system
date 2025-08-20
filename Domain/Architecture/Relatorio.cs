namespace Domain.Architecture
{
    using System;
    using Logic.ConstantTypes;

    public class Relatorio : BaseEntity
    {
        public EFormatoImpressao Formato { get; set; }
        public int? ID { get; set; }
        public DateTime? DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public ESituacao Situacao { get; set; }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}
