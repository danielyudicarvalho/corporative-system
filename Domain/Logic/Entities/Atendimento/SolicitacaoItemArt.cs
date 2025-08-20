namespace Domain.Logic.Entities.Atendimento
{
    using Art;
    using Commons.Util;
    using Galera;
    using System.Linq;
    using Architecture;

    public class SolicitacaoItemArt : BaseEntity
    {
        public SolicitacaoItemArt() { }

        public SolicitacaoItemArt(ArtSistemaLegado art)
        {
            NumeroArt = art.NumeroArt;
            TipoArt = art.TipoArtValorID.Descricao();
            Contratante = $"{art.CpfCnpjContratante.FormatarIeCpfCnpj()} - {art.Contratante}";
            Profissional = art.ObterRegistroNomeProfissional();
        }

        public SolicitacaoItemArt(Art art)
        {
            ArtID = art.ArtID;
            NumeroArt = art.Numero;
            TipoArt = art.TipoArtValorID.Descricao();
            Contratante = art.Contratantes.Count > 1 ? string.Join(", ", art.Contratantes.AsEnumerable().Select(c => new { Contratante = $"{c.CpfCnpjContratante.FormatarIeCpfCnpj()} - {c.NomeContratante}" })) : $"{art.Contratantes.First().CpfCnpjContratante.FormatarIeCpfCnpj()} - {art.Contratantes.First().NomeContratante}";
            Profissional = $"{art.NumeroRegistroProfissional} - {art.NomeProfissional}";
        }

        public int SolicitacaoItemArtID { get; set; }
        public int SolicitacaoID { get; set; }
        public string NumeroArt { get; set; }
        public string TipoArt { get; set; }
        public string Contratante { get; set; }
        public string Profissional { get; set; }

        public int? ArtID { get; set; }

        public virtual Art Art { get; set; }
        public virtual Solicitacao Solicitacao { get; set; }
        public override bool EstadoValido()
        {
            if(string.IsNullOrEmpty(NumeroArt))
                AdicionarQuebraDeRegra("É obrigatório informar o número da ART!");

            if (string.IsNullOrEmpty(TipoArt))
                AdicionarQuebraDeRegra($"É obrigatório informar o tipo da ART {NumeroArt}!");

            if (string.IsNullOrEmpty(Contratante))
                AdicionarQuebraDeRegra($"É obrigatório informar o contratante da ART {NumeroArt}!");

            return EhValido;
        }
    }
}