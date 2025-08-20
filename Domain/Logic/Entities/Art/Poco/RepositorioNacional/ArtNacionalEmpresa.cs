namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;

    public class ArtNacionalEmpresa
    {
        public ArtNacionalEmpresa(Art art)
        {
            if (art.EmpresaContratadaID.HasValue)
                codcrea = art.EmpresaContratada.EhVisto ? ObterConselhoPorUFForaDoMS(art.EmpresaContratada.UFRegistroOrigemID) : (int)EConselhoRegional.CREA___MS;
            else
                codcrea = (int)EConselhoRegional.CREA___MS;

            nome = art.RazaoSocialEmpresaContratada ?? art.NomeEmpresaContratada;
            cnpj = art.CnpjEmpresaContratada;
            registro = art.NumeroRegistroEmpresaContratada ?? art.NumeroVistoEmpresaContratada;
            codigo = art.EmpresaContratadaID.HasValue ? art.EmpresaContratadaID.ToString() : null;
        }

        public int codcrea { get; set; }
        public string nome { get; set; }
        public string cnpj { get; set; }
        public string registro { get; set; }
        public string codigo { get; set; }

        private int ObterConselhoPorUFForaDoMS(EUFForaMS? uf)
        {
            if (!uf.HasValue) return (int)EConselhoRegional.CREA___MS;

            var conselho = (int)Funcoes.InterpretarNomeEnum(typeof(EConselhoRegional), $"CREA___{uf.Descricao()}");
            return conselho;
        }
    }
}