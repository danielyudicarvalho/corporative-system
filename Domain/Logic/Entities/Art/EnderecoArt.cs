namespace Domain.Logic.Entities.Art
{
    using Architecture;
    using Cadastro;
    using Commons.Util;
    using ConstantTypes.Cadastro;
    using System;
    using System.Collections.Generic;

    public class EnderecoArt : BaseEntity
    {
        private bool _excluir;

        public int EnderecoArtID { get; set; }
        public string Logradouro { get; set; }
        public string Numero { get; set; }
        public string Cep { get; set; }
        public string Bairro { get; set; }
        public int? MunicipioID { get; set; }
        public int PaisID { get; set; }
        public string Complemento { get; set; }
        public string Cidade { get; set; }
        public string Estado { get; set; }
        public int? CoordenadaGeograficaID { get; set; }

        public virtual Municipio Municipio { get; set; }
        public virtual Pais Pais { get; set; }
        public virtual CoordenadaGeografica CoordenadaGeografica { get; set; }

        public virtual ICollection<ContratanteArt> Contratantes { get; set; } = new List<ContratanteArt>();
        public virtual ICollection<VinculoContratual> VinculosContratuais { get; set; } = new List<VinculoContratual>();
        public virtual ICollection<ObraServicoArt> ObrasServicos { get; set; } = new HashSet<ObraServicoArt>();

        public EnderecoArt Clone()
        {
            return new EnderecoArt
            {
                Bairro = Bairro,
                Cep = Cep,
                Cidade = Cidade,
                Complemento = Complemento,
                Estado = Estado,
                Logradouro = Logradouro,
                MunicipioID = MunicipioID,
                Numero = Numero,
                PaisID = PaisID,
                CoordenadaGeografica = CoordenadaGeografica?.Clone()
            };
        }


        public string ObterLogradouroNumero()
        {
            return $"{Logradouro}, {Numero}";
        }

        public override string ToString()
        {
            return $"{Logradouro}, {Numero} - {Bairro} - {Municipio?.Nome ?? Cidade}/{Municipio?.UnidadeFederativa?.UF ?? Estado} {Cep.FormatarCep()} {Complemento}".Trim();
        }

        public bool GetHashcode(Object obj)
        {
            if (!(obj is EnderecoArt enderecoArt)) return false;

            return Logradouro == enderecoArt.Logradouro
                && Numero == enderecoArt.Numero
                && Cep == enderecoArt.Cep
                && Bairro == enderecoArt.Bairro
                && MunicipioID == enderecoArt.MunicipioID
                && PaisID == enderecoArt.PaisID
                && Complemento == enderecoArt.Complemento
                && Cidade == enderecoArt.Cidade
                && Estado == enderecoArt.Estado
                && CoordenadaGeografica?.LatitudeGrau == enderecoArt.CoordenadaGeografica?.LatitudeGrau
                && CoordenadaGeografica?.LatitudeMinuto == enderecoArt.CoordenadaGeografica?.LatitudeMinuto
                && CoordenadaGeografica?.LatitudeSegundo == enderecoArt.CoordenadaGeografica?.LatitudeSegundo
                && CoordenadaGeografica?.LongitudeGrau == enderecoArt.CoordenadaGeografica?.LongitudeGrau
                && CoordenadaGeografica?.LongitudeMinuto == enderecoArt.CoordenadaGeografica?.LongitudeMinuto
                && CoordenadaGeografica?.LongitudeSegundo == enderecoArt.CoordenadaGeografica?.LongitudeSegundo
                && CoordenadaGeografica?.TipoPosicaoGeograficaLatitudeValorID == enderecoArt.CoordenadaGeografica?.TipoPosicaoGeograficaLatitudeValorID
                && CoordenadaGeografica?.TipoPosicaoGeograficaLongitudeValorID == enderecoArt.CoordenadaGeografica?.TipoPosicaoGeograficaLongitudeValorID;
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Logradouro))
                AdicionarQuebraDeRegra("Informe o Logradouro!");
            else if (Logradouro.Length > 100)
                AdicionarQuebraDeRegra("O logradouro deve possuir no máximo 100 caracteres!");

            if (string.IsNullOrEmpty(Numero))
                AdicionarQuebraDeRegra("Informe o Número!");
            else if (Numero.Length > 20)
                AdicionarQuebraDeRegra("O número deve possuir no máximo 20 caracteres!");

            if (string.IsNullOrEmpty(Bairro))
                AdicionarQuebraDeRegra("Informe o Bairro!");
            else if (Bairro.Length > 100)
                AdicionarQuebraDeRegra("O bairro deve possuir no máximo 100 caracteres!");

            if (!string.IsNullOrEmpty(Complemento) && Complemento.Length > 100)
                AdicionarQuebraDeRegra("O complemento deve possuir no máximo 100 caracteres!");

            if (PaisID <= 0)
            {
                AdicionarQuebraDeRegra("Informe o País!");
                return EhValido;
            }

            if (PaisID == (int)EPais.Brasil)
            {
                if (string.IsNullOrEmpty(Cep.RemoveMascara()))
                    AdicionarQuebraDeRegra("Informe o CEP!");
                else
                {
                    Cep = Cep.RemoveMascara();
                    if (Cep.Length != 8)
                        AdicionarQuebraDeRegra("CEP deve conter 8 dígitos!");
                }

                if (!MunicipioID.HasValue || MunicipioID <= 0)
                    AdicionarQuebraDeRegra("Informe o Município!");
            }
            else
            {
                if (MunicipioID.HasValue)
                    AdicionarQuebraDeRegra($"Não é permitido informar um país diferente do {EPais.Brasil.Descricao()} quando o cep for {Cep.FormatarCep()}!");

                if (string.IsNullOrEmpty(Cidade))
                    AdicionarQuebraDeRegra("Informe o Cidade!");

                if (string.IsNullOrEmpty(Estado))
                    AdicionarQuebraDeRegra("Informe o Estado!");
            }

            if (CoordenadaGeografica != null)
            {
                CoordenadaGeografica.EhValido = true;
                CoordenadaGeografica.LimparMensagem();

                if (!CoordenadaGeografica.EstadoValido())
                    AdicionarQuebrasDeRegra(CoordenadaGeografica.ObterMensagens());
            }

            return EhValido;
        }

        internal void MarcarParaExcluir()
        {
            _excluir = true;
        }

        public bool DeveExcluir()
        {
            return _excluir;
        }

        internal void CopiarDadosTela(EnderecoArt enderecoTela)
        {
            Logradouro = enderecoTela?.Logradouro;
            Numero = enderecoTela?.Numero;
            Cep = enderecoTela?.Cep;
            Bairro = enderecoTela?.Bairro;
            MunicipioID = enderecoTela?.MunicipioID ?? 0;
            Complemento = enderecoTela?.Complemento;
            Cidade = enderecoTela?.Cidade;
            Estado = enderecoTela?.Estado;
            PaisID = enderecoTela?.PaisID ?? 0;

            if (enderecoTela?.CoordenadaGeografica == null)
                CoordenadaGeograficaID = null;
            else
            {
                CoordenadaGeografica = CoordenadaGeografica ?? new CoordenadaGeografica();
                CoordenadaGeografica.CopiarDadosTela(enderecoTela.CoordenadaGeografica);
            }
        }
    }
}