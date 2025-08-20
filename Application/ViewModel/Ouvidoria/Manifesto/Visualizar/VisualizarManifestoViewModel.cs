using Application.ViewModel.Tarefa.Visualizar;

namespace Application.ViewModel.Ouvidoria.Manifesto.Visualizar
{
    using Base;
    using Cadastro.Arquivo.Anexo;
    using Cadastro.Componentes.Telefone;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class VisualizarManifestoViewModel : BaseViewModel
    {
        public string NumeroProtocoloFormatado { get; set; }
        public ESituacaoManifesto SituacaoValorID { get; set; }
        public string CpfCnpj { get; set; }
        public string NomeManifestante { get; set; }
        public string Email { get; set; }
        public bool Anonimo { get; set; }
        public bool Sigiloso { get; set; }
        public DateTime DataCadastro { get; set; }
        public EOrigemManifesto OrigemManifestoValorID { get; set; }
        public string ServicoAssunto { get; set; }
        public string ManifestoTipo { get; set; }
        public DateTime DataPrevisaoResposta { get; set; }
        public string DescricaoManifesto { get; set; }
        public bool SolicitacaoAtendida { get; set; }
        public string RespostaOuvidoria { get; set; }

        public List<TelefoneViewModel> TelefonesAtivos { get; set; } = new List<TelefoneViewModel>();
        public List<VisualizarTarefaViewModel> TarefasAtivas { get; set; } = new List<VisualizarTarefaViewModel>();

        public AnexoViewModel AnexoViewModel { get; set; }
    }
}