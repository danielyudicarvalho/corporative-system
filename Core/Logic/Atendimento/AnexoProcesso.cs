namespace Core.Logic.Atendimento
{
    using Cadastro;

    public class AnexoProcesso
    {
        public int AnexoProcessoID { get; set; }
        public int ProcessoID { get; set; }
        public string Descricao { get; set; }

        public virtual Processo Processo { get; set; }

        // não mapeado
        public Anexo Anexo { get; set; }
    }
}
