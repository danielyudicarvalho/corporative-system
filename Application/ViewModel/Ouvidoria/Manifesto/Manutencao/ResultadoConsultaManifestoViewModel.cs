namespace Application.ViewModel.Ouvidoria.Manifesto.Manutencao
{
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class ResultadoConsultaManifestoViewModel
    {
        public int ManifestoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string Manifestante { get; set; }
        public DateTime DataCadastro { get; set; }
        public bool Anonimo { get; set; }
        public bool Sigiloso { get; set; }
        public EOrigemManifesto OrigemManifestoValorID { get; set; }
        public string ServicoAssunto { get; set; }
        public string ManifestoTipo { get; set; }
        public ESituacaoManifesto SituacaoValorID { get; set; }
        public bool PodeEditar { get; protected set; }
        public bool PodeVincularTarefa { get; protected set; }
        public bool PodeDesVincularTarefa { get; protected set; }
        public bool PodeFinalizar { get; protected set; }
        public bool TemManifestoTipoAtivoParaSetar { get; protected set; }

        public List<int> TarefasAtivas { get; set; } = new List<int>();
    }
}