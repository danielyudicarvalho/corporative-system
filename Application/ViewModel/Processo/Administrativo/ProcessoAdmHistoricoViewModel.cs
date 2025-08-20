namespace Application.ViewModel.Processo.Administrativo
{
    using System;
    using System.Linq;
    using Administracao;
    using Administracao.Servico;
    using Autenticacao.Usuario;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    public class ProcessoAdmHistoricoViewModel
    {
        public int ProcessoAdmHistoricoID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public EAcaoProcessoAdministrativo AcaoValorID { get; set; }
        public string Assunto { get; set; }
        public int UsuarioAcaoID { get; set; }
        public DateTime DataAcao { get; set; }
        public string AreaInteressadaDescricao { get; set; }
        public int? AreaInteressadaID { get; set; }
        public string NumeroProtocolo { get; set; }
        public DateTime? DataGeracaoProtocolo { get; set; }
        public int? AreaAtualID { get; set; }
        public int? AreaOrigemID { get; set; }
        public ESituacaoProcessoAdministrativo? SituacaoValorID { get; set; }
        public int? ServicoID { get; set; }
        public int? UsuarioRecebimentoAtualID { get; set; }
        public int? UsuarioAtribuicaoID { get; set; }
        public ENivelAcessoProcessoAdministrativo? NivelAcessoValorID { get; set; }
        public string Descricao { get; set; }
        public int? ProcessoMotivoID { get; set; }
        public string ClassificacaoDescricao { get; set; }
        public int? ClassificacaoProcessoAdmID { get; set; }

        public int? ProcessoAdministrativoAnexadoID { get; set; }

        public UsuarioViewModel UsuarioAcao { get; set; }
        public UsuarioViewModel UsuarioRecebimentoAtual { get; set; }
        public UsuarioViewModel UsuarioAtribuicao { get; set; }
        public AreaViewModel AreaInteressada { get; set; }
        public AreaViewModel AreaAtual { get; set; }
        public AreaViewModel AreaOrigem { get; set; }
        public ServicoViewModel Servico { get; set; }
        public ProcessoMotivoViewModel ProcessoMotivo { get; set; }

        public bool AcaoPodeSerDetalhada => new[]
                                            {
                                                EAcaoProcessoAdministrativo.Novo,
                                                EAcaoProcessoAdministrativo.Alterar,
                                                EAcaoProcessoAdministrativo.Interromper,
                                                EAcaoProcessoAdministrativo.Remover_Impedimento,
                                                EAcaoProcessoAdministrativo.Arquivar,
                                                EAcaoProcessoAdministrativo.Desarquivar
                                            }.Contains(AcaoValorID)
                                            || !string.IsNullOrWhiteSpace(Descricao) && Descricao.Length > 100;

        public override string ToString()
        {
            switch (AcaoValorID)
            {
                case EAcaoProcessoAdministrativo.Novo:
                    return "Foi <b>gerado</b>!";
                case EAcaoProcessoAdministrativo.Tramitar:
                    return $"Foi <b>tramitado</b> para <b>{AreaAtual.Descricao}</b>.";
                case EAcaoProcessoAdministrativo.Atribuir:
                    return $"Foi <b>atribuído</b> para <b>{UsuarioAtribuicao.Nome}</b>.";
                case EAcaoProcessoAdministrativo.Receber:
                    return "Foi <b>recebido</b>!";
                case EAcaoProcessoAdministrativo.Alterar:
                    return "Foi <b>alterado</b>!";
                case EAcaoProcessoAdministrativo.Atualizar_o_Andamento:
                    return "O andamento do processo foi atualizado";
                default:
                    throw new ArgumentOutOfRangeException(nameof(AcaoValorID), AcaoValorID, null);
            }
        }
    }
}