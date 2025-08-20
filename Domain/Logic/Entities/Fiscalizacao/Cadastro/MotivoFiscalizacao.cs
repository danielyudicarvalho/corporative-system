namespace Domain.Logic.Entities.Fiscalizacao.Cadastro
{
    using Commons.Util;
    using System;
    using Domain.Logic.Entities.Cadastro;
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Fiscalizacao;
    public class MotivoFiscalizacao : Auditor
    {
        public int MotivoFiscalizacaoID { get; set; }
        public ETipoMotivoFiscalizacao TipoMotivoFiscalizacaoValorID { get; set; }
        public string Descricao { get; set; }
        public ESituacaoMotivoFiscalizacao SituacaoValorID { get; set; }
        public bool PermiteVisualizarMapa { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? TipoLocalObraServico { get; set; }
        public int? TipoRestricaoValorID { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Valor TipoRestricao { get; set; }


        public void VerificaSeEstaComSituacao(ESituacaoMotivoFiscalizacao situacao)
        {
            if (SituacaoValorID != situacao)
                AdicionarQuebraDeRegra($"A situação não é {situacao.Descricao()}!");
        }

        public void VerificaSeNaoEstaComSituacao(ESituacaoMotivoFiscalizacao situacao)
        {
            if (SituacaoValorID == situacao)
                AdicionarQuebraDeRegra($"A situação é {situacao.Descricao()}!");
        }

        internal void VerificaSePodeCancelar()
        {
            VerificaSeNaoEstaComSituacao(ESituacaoMotivoFiscalizacao.CANCELADO);

            var tipoLocalFichaVisita = (ETipoLocalObraServico?)TipoLocalObraServico;
            if (tipoLocalFichaVisita.HasValue && tipoLocalFichaVisita != 0)
                AdicionarQuebraDeRegra($"Local {tipoLocalFichaVisita.Descricao()} não pode ser cancelado, pois impacta nas regras de negócio de Ficha de Visita!");
        }

        public void ConfigurarCamposInsersao(int usuarioID)
        {
            if (MotivoFiscalizacaoID > 0) return;

            DataCadastro = DateTime.Now;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoMotivoFiscalizacao.PENDENTE;
        }

        public void Editar(MotivoFiscalizacao motivo, int usuarioID)
        {
            TipoMotivoFiscalizacaoValorID = motivo.TipoMotivoFiscalizacaoValorID;
            Descricao = motivo.Descricao.Trim();
            PermiteVisualizarMapa = motivo.PermiteVisualizarMapa;
            TipoRestricaoValorID = motivo.TipoRestricaoValorID;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        public void Cancelar(int usuarioID)
        {
            VerificaSePodeCancelar();

            if (!EhValido) return;

            SituacaoValorID = ESituacaoMotivoFiscalizacao.CANCELADO;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        public void Ativar(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoMotivoFiscalizacao.ATIVO)
            {
                AdicionarQuebraDeRegra($"O motivo {Descricao} já está ativo!");
                return;
            }

            SituacaoValorID = ESituacaoMotivoFiscalizacao.ATIVO;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = DateTime.Now;
        }


        public override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Descricao))
                AdicionarQuebraDeRegra("Informe a Descrição!");

            if (TipoMotivoFiscalizacaoValorID == 0)
                AdicionarQuebraDeRegra("Informe o Tipo!");

            if (TipoMotivoFiscalizacaoValorID != ETipoMotivoFiscalizacao.Local_Obra_Serviço_Fiscalização)
            {
                if (PermiteVisualizarMapa)
                    AdicionarQuebraDeRegra($"A visualização no mapa só é permitida para {ETipoMotivoFiscalizacao.Local_Obra_Serviço_Fiscalização.Descricao()}");

                if (TipoRestricaoValorID.HasValue)
                    AdicionarQuebraDeRegra($" só é permitida para {ETipoMotivoFiscalizacao.Local_Obra_Serviço_Fiscalização.Descricao()}");
            }

            return EhValido;
        }
    }
}