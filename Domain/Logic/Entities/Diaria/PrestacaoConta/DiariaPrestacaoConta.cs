namespace Domain.Logic.Entities.Diaria.PrestacaoConta
{
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using Cadastro.Arquivo;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using Solicitacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class DiariaPrestacaoConta : BaseEntity
    {
        public DiariaPrestacaoConta() { }

        public DiariaPrestacaoConta(string relatorioPrestacao,  DiariaSolicitacao solicitacao, int usuarioID)
        {
            RelatorioPrestacao = relatorioPrestacao;
            Solicitacao = solicitacao;
            SituacaoValorID = ESituacaoDiariaPrestacaoConta.ATIVA;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int DiariaPrestacaoContaID { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public long ProtocoloID { get; set; }
        public string RelatorioPrestacao { get; set; }
        public int? DiariaPrestacaoContaAnaliseValidaID { get; set; }
        public ESituacaoDiariaPrestacaoConta SituacaoValorID { get; set; }
        public string ObservacaoConferencia { get; set; }
        public int? UsuarioConferenciaID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public DateTime? DataConferencia { get; set; }

        public virtual DiariaSolicitacao Solicitacao { get; set; }
        public virtual Protocolo Protocolo { get; set; }
        public virtual DiariaPrestacaoContaAnalise AnaliseValida { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Usuario UsuarioConferencia { get; set; }

        public virtual ICollection<DiariaPrestacaoContaItem> Itens { get; set; } = new List<DiariaPrestacaoContaItem>();
        public virtual ICollection<SumarioAnexo> AnexosRelatorioPrestacao { get; set; } = new List<SumarioAnexo>();
        public virtual ICollection<DiariaPrestacaoContaAnalise> Analises { get; set; } = new List<DiariaPrestacaoContaAnalise>();

        public List<Anexo> Anexos { get; set; } = new List<Anexo>();

        internal void AdicionarItem(DiariaPrestacaoContaItem item, int usuarioID)
        {
            var roteiro = Solicitacao?.RoteirosAtivos.LastOrDefault(x => x.DiariaSolicitacaoRoteiroID == item.DiariaSolicitacaoRoteiroID);

            item = new DiariaPrestacaoContaItem(item, roteiro, usuarioID);

            if (item.EstadoValido())
                Itens.Add(item);
            else
                AdicionarQuebrasDeRegra(item.ObterMensagens());
        }

        internal void InformarUsuarioEObservacaoConferencia(int usuarioID, string observacao)
        {
            if(UsuarioConferenciaID.HasValue) return;

            UsuarioConferenciaID = usuarioID;
            ObservacaoConferencia = observacao;
            DataConferencia = Now;
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(RelatorioPrestacao))
                AdicionarQuebraDeRegra("Informe o texto da prestação de contas!");

            if (Solicitacao.RoteirosAtivos.Any(x => x.EhMeioDeTransporte(new[] { EMeioTransporte.Aéreo, EMeioTransporte.Ônibus }) && Itens.All(i => i.DiariaSolicitacaoRoteiroID != x.DiariaSolicitacaoRoteiroID)))
                AdicionarQuebraDeRegra("Informe o(s) cartões de embarque ou declaração de embarque!");

            if (Solicitacao.RoteirosAtivos.Any(x => x.MeioTransporteValorID == EMeioTransporte.Veículo_Próprio && Itens.All(i => i.DiariaSolicitacaoRoteiroID != x.DiariaSolicitacaoRoteiroID)))
                AdicionarQuebraDeRegra("Informe a os dados do veículo utilizado para o deslocamento!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de cadastro");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de cadastro!");

            return EhValido;
        }

        public void Analisar(DiariaPrestacaoContaAnalise analise, int usuarioID)
        {
            analise.PrestacaoConta = this;
            AdicionarAnalise(analise, usuarioID);
            if (!EhValido) return;

            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        private void AdicionarAnalise(DiariaPrestacaoContaAnalise analise, int usuarioID)
        {
            analise.ConfigurarCamposInsercao(usuarioID);
            analise.ConfigurarSituacaoCasoSejaDevolucaoDeValores();
            analise.EstadoValido();
            if (analise.EhValido)
            {
                Analises.Add(analise);
                AnaliseValida = analise;
                return;
            }

            EhValido = false;
            AdicionarMensagens(analise.ObterMensagens());
        }
    }
}