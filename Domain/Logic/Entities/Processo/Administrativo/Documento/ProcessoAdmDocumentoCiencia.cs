namespace Domain.Logic.Entities.Processo.Administrativo.Documento
{
    using Architecture;
    using System;
    using ConstantTypes;
    using Autenticacao;
    using Administracao;
    using static System.DateTime;
    using System.Linq;
    using ConstantTypes.Processo.Administrativo;
    using Commons.Util;

    public class ProcessoAdmDocumentoCiencia : BaseEntity
    {
        public ProcessoAdmDocumentoCiencia()
        {
        }

        public ProcessoAdmDocumentoCiencia(int usuarioCadastroID, int areaCadastroID, Area area)
        {
            AreaNotificada = area;
            AreaNotificadaID = area?.AreaID;
            AreaCadastroID = areaCadastroID;
            UsuarioCadastroID = usuarioCadastroID;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoProcessoAdmDocumentoCiencia.ATIVO;
            EnviarEmail = true;
        }

        public ProcessoAdmDocumentoCiencia(int usuarioCadastroID, int areaCadastroID, Usuario usuario)
        {
            UsuarioNotificado = usuario;
            UsuarioNotificadoID = usuario?.UsuarioID;
            AreaCadastroID = areaCadastroID;
            UsuarioCadastroID = usuarioCadastroID;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoProcessoAdmDocumentoCiencia.ATIVO;
            EnviarEmail = true;
        }

        public int ProcessoAdmDocumentoCienciaID { get; set; }
        public int ProcessoAdmDocumentoID { get; set; }
        public int? AreaNotificadaID { get; set; }
        public int? UsuarioVistoID { get; set; }
        public DateTime? DataVisto { get; set; }
        public int? UsuarioNotificadoID { get; set; }
        public int AreaCadastroID { get; set; }
        public ESituacaoProcessoAdmDocumentoCiencia SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ProcessoAdmDocumento ProcessoAdmDocumento { get; set; }
        public virtual Area AreaCadastro { get; set; }
        public virtual Area AreaNotificada { get; set; }
        public virtual Usuario UsuarioVisto { get; set; }
        public virtual Usuario UsuarioNotificado { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public bool EnviarEmail { get; set; }

        public ProcessoAdmDocumentoCiencia Clone()
        {
            return new ProcessoAdmDocumentoCiencia
            {
                AreaNotificadaID = AreaNotificadaID,
                AreaNotificada = AreaNotificada,
                UsuarioVistoID = UsuarioVistoID,
                UsuarioVisto = UsuarioVisto,
                DataVisto = DataVisto,
                UsuarioNotificadoID = UsuarioNotificadoID,
                UsuarioNotificado = UsuarioNotificado,
                AreaCadastroID = AreaCadastroID,
                SituacaoValorID = SituacaoValorID,
                UsuarioCadastroID = UsuarioCadastroID,
                UsuarioCadastro = UsuarioCadastro,
                DataCadastro = DataCadastro,
                UsuarioAtualizacaoID = UsuarioAtualizacaoID,
                DataAtualizacao = DataAtualizacao
            };
        }

        public override bool EstadoValido()
        {
            if (SituacaoValorID == 0)
                AdicionarQuebraDeRegra("Informe a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe a área de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            if (UsuarioCadastroID == 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            if (!AreaNotificadaID.HasValue && !UsuarioNotificadoID.HasValue)
                AdicionarQuebraDeRegra("Informe um usuário ou área!");

            return EhValido;
        }

        public void VerificaSeEstaComSituacao(ESituacaoProcessoAdmDocumentoCiencia situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"O solicitação de ciência não está com a situação {situacaoValorID.Descricao()}!");
        }

        public void ValidarSolicitacaoCiencia(ProcessoAdmDocumento processoAdmDocumento)
        {
            if (processoAdmDocumento == null)
            {
                AdicionarQuebraDeRegra("Informe o documento!");
                return;
            }

            EstadoValido();
            if (!EhValido) return;

            if (AreaNotificada != null)
            {
                AreaNotificada.VerificaSePodeSolicitarCiencia();
                if (!AreaNotificada.EhValido)
                {
                    EhValido = false;
                    AdicionarMensagens(AreaNotificada.ObterMensagens());
                    return;
                }

                if (processoAdmDocumento.Ciencias.Any(c => c.AreaNotificadaID == AreaNotificadaID && c.SituacaoValorID == ESituacaoProcessoAdmDocumentoCiencia.ATIVO))
                    AdicionarQuebraDeRegra($"A área {AreaNotificada.Descricao} já foi adicionada!");
            }
            else if (UsuarioNotificado != null)
            {
                UsuarioNotificado.VerificaSePodeSolicitarCiencia();
                if (!UsuarioNotificado.EhValido)
                {
                    EhValido = false;
                    AdicionarMensagens(UsuarioNotificado.ObterMensagens());
                    return;
                }

                if (processoAdmDocumento.Processo.NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Restrito)
                {
                    processoAdmDocumento.Processo.VerificaSeUsuarioEstaNoNivelDeAcesso(new UsuarioLogado
                    {
                        UsuarioID = UsuarioNotificado.UsuarioID,
                        Nome = UsuarioNotificado.Nome
                    });
                    if (!processoAdmDocumento.Processo.EhValido)
                    {
                        EhValido = false;
                        AdicionarMensagens(processoAdmDocumento.Processo.ObterMensagens());
                    }
                }

                if (processoAdmDocumento.Ciencias.Any(c => c.UsuarioNotificadoID == UsuarioNotificadoID && c.SituacaoValorID == ESituacaoProcessoAdmDocumentoCiencia.ATIVO))
                    AdicionarQuebraDeRegra($"O usuário {UsuarioNotificado.Nome} já foi adicionado!");
            }
        }

        public void VerificaSePodeDarCiencia(Usuario usuario, string senha)
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO);
            if (!EhValido) return;

            if (usuario == null)
            {
                AdicionarQuebraDeRegra("Informe o usuário!");
                return;
            }

            usuario.ValidarSenha(senha);
            if (!usuario.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(usuario.ObterMensagens());
                return;
            }

            ProcessoAdmDocumento.VerificaSeEstaComSituacao(ESituacaoProcessoAdmDocumento.ATIVO);
            if (!ProcessoAdmDocumento.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(ProcessoAdmDocumento.ObterMensagens());
                return;
            }

            ProcessoAdmDocumento.VerificaSeEstaComSituacao(ESituacaoProcessoAdmDocumento.ATIVO);
            if (!ProcessoAdmDocumento.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(ProcessoAdmDocumento.ObterMensagens());
                return;
            }

            ProcessoAdmDocumento.Processo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (!ProcessoAdmDocumento.Processo.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(ProcessoAdmDocumento.Processo.ObterMensagens());
                return;
            }

            if (ProcessoAdmDocumento.Processo.EhRestrito)
            {
                ProcessoAdmDocumento.Processo.VerificaSeUsuarioEstaNoNivelDeAcesso(new UsuarioLogado { Nome = usuario.Nome, UsuarioID = usuario.UsuarioID });
                if (!ProcessoAdmDocumento.Processo.EhValido)
                {
                    EhValido = false;
                    AdicionarMensagens(ProcessoAdmDocumento.Processo.ObterMensagens());
                    return;
                }
            }

            if (DataVisto.HasValue)
                AdicionarQuebraDeRegra($"A ciência para o documento {ProcessoAdmDocumento.Titulo} já foi realizada!");
        }

        public void DarCiencia(Usuario usuario)
        {
            if (DataVisto.HasValue) return;

            DataVisto = Now;
            UsuarioVisto = usuario;
            UsuarioVistoID = usuario.UsuarioID;
            ProcessoAdmDocumento.AtribuirDataVistoCiencia();
        }

        private void VerificaSePodeExcluir(UsuarioLogado usuarioLogado)
        {
            ProcessoAdmDocumento.VerificaSeEstaComSituacao(ESituacaoProcessoAdmDocumento.ATIVO);
            if (!ProcessoAdmDocumento.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(ProcessoAdmDocumento.ObterMensagens());
                return;
            }

            ProcessoAdmDocumento.Processo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (!ProcessoAdmDocumento.Processo.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(ProcessoAdmDocumento.Processo.ObterMensagens());
                return;
            }

            ProcessoAdmDocumento.Processo.VerificaSePodeInteragirNoProcesso(usuarioLogado);
            if (!ProcessoAdmDocumento.Processo.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(ProcessoAdmDocumento.Processo.ObterMensagens());
                return;
            }

            VerificaSeEstaComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO);
            if (!EhValido) return;

            if (DataVisto.HasValue)
            {
                AdicionarQuebraDeRegra("Não é possível excluir uma solicitação de ciência em que o usuário já tenho dado ciência!");
                return;
            }

            if (!ProcessoAdmDocumento.Processo.EhRestrito && usuarioLogado.PessoaAreas.All(pa => pa.AreaID != AreaCadastroID))
                AdicionarQuebraDeRegra("Não é possível excluir uma solicitação de ciência de outra área!");
        }

        public void Excluir(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeExcluir(usuarioLogado);
            if (!EhValido) return;

            SituacaoValorID = ESituacaoProcessoAdmDocumentoCiencia.EXCLUÍDO;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioLogado.UsuarioID;
            ProcessoAdmDocumento.AtribuirDataVistoCiencia();
        }
    }
}