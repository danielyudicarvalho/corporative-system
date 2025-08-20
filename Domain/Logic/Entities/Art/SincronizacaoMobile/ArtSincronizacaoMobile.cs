namespace Domain.Logic.Entities.Art.SincronizacaoMobile
{
    using Commons.Util;
    using ConstantTypes.Art;
    using System.Collections.Generic;
    using System.Linq;

    public class ArtSincronizacaoMobile
    {
        public ArtSincronizacaoMobile() { }

        public ArtSincronizacaoMobile(Art art)
        {
            ArtID = art.ArtID;
            ProfissionalID = art.ProfissionalID;
            CpfProfissional = art.CpfProfissional;
            NomeProfissional = art.NomeProfissional;
            NumeroRegistroProfissional = art.NumeroRegistroProfissional;
            NumeroVistoProfissional = art.NumeroVistoProfissional;
            UfRegistroID = (int)(art.Profissional?.UFRegistroID ?? 0);
            TipoArtValorID = (int)art.TipoArtValorID;
            Numero = art.Numero;
            EmpresaContratadaID = art.EmpresaContratadaID;
            NomeContratada = art.NomeEmpresaContratada;
            CnpjContratada = art.CnpjEmpresaContratada;
            DataConclusao = art.DataConclusao.DateToStr();
            CpfCnpjProprietario = art.Contratantes.First().ObraServicoArt?.CpfCnpjProprietario;
            NomeProprietario = art.Contratantes.First().ObraServicoArt?.NomeProprietario;

            Contratantes = art.Contratantes.Select(c => new ArtContratanteSincronizacaoMobile(c)).ToList();

            switch (art.TipoArtValorID)
            {
                case ETipoArt.CARGO__FUNÇÃO:
                    Enderecos.Add(new ArtEnderecoSincronizacaoMobile(art.Contratantes.First().VinculoContratual.EnderecoArt));
                    break;
                case ETipoArt.MULTIPLA_MENSAL:
                    Enderecos = art.Contratantes.Select(c => new ArtEnderecoSincronizacaoMobile(c.EnderecoArt)).ToList();
                    break;
                case ETipoArt.OBRA_SERVIÇO:
                    Enderecos = art.Contratantes.First().ObraServicoArt.Enderecos.Select(e => new ArtEnderecoSincronizacaoMobile(e)).ToList();
                    break;
            }
        }

        public int ArtID { get; set; }
        public int ProfissionalID { get; set; }
        public string CpfProfissional { get; set; }
        public string NomeProfissional { get; set; }
        public string NumeroRegistroProfissional { get; set; }
        public string NumeroVistoProfissional { get; set; }
        public int UfRegistroID { get; set; }
        public int TipoArtValorID { get; set; }
        public string Numero { get; set; }
        public int? EmpresaContratadaID { get; set; }
        public string NomeContratada { get; set; }
        public string CnpjContratada { get; set; }
        public string DataConclusao { get; set; }
        public string CpfCnpjProprietario { get; set; }
        public string NomeProprietario { get; set; }

        public List<ArtContratanteSincronizacaoMobile> Contratantes { get; set; } = new List<ArtContratanteSincronizacaoMobile>();
        public List<ArtEnderecoSincronizacaoMobile> Enderecos { get; set; } = new List<ArtEnderecoSincronizacaoMobile>();
    }
}