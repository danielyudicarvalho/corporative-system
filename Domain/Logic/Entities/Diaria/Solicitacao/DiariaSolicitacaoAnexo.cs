namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using Architecture;
    using Autenticacao;
    using Cadastro.Arquivo;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using ConstantTypes.Processo.Administrativo;
    using Processo.Administrativo.Documento;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class DiariaSolicitacaoAnexo : BaseEntity
    {
        public DiariaSolicitacaoAnexo() { }

        public DiariaSolicitacaoAnexo(ETipoAnexoSolicitacaoDiaria tipoAnexoValorID, ETipoAssinaturaDocumento tipoAssinaturaValorID, int usuarioDeveAssinarID)
        {
            TipoAnexoValorID = tipoAnexoValorID;
            Ordem = ObterOrdem();
            TipoAssinaturaValorID = tipoAssinaturaValorID;
            UsuarioDeveAssinarID = usuarioDeveAssinarID;
        }

        public DiariaSolicitacaoAnexo(ETipoAnexoSolicitacaoDiaria tipoAnexoValorID, SumarioAnexo sumarioAnexo, ESituacaoDiariaSolicitacaoSumarioAnexo situacao, int usuarioID)
        {
            TipoAnexoValorID = tipoAnexoValorID;
            Ordem = ObterOrdem();
            SumarioAnexo = sumarioAnexo;
            SumarioAnexoID = sumarioAnexo.SumarioAnexoID;
            SituacaoValorID = situacao;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public DiariaSolicitacaoAnexo(ETipoAnexoSolicitacaoDiaria tipoAnexoValorID, ETipoAssinaturaDocumento tipoAssinaturaValorID, int sumarioAnexoID, int usuarioDeveAssinarID, int usuarioCadastroID)
        {
            TipoAnexoValorID = tipoAnexoValorID;
            Ordem = ObterOrdem();
            TipoAssinaturaValorID = tipoAssinaturaValorID;
            UsuarioDeveAssinarID = usuarioDeveAssinarID;
            SumarioAnexoID = sumarioAnexoID;
            ConfigurarCamposInsercao(ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO, usuarioCadastroID);
        }

        public int DiariaSolicitacaoAnexoID { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public int SumarioAnexoID { get; set; }
        public int? ProcessoAdmDocumentoID { get; set; }
        public int Ordem { get; set; }
        public ETipoAnexoSolicitacaoDiaria TipoAnexoValorID { get; set; }
        public ETipoAssinaturaDocumento? TipoAssinaturaValorID { get; set; }
        public int? UsuarioDeveAssinarID { get; set; }
        public bool Cancelado { get; set; }
        public ESituacaoDiariaSolicitacaoSumarioAnexo SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual DiariaSolicitacao Solicitacao { get; set; }
        public virtual SumarioAnexo SumarioAnexo { get; set; }
        public virtual ProcessoAdmDocumento ProcessoAdmDocumento { get; set; }
        public virtual Usuario UsuarioDeveAssinar { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public Anexo Anexo { get; set; }

        public override bool EstadoValido()
        {
            if (SumarioAnexoID <= 0)
                AdicionarQuebraDeRegra("Informe o sumário anexo!");

            if (TipoAnexoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo do anexo!");

            if (Ordem <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a ordem!");

            if (TipoAssinaturaValorID.HasValue && (!UsuarioDeveAssinarID.HasValue || UsuarioDeveAssinarID <= 0))
                AdicionarQuebraDeRegra("Obrigatório informar o usuário assinador!");

            if (UsuarioDeveAssinarID.HasValue && (!TipoAssinaturaValorID.HasValue || TipoAssinaturaValorID <= 0))
                AdicionarQuebraDeRegra("Obrigatório informar o tipo da assinatura!");
            else if (UsuarioDeveAssinar != null && !UsuarioDeveAssinar.PessoaFisica.EhFuncionarioDoCrea)
                AdicionarQuebraDeRegra("O assinador deve ser funcionário do CREA!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }

        internal List<int> ObterUsuariosIDsQueDevemAssinar()
        {
            var lista = new List<int>();

            if (!UsuarioDeveAssinarID.HasValue) return lista;

            lista.Add(UsuarioDeveAssinarID.Value);

            if (TipoAnexoValorID == ETipoAnexoSolicitacaoDiaria.Disponiblidade_Orçamentária && Solicitacao?.UsuarioAutorizadorID != null && UsuarioDeveAssinarID != Solicitacao.UsuarioAutorizadorID)
                lista.Add(Solicitacao.UsuarioAutorizadorID.Value);

            return lista.ToList();
        }

        internal void ConfigurarCamposInsercao(ESituacaoDiariaSolicitacaoSumarioAnexo situacao, int usuarioID)
        {
            SituacaoValorID = situacao;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        internal void Cancelar(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeSerCancelado();
            if (!EhValido) return;

            SumarioAnexo.Cancelar(usuarioLogado);
            AtualizarSituacao(ESituacaoDiariaSolicitacaoSumarioAnexo.CANCELADO, usuarioLogado.UsuarioID);
        }

        internal void Ativar(int usuarioID)
        {
            if (SituacaoValorID != ESituacaoDiariaSolicitacaoSumarioAnexo.PENDENTE)
            {
                AdicionarQuebraDeRegra($"Não é permitido ativar anexo com a situação {SituacaoValorID.Descricao().ToLower()}!");
                return;
            }

            AtualizarSituacao(ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO, usuarioID);
        }

        internal void MarcarParaSerCancelado(int usuarioID)
        {
            VerificaSePodeSerCancelado();
            if (!EhValido) return;

            Cancelado = true;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }

        internal void VincularProcessoAdmDocumento(ProcessoAdmDocumento documento)
        {
            ValidaSePodeVincularProcessoAdmDocumento(documento);
            if (!EhValido) return;

            ProcessoAdmDocumentoID = documento.ProcessoAdmDocumentoID;
        }

        internal DiariaSolicitacaoAnexo Clonar()
        {
            return new DiariaSolicitacaoAnexo
            {
                Cancelado = false,
                Ordem = Ordem,
                SumarioAnexoID = SumarioAnexoID,
                TipoAnexoValorID = TipoAnexoValorID
            };
        }

        private int ObterOrdem()
        {
            switch (TipoAnexoValorID)
            {
                case ETipoAnexoSolicitacaoDiaria.Anexo:
                    return 1;
                case ETipoAnexoSolicitacaoDiaria.Solicitação:
                    return 2;
                case ETipoAnexoSolicitacaoDiaria.Disponiblidade_Orçamentária:
                    return 3;
                case ETipoAnexoSolicitacaoDiaria.Pagamento:
                    return 4;
                default:
                    return 0;
            }
        }
        private void AtualizarSituacao(ESituacaoDiariaSolicitacaoSumarioAnexo situacao, int usuarioID)
        {
            SituacaoValorID = situacao;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }
        private void AtribuirDataAtualizacaoUsuarioAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
        private void VerificaSePodeSerCancelado()
        {
            if (SituacaoValorID != ESituacaoDiariaSolicitacaoSumarioAnexo.CANCELADO) return;

            AdicionarQuebraDeRegra($"Não é permitido cancelar anexo com a situação {SituacaoValorID.Descricao().ToLower()}!");
        }
        private void ValidaSePodeVincularProcessoAdmDocumento(ProcessoAdmDocumento documento)
        {

            if (documento == null)
            {
                AdicionarQuebraDeRegra($"O documento {TipoAnexoValorID.Descricao()} não foi anexado no processo administrativo!");
                return;
            }

            if (SumarioAnexoID != documento.SumarioAnexoID)
                AdicionarQuebraDeRegra($"O documento {TipoAnexoValorID.Descricao()} não corresponde ao documento do processo administrativo!");

            if (UsuarioDeveAssinarID.HasValue && !documento.AssinaturasAtivas.Any(x => x.UsuarioDeveAssinarID == UsuarioDeveAssinarID))
                AdicionarQuebraDeRegra($"A solicitação de assinatura não foi cariada praO documento {TipoAnexoValorID.Descricao()}!");
        }
    }
}