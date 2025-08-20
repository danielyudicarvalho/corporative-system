namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional
{
    using Cadastro.PF.Profissional;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Art;
    using ConstantTypes.Art.RepositorioNacional;
    using ConstantTypes.Cadastro;
    using System.Collections.Generic;
    using System.Linq;

    public class ArtNacionalProfissional
    {
        public ArtNacionalProfissional(Art art)
        {
            codcrea = (int)Funcoes.InterpretarNomeEnum(typeof(EConselhoRegional), $"CREA___{art.Profissional.UFRegistroID.Descricao()}");
            rnp = art.RnpProfissional;
            registro = art.NumeroRegistroProfissional;
            nome = art.NomeProfissional;
            cpf = art.CpfProfissional;
            sexo = ObterTipoSexo(art.Profissional);
            participacao = ObterParticipacao(art);
            titulos = ObterTitulos(art.Titulos.ToList());
        }

        public int codcrea { get; set; }
        public string rnp { get; set; }
        public string registro { get; set; }
        public string nome { get; set; }
        public string cpf { get; set; }
        public string sexo { get; set; }
        public int participacao { get; set; }

        public List<ArtNacionalProfissionalTitulo> titulos { get; set; }

        private List<ArtNacionalProfissionalTitulo> ObterTitulos(List<TituloProfissionalArt> titulos)
        {
            var lista = new List<ArtNacionalProfissionalTitulo>();
            var principal = new TituloProfissionalArt().ObterTituloPrincipal(titulos);

            foreach (var titulo in titulos)
            {
                lista.Add(new ArtNacionalProfissionalTitulo(titulo.ProfissionalTitulo, principal.TituloProfissionalArtID == titulo.TituloProfissionalArtID));
            }

            return lista;
        }
        private string ObterTipoSexo(ProfissionalSistema profissional)
        {
            return profissional.TipoSexoID.HasValue ? profissional.TipoSexoID == ETipoSexo.MASCULINO ? "M" : "F" : null;
        }
        private int ObterParticipacao(Art art)
        {
            switch (art.TipoParticipacaoTecnicaValorID)
            {
                case ETipoParticipacaoTecnica.COAUTORIA_VINCULADA:
                    return (int)EParticipacaoArtNacional.Coautor;
                case ETipoParticipacaoTecnica.CORRESPONSABILIDADE_VINCULADA:
                    return (int)EParticipacaoArtNacional.Corresponsável;
                case ETipoParticipacaoTecnica.EQUIPE_VINCULADA:
                    return (int)EParticipacaoArtNacional.Equipe;
                default:
                    return (int)EParticipacaoArtNacional.Individual;
            }
        }
    }
}