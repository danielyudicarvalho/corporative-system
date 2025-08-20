using System;
using Domain.Architecture;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Autenticacao;

namespace Domain.Logic.Entities.Art.Cub
{
    public class ReferenciaCalculoCub : BaseEntity
    {
        public int ReferenciaCalculoCubID { get; set; }
        public decimal AreaReferencia { get; set; }
        public decimal CustoUnitarioBasico { get; set; }
        public decimal ValorMinimoContrato { get; set; }

        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public decimal CalcularCub(decimal area)
        {
            return area * CustoUnitarioBasico;
        }
        public bool AreaEhMaiorQueAreaMinima(decimal area)
        {
            return area > AreaReferencia;
        }
        public bool ValorContratoEstaAbaixoDoValorMinimo(decimal valorContrato)
        {
            return valorContrato < ValorMinimoContrato;
        }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}
