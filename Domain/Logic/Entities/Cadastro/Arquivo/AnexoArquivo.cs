namespace Domain.Logic.Entities.Cadastro.Arquivo
{
    using System;
    using Architecture;
    public class AnexoArquivo : BaseEntity
    {
        public AnexoArquivo() { }

        public AnexoArquivo(Anexo anexo)
        {
            stream_id = anexo.ArquivoID;
            file_stream = anexo.Arquivo;
            name = $"{stream_id}.{anexo.Extensao}";
        }
        public Guid stream_id { get; set; }
        public string name { get; set; }
        public byte[] file_stream { get; set; }
        public SumarioAnexo SumarioAnexo { get; set; }

        public override bool EstadoValido()
        {
            if (stream_id == Guid.Empty)
                AdicionarQuebraDeRegra("Chave ArquivoID não pode estar vazia!");

            if (string.IsNullOrWhiteSpace(name))
                AdicionarQuebraDeRegra("Informe o nome do arquivo.");

            if (file_stream == null)
                AdicionarQuebraDeRegra("Informe o arquivo (anexo).");

            return EhValido;
        }
    }
}
