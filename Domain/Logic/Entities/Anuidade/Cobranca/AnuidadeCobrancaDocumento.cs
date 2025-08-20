namespace Domain.Logic.Entities.Anuidade.Cobranca
{
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using ConstantTypes.Anuidade.Cobranca;
    using ConstantTypes.Processo.Administrativo;
    using Processo.Administrativo.Documento;
    using Processo.Administrativo.Postagem;
    using System;
    using System.Linq;
    using static System.DateTime;

    public class AnuidadeCobrancaDocumento : BaseEntity
    {
        public int AnuidadeCobrancaDocumentoID { get; set; }
        public int AnuidadeCobrancaID { get; set; }
        public long? ProtocoloID { get; set; }
        public ETipoDocumentoAnuidadeCobranca TipoDocumentoValorID { get; set; }
        public ETipoAssinaturaDocumento TipoAssinaturaDocumentoValorID { get; set; }
        public int UsuarioAssinaturaID { get; set; }
        public int ProcessoAdmDocumentoID { get; set; }
        public int? ProcessoAdmPostagemID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual AnuidadeCobranca AnuidadeCobranca { get; set; }
        public virtual Protocolo Protocolo { get; set; }
        public virtual ProcessoAdmDocumento ProcessoAdmDocumento { get; set; }
        public virtual ProcessoAdmPostagem Postagem { get; set; }

        public virtual Usuario UsuarioAssinatura { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        internal void EstadoValido(Usuario usuarioAssinatura, int areaCadastroID, UsuarioLogado usuarioLogado)
        {
            if (areaCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Área!");
            else if (usuarioLogado.PessoaAreas.All(pa => pa.AreaID != areaCadastroID))
                AdicionarQuebraDeRegra("Obrigatório informar uma Área vinculada ao usuário logado!");

            if (usuarioAssinatura == null)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário Assinatura!");
            else
            {
                usuarioAssinatura.VerificaSeEstaVinculadoEmAlgumaAreaDoCREA();
                if (!usuarioAssinatura.EhValido)
                {
                    EhValido = false;
                    AdicionarMensagens(usuarioAssinatura.ObterMensagens());
                }
            }

            if (AnuidadeCobranca == null)
                AdicionarQuebraDeRegra("Obrigatório informar a Cobrança!");

            if (Protocolo == null && TipoDocumentoValorID == ETipoDocumentoAnuidadeCobranca.Notificação_de_Lançamento_de_Cobrança_de_Anuidade)
                AdicionarQuebraDeRegra("Obrigatório informar o Protocolo!");

            if (TipoAssinaturaDocumentoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Tipo Assinatura!");

            if (UsuarioAssinaturaID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário Assinatura!");

            if (ProcessoAdmDocumento == null)
                AdicionarQuebraDeRegra("Obrigatório informar o Documento da Notificação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");
        }

        internal void CriarVinculoDePostagem(int usuarioID)
        {
            VerificaSePodeCriarVinculoDePostagem();
            if (!EhValido) return;

            var postagem = new ProcessoAdmPostagem(AnuidadeCobranca.ProcessoAdministrativo, AnuidadeCobranca.ObterInteressado(), ProcessoAdmDocumento.DataAssinatura ?? MinValue, ProcessoAdmDocumentoID, usuarioID);
            if (postagem.EstadoValido())
                Postagem = postagem;
            else
            {
                AdicionarMensagens(postagem.ObterMensagens());
                EhValido = false;
            }
        }

        private void VerificaSePodeCriarVinculoDePostagem()
        {
            if (ProcessoAdmPostagemID.HasValue)
                AdicionarQuebraDeRegra("A notificação de cobrança já possui vinculo de postagem!");

            if (ProcessoAdmDocumento?.DataAssinatura == null || !ProcessoAdmDocumento.FoiAssinadoPorTodosUsuarios())
                AdicionarQuebraDeRegra("A notificação de cobrança não foi assinada!");
        }
    }
}