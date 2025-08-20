namespace Domain.Logic.Entities.DividaAtiva
{
    using System;
    using System.Collections.Generic;
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using ConstantTypes;
    using Processo.Administrativo.Documento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using static System.DateTime;
    public class DividaAtivaTermoInscricao : BaseEntity
    {
        public DividaAtivaTermoInscricao() { }
        public DividaAtivaTermoInscricao(DividaAtivaLivro livro,ProcessoAdmDocumento documento, int enderecoID, int usuarioAssinadorID)
        {
            DividaAtivaLivroID = livro.DividaAtivaLivroID;
            Livro = livro;
            ProcessoAdmDocumentoID = documento.ProcessoAdmDocumentoID;
            ProcessoAdmDocumento = documento;
            UsuarioAssinadorID = usuarioAssinadorID;
            EnderecoCorrespondenciaID = enderecoID;
            DataEmissao = Now;
            GeraProtocolo();
        }

        public DividaAtivaTermoInscricao(DividaAtivaLivro livro,ProcessoAdmDocumento documento, Endereco endereco, int usuarioAssinadorID, int usuarioID)
        {
            DividaAtivaLivroID = livro.DividaAtivaLivroID;
            Livro = livro;
            ProcessoAdmDocumentoID = documento.ProcessoAdmDocumentoID;
            ProcessoAdmDocumento = documento;
            UsuarioAssinadorID = usuarioAssinadorID;
            DataEmissao = Now;
            AtribuirEndereco(endereco, usuarioID);
            GeraProtocolo();
        }

        public int DividaAtivaTermoInscricaoID { get; set; }
        public int DividaAtivaLivroID { get; set; }
        public int UsuarioAssinadorID { get; set; }
        public long ProtocoloID { get; set; }
        public DateTime DataEmissao { get; set; }
        public int ProcessoAdmDocumentoID { get; set; }
        public int EnderecoCorrespondenciaID { get; set; }

        public virtual Protocolo Protocolo { get; set; }
        public virtual DividaAtivaCobranca Cobranca { get; set; }
        public virtual ProcessoAdmDocumento ProcessoAdmDocumento { get; set; }
        public virtual DividaAtivaLivro Livro { get; set; }
        public virtual Endereco EnderecoCorrespondencia { get; set; }
        public virtual Usuario UsuarioAssinador { get; set; }
        public virtual ICollection<DividaAtivaCertidao> CDAs { get; set; } = new List<DividaAtivaCertidao>();

        public string ObterNumero()
        {
            return Protocolo?.ProtocoloFormatado;
        }

        internal void InformarProcessoAdmDocumentoID(int processoAdmDocumentoID)
        {
            VerificaSePodeInformarProcessoAdmDocumento();

            if (!EhValido) return;

            ProcessoAdmDocumentoID = processoAdmDocumentoID;
        }

        internal void VerificaSePodeInformarProcessoAdmDocumento()
        {
            ProcessoAdmDocumento.VerificaSeEstaComSituacao(ESituacaoProcessoAdmDocumento.PENDENTE);
            if(ProcessoAdmDocumento.EhValido) return;
            
            AdicionarQuebrasDeRegra(ProcessoAdmDocumento.ObterMensagens());
        }

        public override bool EstadoValido()
        {
            if (DividaAtivaLivroID <= 0)
                AdicionarQuebraDeRegra("Informe o Livro!");

            if(ProcessoAdmDocumentoID <= 0)
                AdicionarQuebraDeRegra("O documento do termo não foi criado no processo administrativo!");

            if (UsuarioAssinadorID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário Assinador!");

            if (DataEmissao == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Emissão!");

            if (EnderecoCorrespondenciaID <= 0 && EnderecoCorrespondencia == null)
                AdicionarQuebraDeRegra("Informe um endereço para notificação!");

            if (EnderecoCorrespondencia != null && !EnderecoCorrespondencia.EstadoValido())
                AdicionarQuebrasDeRegra(EnderecoCorrespondencia.ObterMensagens());

            if (Protocolo == null)
                AdicionarQuebraDeRegra("O número da notificação não foi gerada!");

            return EhValido;
        }

        private void GeraProtocolo()
        {
            if (Protocolo != null) return;

            Protocolo = new Protocolo(ETipoProtocolo.Genérico);
        }

        private void AtribuirEndereco(Endereco endereco, int usuarioID)
        {
            if (EnderecoCorrespondencia != null || endereco == null) return;

            EnderecoCorrespondencia = endereco;
            EnderecoCorrespondencia.TipoEnderecoValorID = ETipoEndereco.CORRESPONDÊNCIA;
            EnderecoCorrespondencia.AtribuirSituacaoUsuarioDataCadastro(usuarioID);
        }
    }
}
