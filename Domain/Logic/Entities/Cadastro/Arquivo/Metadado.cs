namespace Domain.Logic.Entities.Cadastro.Arquivo
{
    using Architecture;
    using ConstantTypes.Cadastro.Arquivo;

    public class Metadado : BaseEntity
    {
        public int MetadadoID { get; set; }
        public int DocumentoID { get; set; }
        public string Descricao { get; set; }
        public ETipoMetadado TipoMetaDadoValorID { get; set; }
        public bool EhObrigatorio { get; set; }

        public virtual Documento Documento { get; set; }

        public bool ValidarNovoMetadado(Documento documento)
        {
            if (documento == null)
            {
                AdicionarQuebraDeRegra("Documento não informado!");
                return false;
            }

            EstadoValido();

            if (documento.MetadadoJaCadastrado(this))
                AdicionarQuebraDeRegra($"Metadados {Descricao} já foi adicionado ao documento!");

            return EhValido;
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Descricao))
                AdicionarQuebraDeRegra("Informe a descrição do metadado!");

            if (TipoMetaDadoValorID == 0)
                AdicionarQuebraDeRegra("Informe o tipo do metadado!");

            return EhValido;
        }
    }
}