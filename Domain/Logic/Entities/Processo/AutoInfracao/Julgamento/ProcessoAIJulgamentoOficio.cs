namespace Domain.Logic.Entities.Processo.AutoInfracao.Julgamento
{
    using Administrativo.Documento;
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using ConstantTypes;
    using ConstantTypes.Processo.Administrativo;
    using System;
    using static System.DateTime;

    public class ProcessoAIJulgamentoOficio : BaseEntity
    {
        public int ProcessoAIJulgamentoOficioID { get; set; }
        public int ProcessoAIJulgamentoID { get; set; }
        public int ProcessoAdmDocumentoID { get; set; }
        public long? ProtocoloID { get; set; }
        public int? UsuarioDeveAssinarID { get; set; }
        public ETipoAssinaturaDocumento? TipoAssinaturaValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual ProcessoAIJulgamento ProcessoAIJulgamento { get; set; }
        public virtual ProcessoAdmDocumento ProcessoAdmDocumento { get; set; }
        public virtual Protocolo Protocolo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Usuario UsuarioDeveAssinar { get; set; }

        public bool OficioEmitido => UsuarioDeveAssinarID.HasValue && ProcessoAdmDocumento.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO;
        public string NumeroOficio => Protocolo?.ProtocoloFormatado;


        public bool FoiAssinado()
        {
            return OficioEmitido && ProcessoAdmDocumento.FoiAssinadoPorTodosUsuarios();
        }

        public override bool EstadoValido()
        {
            if (ProcessoAdmDocumento == null || string.IsNullOrWhiteSpace(ProcessoAdmDocumento.Texto))
                AdicionarQuebraDeRegra("Obrigatório informar o Oficio!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Cadastro!");

            return EhValido;
        }

        public void EstadoValidoSalvarEmitindo()
        {
            EstadoValido();
            if (!EhValido) return;

            if (!UsuarioDeveAssinarID.HasValue || UsuarioDeveAssinarID <= 0)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário Assinatura!");
                return;
            }

            if (!TipoAssinaturaValorID.HasValue || TipoAssinaturaValorID <= 0)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o Tipo da Assinatura!");
                return;
            }

            if (ProcessoAdmDocumento.Texto.Contains("(Informe o número do ofício)"))
                AdicionarQuebraDeRegra("O texto (Informe o número do ofício) deve ser substituído pelo número do ofício!");

            if (!ProcessoAdmDocumento.Texto.Contains("(NumeroOficio)"))
                AdicionarQuebraDeRegra("O texto (NumeroOficio) deve ser informado para que o texto seja substituído após a geração do número do ofício!");

            if (!ProcessoAdmDocumento.Texto.Contains("UsuarioAssinatura"))
                AdicionarQuebraDeRegra("O texto UsuarioAssinatura deve ser informado para que o texto seja substituído pelo nome do usuário assinador!");
        }

        public void Alterar(ProcessoAIJulgamentoOficio processoAIJulgamentoOficio, int usuarioID)
        {
            TipoAssinaturaValorID = processoAIJulgamentoOficio.TipoAssinaturaValorID;
            UsuarioDeveAssinarID = processoAIJulgamentoOficio.UsuarioDeveAssinarID;
            Protocolo = processoAIJulgamentoOficio.Protocolo;
            ProtocoloID = processoAIJulgamentoOficio.Protocolo?.ProtocoloID;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
    }
}