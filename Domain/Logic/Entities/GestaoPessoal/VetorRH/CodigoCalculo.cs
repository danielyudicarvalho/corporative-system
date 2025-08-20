namespace Domain.Logic.Entities.GestaoPessoal.VetorRH
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    public class CodigoCalculo
    {
        public int NumeroEmpresaID { get; set; }
        public int CodigoCalculoID { get; set; }
        public ETipoCaluloVotorRH TipoCalculo { get; set; }
        public DateTime DataPagamento { get; set; }
        public DateTime DataCompetencia { get; set; }

        private short _numemp;
        public int _codcal; 
        private short _tipcal;
        private DateTime? _datpag;
        private DateTime? _perref;


        public short tipcal
        {
            get => _tipcal;
            set
            {
                _tipcal = value;
                TipoCalculo = (ETipoCaluloVotorRH) value;
            }
        }
        public short numemp
        {
            get => _numemp;
            set
            {
                _numemp = value;
                NumeroEmpresaID = value;
            }
        }
        public int codcal
        {
            get => _codcal;
            set
            {
                _codcal = value;
                CodigoCalculoID = value;
            }
        }
        public DateTime? datpag
        {
            get => _datpag;
            set
            {
                _datpag = value;
                DataPagamento = value ?? DateTime.MinValue;
            }
        }

        public DateTime? perref
        {
            get => _perref;

            set
            {
                _perref = value;
                DataCompetencia = value ?? DateTime.MinValue;
            }
        }

        public List<int> ObterAnos(IList<CodigoCalculo> codigosDeCalculos)
        {
            return codigosDeCalculos.Select(t => t.DataCompetencia.Year).Distinct().OrderByDescending(a=>a).ToList();
        }

        public List<CodigoCalculo> ObterPorAno(IList<CodigoCalculo> codigosDeCalculos,int ano)
        {
            return codigosDeCalculos.Where(t => t.DataCompetencia.Year == ano).Distinct().OrderByDescending(a=>a.DataPagamento).ToList();
        }
    }

    public enum ETipoCaluloVotorRH 
    {
        _Salário_Mensal =  11,
        _Adiantamento_de_13º = 31,
        _13º_Integral =32
    }
}
