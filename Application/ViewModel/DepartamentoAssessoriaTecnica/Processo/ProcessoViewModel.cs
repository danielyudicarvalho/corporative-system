namespace Application.ViewModel.DepartamentoAssessoriaTecnica.Processo
{
    using Atendimento.Solicitacao;
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Autenticacao;
    using System.Collections.Generic;
    using System.Linq;
    using Atendimento.Solicitacao.PF;
    public class ProcessoViewModel : BaseViewModel
    {
        public ProcessoViewModel()
        {
            AreasUsuario = new List<Area>();
        }

        public int ProcessoID { get; set; }
        public SolicitacaoViewModel Solicitacao { get; set; }
        public Processo Processo { get; set; }
        public ProcessoPessoaFisica ProcessoPessoaFisica { get; set; }
        public ProcessoPessoaJuridica ProcessoPessoaJuridica { get; set; }
        public DocumentosProcesso DocumentosProcesso { get; set; }
        public VisualizarCarteiraProfissionalSistemaViewModel CarteiraProfissional { get; set; }
        public bool EhFuncionarioCrea { get; set; }
        public bool PodeRelatar { get; set; }
        public UsuarioLogado Usuario { get; set; }
        public List<Area> AreasUsuario { get; set; }

        public bool ExisteRelatoAguardandoRespostaDiligencia => Processo != null && Processo.AreasResponsaveisAtivas.Any(ar => ar.Historico.Any(h => !h.HistoricoRelatoProximoID.HasValue && h.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Resposta_Diligência));
    }
}
