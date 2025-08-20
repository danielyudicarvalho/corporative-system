namespace Test.Logic.Builders.Legado.Art
{
    using Domain.Logic.ConstantTypes.Galera;
    using Domain.Logic.Entities.Galera;
    public class ArtLegadoBuilder
    {
        private string numeroArt;
        private byte situacaoAtual;
        private string contratante;
        private string cpfCnpjContratante;
        private string nomeProprietario;
        private string cpfCnpjProprietario;
        private ETipoArtGalera tipoArt;
        private ProfissionalSistemaLegado profissional = new ProfissionalSistemaLegado();

        public static ArtLegadoBuilder CriarUmaNovaArtLegadoBuilder()
        {
            return new ArtLegadoBuilder();
        }

        public ArtLegadoBuilder ComNumeroArt(string numeroArt)
        {
            this.numeroArt = numeroArt;
            return this;
        }

        public ArtLegadoBuilder ComSituacaoAtual(ESituacaoArtGalera situacao)
        {
            situacaoAtual = (byte)situacao;
            return this;
        }

        public ArtLegadoBuilder ComContratante(string contratante)
        {
            this.contratante = contratante;
            return this;
        }

        public ArtLegadoBuilder ComCpfCnpjContratante(string cpfCnpjContratante)
        {
            this.cpfCnpjContratante = cpfCnpjContratante;
            return this;
        }

        public ArtLegadoBuilder ComNomeProprietario(string nomeProprietario)
        {
            this.nomeProprietario = nomeProprietario;
            return this;
        }

        public ArtLegadoBuilder ComCpfCnpjProprietario(string cpfCnpjProprietario)
        {
            this.cpfCnpjProprietario = cpfCnpjProprietario;
            return this;
        }

        public ArtLegadoBuilder ComTipoArt(ETipoArtGalera tipoArt)
        {
            this.tipoArt = tipoArt;
            return this;
        }

        public ArtLegadoBuilder ComCpfProfissional(string cpf)
        {
            profissional = new ProfissionalSistemaLegado {CPF = cpf};
            return this;
        }

        public ArtSistemaLegado Criar()
        {
            return new ArtSistemaLegado
            {
                NumeroArt =  numeroArt,
                SituacaoAtual = situacaoAtual,
                Contratante = contratante,
                CpfCnpjContratante = cpfCnpjContratante,
                NomeProprietario = nomeProprietario,
                CpfCnpjProprietario = cpfCnpjProprietario,
                TipoArt = tipoArt,
                Profissional = profissional
            };
        }
    }
}
