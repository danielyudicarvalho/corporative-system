namespace Domain.Logic.Entities.Fiscalizacao
{
    using Architecture;
    using Art;
    using Commons.Util;
    using Entities.Cadastro;
    using System;
    using System.Collections.Generic;

    public class EnderecoFiscalizacao : BaseEntity
    {
        public EnderecoFiscalizacao() { }

        public EnderecoFiscalizacao(EnderecoArt endereco)
        {
            Cep = endereco.Cep;
            Complemento = endereco.Complemento;
            Numero = endereco.Numero;
            Bairro = endereco.Bairro;
            Logradouro = endereco.Logradouro;
            MunicipioID = endereco.MunicipioID;
        }

        public EnderecoFiscalizacao(Endereco endereco)
        {
            Cep = endereco.Cep;
            Complemento = endereco.Complemento;
            Numero = endereco.Numero;
            Bairro = endereco.Bairro;
            Logradouro = endereco.Logradouro;
            CaixaPostal = endereco.CaixaPostal;
            MunicipioID = endereco.MunicipioID;
        }

        public int EnderecoFiscalizacaoID { get; set; }
        public string Logradouro { get; set; }
        public string Numero { get; set; }
        public string Cep { get; set; }
        public string Bairro { get; set; }
        public int? MunicipioID { get; set; }
        public string Complemento { get; set; }
        public int? CoordenadaGeograficaID { get; set; }
        public string CaixaPostal { get; set; }
        public bool NaoEncontradoNoGoogle { get; set; }

        public virtual Municipio Municipio { get; set; }
        public virtual CoordenadaGeografica CoordenadaGeografica { get; set; }

        public virtual ICollection<FichaVisita.FichaVisita> FichasEnderecoObra { get; set; }

        public void AdicionarCoordenadaDD(decimal latitude, decimal longitude)
        {
            CoordenadaGeografica = CoordenadaGeografica ?? new CoordenadaGeografica();
            CoordenadaGeografica.ConverterCoordenadaDDemDMS(latitude, longitude);
            if (!CoordenadaGeografica.EhValido)
            {
                AdicionarMensagens(CoordenadaGeografica.ObterMensagens());
                EhValido = false;
                CoordenadaGeografica = null;
            }
        }

        public void Atualizar(EnderecoFiscalizacao endereco)
        {
            Logradouro = endereco.Logradouro;
            Numero = endereco.Numero;
            Cep = endereco.Cep;
            Bairro = endereco.Bairro;
            MunicipioID = endereco.MunicipioID;
            Complemento = endereco.Complemento;
            CaixaPostal = endereco.CaixaPostal;
            NaoEncontradoNoGoogle = false;

            if (endereco.CoordenadaGeografica != null)
            {
                if (CoordenadaGeografica == null)
                    CoordenadaGeografica = endereco.CoordenadaGeografica;
                else
                    CoordenadaGeografica.Atualizar(endereco.CoordenadaGeografica);
            }

            EstadoValido();
        }

        public EnderecoFiscalizacao Clone()
        {
            return new EnderecoFiscalizacao
            {
                Logradouro = Logradouro,
                Numero = Numero,
                Cep = Cep,
                Bairro = Bairro,
                MunicipioID = MunicipioID,
                Complemento = Complemento,
                CaixaPostal = CaixaPostal,
                CoordenadaGeografica = CoordenadaGeograficaID.HasValue ? CoordenadaGeografica.Clone() : null
            };
        }

        public string EnderecoCompleto => string.IsNullOrEmpty(CaixaPostal)
            ? $"{Logradouro} N° {Numero} - {Bairro}, {Municipio?.Nome} - {Municipio?.UnidadeFederativa?.UF}, {Cep.FormatarCep()}"
            : $"Caixa Postal: {CaixaPostal}, {Municipio?.Nome} - {Municipio?.UnidadeFederativa?.UF}, {Cep.FormatarCep()}";

        public override string ToString()
        {
            return string.IsNullOrEmpty(CaixaPostal) ?
                $"{Logradouro}, {Numero} {Bairro}{(!string.IsNullOrWhiteSpace(Complemento)? $", {Complemento}" : string.Empty)} {Cep.FormatarCep()} - {Municipio?.Nome}/{Municipio?.UnidadeFederativa?.UF}" :
                $"Caixa Postal: {CaixaPostal}{(!string.IsNullOrWhiteSpace(Complemento) ? $", {Complemento}" : string.Empty)} {Cep.FormatarCep()} {Municipio?.Nome}/{Municipio?.UnidadeFederativa?.UF}";
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Cep.RemoveMascara()))
            {
                AdicionarMensagem("Informe o CEP!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            else
            {
                Cep = Cep.RemoveMascara();
                if (Cep.Length != 8)
                {
                    AdicionarMensagem("CEP deve conter 8 dígitos!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                }
            }

            if (!(MunicipioID > 0))
            {
                AdicionarMensagem("Informe o Município!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (string.IsNullOrEmpty(CaixaPostal))
            {
                if (string.IsNullOrEmpty(Logradouro))
                {
                    AdicionarMensagem("Informe o Logradouro!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                }

                if (string.IsNullOrEmpty(Numero))
                {
                    AdicionarMensagem("Informe o Número!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                }

                if (string.IsNullOrEmpty(Bairro))
                {
                    AdicionarMensagem("Informe o Bairro!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                }

                if (CoordenadaGeografica != null && !CoordenadaGeografica.EstadoValido())
                {
                    AdicionarMensagens(CoordenadaGeografica.ObterMensagens());
                    EhValido = false;
                }
            }

            return EhValido;
        }

        public bool GetHashcode(Object obj)
        {
            if (!(obj is EnderecoFiscalizacao enderecoFiscalizacao)) return false;

            return Logradouro == enderecoFiscalizacao.Logradouro
                && Numero == enderecoFiscalizacao.Numero
                && Cep == enderecoFiscalizacao.Cep
                && Bairro == enderecoFiscalizacao.Bairro
                && MunicipioID == enderecoFiscalizacao.MunicipioID
                && Complemento == enderecoFiscalizacao.Complemento
                && CoordenadaGeografica?.LatitudeGrau == enderecoFiscalizacao.CoordenadaGeografica?.LatitudeGrau
                && CoordenadaGeografica?.LatitudeMinuto == enderecoFiscalizacao.CoordenadaGeografica?.LatitudeMinuto
                && CoordenadaGeografica?.LatitudeSegundo == enderecoFiscalizacao.CoordenadaGeografica?.LatitudeSegundo
                && CoordenadaGeografica?.LongitudeGrau == enderecoFiscalizacao.CoordenadaGeografica?.LongitudeGrau
                && CoordenadaGeografica?.LongitudeMinuto == enderecoFiscalizacao.CoordenadaGeografica?.LongitudeMinuto
                && CoordenadaGeografica?.LongitudeSegundo == enderecoFiscalizacao.CoordenadaGeografica?.LongitudeSegundo
                && CoordenadaGeografica?.TipoPosicaoGeograficaLatitudeValorID == enderecoFiscalizacao.CoordenadaGeografica?.TipoPosicaoGeograficaLatitudeValorID
                && CoordenadaGeografica?.TipoPosicaoGeograficaLongitudeValorID == enderecoFiscalizacao.CoordenadaGeografica?.TipoPosicaoGeograficaLongitudeValorID;
        }
    }
}