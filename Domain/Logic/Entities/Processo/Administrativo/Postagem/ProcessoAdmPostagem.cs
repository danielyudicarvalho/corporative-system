namespace Domain.Logic.Entities.Processo.Administrativo.Postagem
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using AutoInfracao.Julgamento;
    using Cadastro;
    using Cadastro.Correios;
    using Cadastro.Postagem;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Processo.Administrativo;
    using DividaAtiva;
    using Documento;
    using Entities.Postagem;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class ProcessoAdmPostagem : BaseEntity
    {
        public ProcessoAdmPostagem() { }

        public ProcessoAdmPostagem(ProcessoAdministrativo processoAdministrativo, Pessoa pessoa, DateTime dataLimite, int usuarioID)
        {
            AtribuirDataLimite(dataLimite);
            ConfigurarCamposParaInsercao(processoAdministrativo, pessoa, usuarioID);
        }

        public ProcessoAdmPostagem(ProcessoAdministrativo processoAdministrativo, Pessoa pessoa, DateTime dataLimite, int processoAdmDocumentoID, int usuarioID)
        {
            AtribuirDataLimite(dataLimite);
            AtribuirProcessoAdmDocumentoID(processoAdmDocumentoID);
            ConfigurarCamposParaInsercao(processoAdministrativo, pessoa, usuarioID);
        }

        public ProcessoAdmPostagem(ProcessoAdministrativo processoAdministrativo, Pessoa pessoa, DateTime dataLimite, DateTime dataPublicacao, ETipoPublicacaoDiarioOficial tipoPublicacaoDiarioOficialValorID, int usuarioID)
        {
            DataPublicacao = dataPublicacao;
            TipoPublicacaoDiarioOficialValorID = tipoPublicacaoDiarioOficialValorID;
            AtribuirDataLimite(dataLimite);
            ConfigurarCamposParaInsercao(processoAdministrativo, pessoa, usuarioID);
        }

        public int ProcessoAdmPostagemID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public int AreaCadastroID { get; set; }
        public int? UltimoControlePostagemID { get; set; }
        public int PessoaID { get; set; }
        public DateTime DataLimite { get; set; }
        public ETipoPublicacaoDiarioOficial? TipoPublicacaoDiarioOficialValorID { get; set; }
        public int? ProcessoAdmDocumentoDiarioOficialID { get; set; }
        public DateTime? DataPublicacao { get; set; }
        public int? Edicao { get; set; }
        public int? Secao { get; set; }
        public int? Pagina { get; set; }
        public string Link { get; set; }
        public int? ProcessoAdmDocumentoID { get; set; }
        public ESituacaoProcessoAdmPostagem SituacaoValorID { get; set; }
        public ESituacaoPostagem SituacaoPostagemValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual ProcessoAdministrativo ProcessoAdministrativo { get; set; }
        public virtual ControlePostagem UltimoControlePostagem { get; set; }
        public virtual Area AreaCadastro { get; set; }
        public virtual Pessoa Pessoa { get; set; }

        public virtual ProcessoAdmDocumento ProcessoAdmDocumento { get; set; }
        public virtual ProcessoAdmDocumento ProcessoAdmDocumentoDiarioOficial { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<ControlePostagem> ControleDePostagens { get; set; } = new List<ControlePostagem>();
        public virtual ICollection<ProcessoAIJulgamento> ProcessoAIJulgamentos { get; set; } = new List<ProcessoAIJulgamento>();
        public virtual ICollection<DividaAtivaCartaCobranca> CartasCobrancaDividaAtiva { get; set; } = new List<DividaAtivaCartaCobranca>();
        public virtual ICollection<DividaAtivaNotificacaoInscricao> NotificacoesInscricaoDividaAtiva { get; set; } = new List<DividaAtivaNotificacaoInscricao>();
        public virtual ICollection<DividaAtivaCADIN> CADINsDividaAtiva { get; set; } = new List<DividaAtivaCADIN>();


        internal DateTime? ObterDataDeRecebimentoDoArOuPublicacaoEmDiarioOficial()
        {
            switch (SituacaoPostagemValorID)
            {
                case ESituacaoPostagem.RECEBIDO_AR:
                    return UltimoControlePostagem.DataRecebimento;
                case ESituacaoPostagem.PUBLICADO_EM_DIÁRIO_OFICIAL:
                    return DataPublicacao;
                default:
                    return null;
            }
        }


        public override bool EstadoValido()
        {
            if (ProcessoAdministrativoID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Processo Administrativo!");

            if (AreaCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Área de Cadastro!");

            if (PessoaID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Pessoa!");

            VerificaSeDataLimiteEstaPreenchida();

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (SituacaoPostagemValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação da Postagem!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            return EhValido;
        }

        private void VerificaSeDataLimiteEstaPreenchida()
        {
            if (DataLimite == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data Limite!");
        }

        public bool SituacaoAtualPermiteInformarNumeroAR()
        {
            return SituacaoPostagemValorID != ESituacaoPostagem.ENVIADO_AOS_CORREIOS;
        }

        public bool SituacaoAtualPermiteCancelarNumeroAR()
        {
            return SituacaoPostagemValorID == ESituacaoPostagem.INFORMADO_IDENTIFICAÇÃO_AR;
        }

        public void VerificaSeAreaDeCadastroDoVinculoDePostagemEhAreaAtualDoProcessoAdm()
        {
            if (ProcessoAdministrativo.AreaAtualID == AreaCadastroID) return;

            AdicionarQuebraDeRegra($"A Área que cadastrou a postagem {AreaCadastro?.Descricao} não é a área atual do processo {ProcessoAdministrativo?.AreaAtual.Descricao}!");
        }

        public void VerificaSeEstaComSituacao(ESituacaoProcessoAdmPostagem situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"O controle de postagem não está {situacaoValorID.Descricao()}!");
        }

        public void VerificaSeEstaComSituacaoDePostagem(ESituacaoPostagem situacaoPostagemValorID)
        {
            if (SituacaoPostagemValorID == situacaoPostagemValorID) return;

            AdicionarQuebraDeRegra($"A situação da postagem não é {situacaoPostagemValorID.Descricao()}!");
        }

        public void VerificaSeEstaComSituacaoDePostagem(ESituacaoPostagem[] situacoesPostagem)
        {
            if (situacoesPostagem.Contains(SituacaoPostagemValorID)) return;

            AdicionarQuebraDeRegra($"A situação da postagem não é {string.Join(" ou ", situacoesPostagem.Select(s => s.Descricao()))}!");
        }
        private void VerificaSeUsuarioPodeInteragirNoProcessoAdmESeOMesmoEstaAtivoEoSeuInteressado(UsuarioLogado usuarioLogado)
        {
            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            ProcessoAdministrativo.VerificaSePodeInteragirNoProcesso(usuarioLogado);
            ProcessoAdministrativo.VerificaSePossuiInteressadoAtivoPorCpfCnpj(Pessoa.CpfCnpj);

            if (ProcessoAdministrativo.EhValido) return;
            EhValido = false;
            AdicionarMensagens(ProcessoAdministrativo.ObterMensagens());
        }

        private void VerificaSeASituacaoEstaAtivaESeAreaDeCadastroDoVinculoDePostagemEhAreaAtualDoProcessoAdm()
        {
            VerificaSeAreaDeCadastroDoVinculoDePostagemEhAreaAtualDoProcessoAdm();
            VerificaSeEstaComSituacao(ESituacaoProcessoAdmPostagem.ATIVO);
        }

        public void VerificaSePodeInformarPublicacaoDiarioOficial(UsuarioLogado usuarioLogado)
        {
            VerificaSeUsuarioPodeInteragirNoProcessoAdmESeOMesmoEstaAtivoEoSeuInteressado(usuarioLogado);
            VerificaSeASituacaoEstaAtivaESeAreaDeCadastroDoVinculoDePostagemEhAreaAtualDoProcessoAdm();
            if (!EhValido) return;

            var situacoes = new[]
            {
                ESituacaoPostagem.NÃO_POSTADO,
                ESituacaoPostagem.DEVOLVIDO_COM_MOTIVO,
                ESituacaoPostagem.DEVOLVIDO_APÓS_ENTREGA,
                ESituacaoPostagem.INFORMADO_IDENTIFICAÇÃO_AR
            };
            if (!situacoes.Contains(SituacaoPostagemValorID))
                AdicionarQuebraDeRegra($"Não é permitido informar publicação de diário oficial quando o controle de postagem está com a situação: {SituacaoPostagemValorID.Descricao()}!");
        }

        public void VerificaSePodeInformarNumeroDoAR(UsuarioLogado usuarioLogado)
        {
            VerificaSeUsuarioPodeInteragirNoProcessoAdmESeOMesmoEstaAtivoEoSeuInteressado(usuarioLogado);
            VerificaSeASituacaoEstaAtivaESeAreaDeCadastroDoVinculoDePostagemEhAreaAtualDoProcessoAdm();

            if (!SituacaoAtualPermiteInformarNumeroAR())
                AdicionarQuebraDeRegra($"Não é permitido informar Número do AR quando o controle de postagem está com a situação: {SituacaoPostagemValorID.Descricao()}!");
        }

        private void VerificaSePodeInformarPostagemParaOUltimoControleDePostagem()
        {
            VerificaSeASituacaoEstaAtivaESeAreaDeCadastroDoVinculoDePostagemEhAreaAtualDoProcessoAdm();
            VerificaSeEstaComSituacaoDePostagem(ESituacaoPostagem.INFORMADO_IDENTIFICAÇÃO_AR);

            if (UltimoControlePostagem == null)
                AdicionarQuebraDeRegra($"Número do AR não foi informado corretamente para o processo {ProcessoAdministrativo.NumeroProtocoloFormatado}!");
        }

        internal void VerificaSePodeReceberAR(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeReceberAROuInformarDevolucaoARRecebido(usuarioLogado);
            VerificaSeEstaComSituacaoDePostagem(ESituacaoPostagem.ENVIADO_AOS_CORREIOS);

            if (UltimoControlePostagem == null)
            {
                AdicionarQuebraDeRegra($"Número do AR não foi informado corretamente para o processo {ProcessoAdministrativo.NumeroProtocoloFormatado}!");
                return;
            }

            UltimoControlePostagem.VerificaSePodeReceberAROuSuaDevolucao();
            if (UltimoControlePostagem.EhValido) return;

            AdicionarMensagens(UltimoControlePostagem.ObterMensagens());
            EhValido = false;
        }

        internal void EstadoValidoInformarPublicacaoDiarioOficial()
        {
            ValidarTipoEDataPublicacaoDiarioOficial();

            if (ProcessoAdmPostagemID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o vínculo da postagem!");

            if (!Edicao.HasValue || Edicao <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a ediçao!");

            if (!Secao.HasValue || Secao <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a seção!");

            if (!Pagina.HasValue || Pagina <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a página!");

            if (string.IsNullOrWhiteSpace(Link))
                AdicionarQuebraDeRegra("Obrigatório informar o link!");

            if (ProcessoAdmDocumentoDiarioOficial?.Anexo == null)
                AdicionarQuebraDeRegra("Obrigatório informar o anexo!");
        }

        public void ReceberAROuSuaDevolucao(ReceberAR receberAr, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeReceberAR(usuarioLogado);
            if (!EhValido) return;

            UltimoControlePostagem.ReceberAROuSuaDevolucao(receberAr, usuarioLogado.UsuarioID);
            if (!UltimoControlePostagem.EhValido)
            {
                AdicionarMensagens(UltimoControlePostagem.ObterMensagens());
                EhValido = false;
                return;
            }

            AtribuirSituacaoPostagem(receberAr.RecebeuAR ? ESituacaoPostagem.RECEBIDO_AR : ESituacaoPostagem.DEVOLVIDO_COM_MOTIVO, usuarioLogado.UsuarioID);
        }

        public void InformarNumeroAR(ControlePostagem controlePostagem, DateTime dataCadastroAR, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeInformarNumeroDoAR(usuarioLogado);
            ValidarDataComDataLimite(dataCadastroAR);
            controlePostagem.AtribuirUsuarioEDataCadastroAR(dataCadastroAR, usuarioLogado.UsuarioID); controlePostagem.AtribuirNome(Pessoa.Nome);

            if (!controlePostagem.EstadoValido())
            {
                AdicionarMensagens(controlePostagem.ObterMensagens());
                EhValido = false;
            }
            if (!EhValido) return;

            UltimoControlePostagem = controlePostagem;
            SituacaoPostagemValorID = ESituacaoPostagem.INFORMADO_IDENTIFICAÇÃO_AR;
        }

        internal void AdicionarMotivoDeDevolucaoNoControleDePostagem(MotivoDevolucaoAR motivo)
        {
            VerificaSeEstaComSituacaoDePostagem(ESituacaoPostagem.ENVIADO_AOS_CORREIOS);
            if (!EhValido) return;

            UltimoControlePostagem.AdicionarMotivoDevolucao(motivo);
            if (UltimoControlePostagem.EhValido) return;

            AdicionarMensagens(UltimoControlePostagem.ObterMensagens());
            EhValido = false;
        }

        public void InformarPostagem(DateTime dataPostagem, int usuarioID)
        {
            InformarPostagem(null, dataPostagem, usuarioID);
        }

        internal void InformarPostagem(RelatorioPostagem relatorio, DateTime dataPostagem, int usuarioID)
        {
            VerificaSePodeInformarPostagemParaOUltimoControleDePostagem();
            ValidarDataComDataLimite(dataPostagem);

            if (!EhValido) return;

            UltimoControlePostagem.AtribuirRelatorioEDataPostagem(relatorio, dataPostagem, usuarioID);
            if (!UltimoControlePostagem.EhValido)
            {
                AdicionarMensagens(UltimoControlePostagem.ObterMensagens());
                EhValido = false;
                return;
            }

            AtribuirSituacaoPostagem(ESituacaoPostagem.ENVIADO_AOS_CORREIOS, usuarioID);
        }

        internal void AtribuirDataLimite(DateTime dataLimite)
        {
            if (DataLimite != MinValue) return;

            DataLimite = dataLimite;
        }

        internal void AtribuirProcessoAdmDocumentoID(int processoAdmDocumentoID)
        {
            if (ProcessoAdmDocumentoID.HasValue) return;

            ProcessoAdmDocumentoID = processoAdmDocumentoID;
        }

        internal void ConfigurarCamposParaInsercao(ProcessoAdministrativo processoAdministrativo, Pessoa pessoa, int usuarioID)
        {
            ProcessoAdministrativo = processoAdministrativo;
            ProcessoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID;
            AreaCadastroID = processoAdministrativo.AreaAtualID;
            Pessoa = pessoa;
            PessoaID = pessoa?.PessoaID ?? 0;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoProcessoAdmPostagem.ATIVO;
            SituacaoPostagemValorID = ESituacaoPostagem.NÃO_POSTADO;
        }

        internal void ConfigurarCamposParaInformarPublicacaoDiarioOficial(ProcessoAdmPostagem processoAdmPostagemTela, int usuarioID)
        {
            TipoPublicacaoDiarioOficialValorID = processoAdmPostagemTela.TipoPublicacaoDiarioOficialValorID;
            DataPublicacao = processoAdmPostagemTela.DataPublicacao;
            Pagina = processoAdmPostagemTela.Pagina;
            Secao = processoAdmPostagemTela.Secao;
            Edicao = processoAdmPostagemTela.Edicao;
            Link = processoAdmPostagemTela.Link;

            LimparDataPrevisaoTermoIniciaNoJulgamentoValidoProcessoAI(usuarioID);

            AtribuirSituacaoPostagem(ESituacaoPostagem.PUBLICADO_EM_DIÁRIO_OFICIAL, usuarioID);
        }

        internal void VerificaSePodeCancelarNumeroAR(UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacaoDePostagem(ESituacaoPostagem.INFORMADO_IDENTIFICAÇÃO_AR);
            if (!EhValido) return;

            VerificaSeEstaComSituacao(ESituacaoProcessoAdmPostagem.ATIVO);
            if (!EhValido) return;

            if (AreaCadastroID != ProcessoAdministrativo.AreaAtualID)
            {
                AdicionarQuebraDeRegra($"Só é permitido cancelar o {UltimoControlePostagem?.NumeroARComMascara} quando a área atual do Processo Administrativo for {AreaCadastro?.Descricao}!");
                return;
            }

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (!ProcessoAdministrativo.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(ProcessoAdministrativo.ObterMensagens());
                return;
            }

            ProcessoAdministrativo.VerificaSePossuiInteressadoAtivoPorCpfCnpj(Pessoa.CpfCnpj);
            if (!ProcessoAdministrativo.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(ProcessoAdministrativo.ObterMensagens());
                return;
            }

            ProcessoAdministrativo.VerificaSePodeInteragirNoProcesso(usuarioLogado);
            if (ProcessoAdministrativo.EhValido) return;

            EhValido = false;
            AdicionarMensagens(ProcessoAdministrativo.ObterMensagens());
        }

        internal void CancelarNumeroAR(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeCancelarNumeroAR(usuarioLogado);
            if (!EhValido) return;

            AtribuirSituacaoPostagem(ESituacaoPostagem.NÃO_POSTADO, usuarioLogado.UsuarioID);
            UltimoControlePostagemID = null;
        }

        private void VerificaSePodeReceberAROuInformarDevolucaoARRecebido(UsuarioLogado usuarioLogado)
        {
            VerificaSeUsuarioPodeInteragirNoProcessoAdmESeOMesmoEstaAtivoEoSeuInteressado(usuarioLogado);
            VerificaSeASituacaoEstaAtivaESeAreaDeCadastroDoVinculoDePostagemEhAreaAtualDoProcessoAdm();
        }
        private void InformarUsuarioEDataDeAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
        private void ValidarTipoEDataPublicacaoDiarioOficial()
        {
            if (!TipoPublicacaoDiarioOficialValorID.HasValue || TipoPublicacaoDiarioOficialValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Tipo da Publicação!");

            if (!DataPublicacao.HasValue || DataPublicacao == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data da Publicação!");
            else
                ValidarDataComDataLimite(DataPublicacao.Value);
        }
        private void ValidarDataComDataLimite(DateTime data)
        {
            VerificaSeDataLimiteEstaPreenchida();

            if (data.Date >= DataLimite.Date) return;

            AdicionarQuebraDeRegra($"A data informada ({data.ToShortDateString()}) não pode ser menor que {DataLimite.ToShortDateString()}!");
        }
        private void AtribuirSituacaoPostagem(ESituacaoPostagem situacaoPostagemValorID, int usuarioID)
        {
            SituacaoPostagemValorID = situacaoPostagemValorID;
            InformarUsuarioEDataDeAtualizacao(usuarioID);
        }
    }
}