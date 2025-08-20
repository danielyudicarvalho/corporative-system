namespace Domain.Logic.Entities.Processo.Administrativo.Documento
{
    using System;
    using Commons.Util;
    using Architecture;
    using ConstantTypes.Cadastro.Arquivo;
    using Cadastro.Arquivo;

    public class ProcessoAdmDocumentoMetadado : BaseEntity
    {
        public int ProcessoAdmDocumentoMetadadoID { get; set; }
        public int ProcessoAdmDocumentoID { get; set; }
        public int MetadadoID { get; set; }
        public string Texto { get; set; }
        public DateTime? Data { get; set; }
        public bool? Logico { get; set; }
        public int? Inteiro { get; set; }
        public decimal? Decimal { get; set; }
        public virtual ProcessoAdmDocumento Documento { get; set; }
        public virtual Metadado Metadado { get; set; }

        public bool TemValorPreenchido()
        {
            return !string.IsNullOrEmpty(Texto) || Data.HasValue || Logico.HasValue || Decimal.HasValue || Inteiro.HasValue;
        }

        public ProcessoAdmDocumentoMetadado Clone()
        {
            return new ProcessoAdmDocumentoMetadado
            {
                Metadado =  Metadado,
                MetadadoID = MetadadoID,
                Texto = Texto,
                Data = Data,
                Logico =Logico,
                Inteiro = Inteiro,
                Decimal = Decimal
            };
        }
        public bool ValidarNovoMetadado(ProcessoAdmDocumento documento)
        {
            if (documento == null)
                AdicionarQuebraDeRegra("Informe o documento!");

            EstadoValido();

            if (!EhValido) return false;

            ValidarCamposPorTipoMetadado();

            if (documento.MetadadoJaCadastrado(this))
                AdicionarQuebraDeRegra($"O {Metadado.TipoMetaDadoValorID.Descricao() } já foi informado");

            return EhValido;
        }
        public override bool EstadoValido()
        {
            if (MetadadoID == 0 || Metadado == null)
                AdicionarQuebraDeRegra("Informe o metadado!");

            return EhValido;
        }

        private void ValidarCamposPorTipoMetadado()
        {
            switch (Metadado.TipoMetaDadoValorID)
            {
                case ETipoMetadado.Texto:
                    if (string.IsNullOrEmpty(Texto))
                        AdicionarQuebraDeRegra("Informe o Texto!");
                    break;
                case ETipoMetadado.Data:
                    if (Data == null)
                        AdicionarQuebraDeRegra("Informe a Data!");
                    break;
                case ETipoMetadado.Logico:
                    if (Logico == null)
                        AdicionarQuebraDeRegra("Informe o valor Lógico!");
                    break;
                case ETipoMetadado.Inteiro:
                    if (Inteiro == null)
                        AdicionarQuebraDeRegra("Informe o valor Inteiro");
                    break;
                case ETipoMetadado.Decimal:
                    if (Decimal == null)
                        AdicionarQuebraDeRegra("Informe o valor Decimal");
                    break;
                case ETipoMetadado.CPF:
                    if (string.IsNullOrEmpty(Texto))
                        AdicionarQuebraDeRegra("Informe o CPF!");
                    else if(!Texto.ValidarCPF())
                        AdicionarQuebraDeRegra("CPF inválido!");
                    break;
                case ETipoMetadado.CNPJ:
                    if (string.IsNullOrEmpty(Texto))
                        AdicionarQuebraDeRegra("Informe o CNPJ!");
                    else if (!Texto.ValidarCnpj())
                        AdicionarQuebraDeRegra("CNPJ inválido!");
                    break;
                default:
                    AdicionarQuebraDeRegra("Metadado não configurado!");
                    break;
            }
        }
    }
}
