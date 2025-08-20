namespace Domain.Logic.Entities.Art.SincronizacaoMobile
{
    using ConstantTypes;
    using ConstantTypes.Art;
    using Newtonsoft.Json;
    using System;
    using System.Linq;
    using static System.DateTime;

    public class ArtJsonSincronizacaoMobile
    {
        public ArtJsonSincronizacaoMobile() { }

        public ArtJsonSincronizacaoMobile(Art art)
        {
            ArtID = art.ArtID;
            Numero = art.Numero;
            TipoArtValorID = art.TipoArtValorID;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoArtJsonSincronizacaoMobile.ATIVA;
            DataAtualizacao = art.DataAtualizacao;

            switch (art.TipoArtValorID)
            {
                case ETipoArt.CARGO__FUNÇÃO:
                    MunicipioID = art.Contratantes.First().VinculoContratual.EnderecoArt.MunicipioID ?? 0;
                    break;
                case ETipoArt.OBRA_SERVIÇO:
                    MunicipioID = art.Contratantes.First().ObraServicoArt.Enderecos.First().MunicipioID ?? 0;
                    break;
            }

            Json = JsonConvert.SerializeObject(new ArtSincronizacaoMobile(art));
        }

        public int ArtJsonSincronizacaoMobileID { get; set; }
        public int ArtID { get; set; }
        public string Numero { get; set; }
        public int? MunicipioID { get; set; }
        public ETipoArt TipoArtValorID { get; set; }
        public string Json { get; set; }
        public DateTime DataCadastro { get; set; }
        public ESituacaoArtJsonSincronizacaoMobile SituacaoValorID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        internal void Cancelar()
        {
            SituacaoValorID = ESituacaoArtJsonSincronizacaoMobile.CANCELADA;
            DataAtualizacao = Now;
        }
    }
}