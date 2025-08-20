namespace Wcf.Mobile
{
    using Architecture;
    using AutoMapper;
    using Business.Logic.Mobile;
    using DataContract.Mobile.Poco;
    using System.Collections.Generic;
    using DataContract.Mobile;

    public class ArtService : ServicoBase, IArtRaService
    {
        private AutenticacaoBusiness autenticacaoBusiness { get; set; }

        public ArtService()
        {
            autenticacaoBusiness = new AutenticacaoBusiness();
        }

        public List<ArtRaPoco> GetArts(ArtRa artra)
        {
            List<ArtRaPoco> lista = new List<ArtRaPoco>();
            foreach (var item in autenticacaoBusiness.ObterTodos())
            {
                lista.Add(Mapper.Map<ArtRaPoco>(item));
            }
            return lista;
        }
    }
}
