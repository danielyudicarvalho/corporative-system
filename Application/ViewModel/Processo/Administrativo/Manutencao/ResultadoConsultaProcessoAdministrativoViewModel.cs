namespace Application.ViewModel.Processo.Administrativo.Manutencao
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities.Autenticacao;
    using NivelAcesso;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    public class ResultadoConsultaProcessoAdministrativoViewModel
    {
        public ResultadoConsultaProcessoAdministrativoViewModel()
        {
            Interessados = new List<ProcessoAdmInteressadoViewModel>();
            NivelAcessos = new List<ProcessoAdmNivelAcessoViewModel>();
            Monitores = new List<ProcessoAdmMonitorViewModel>();
        }

        public Guid Id { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public string NumeroProtocolo { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string NumeroProtocoloAnexado { get; set; }
        public ENivelAcessoProcessoAdministrativo NivelAcessoValorID { get; set; }
        public string Assunto { get; set; }
        public string Servico { get; set; }
        public string AreaOrigem { get; set; }
        public string AreaAtual { get; set; }
        public ENaturezaProcessoAdministrativo NaturezaProcesso { get; set; }
        public string NomeUsuarioCadastro { get; set; }
        public string NomeUsuarioAtribuicao { get; set; }
        public DateTime DataCadastro { get; set; }
        public ESituacaoProcessoAdministrativo SituacaoValorID { get; set; }
        public EAcaoProcessoAdministrativo UltimaAcaoValorID { get; set; }

        public string ClassificacaoDescricao { get; set; }
        public bool PossuiDocumentosValidosParaMergePDF { get; protected set; }

        public IEnumerable<ProcessoAdmInteressadoViewModel> Interessados { get; set; }
        public IEnumerable<ProcessoAdmNivelAcessoViewModel> NivelAcessos { get; set; }
        public IEnumerable<ProcessoAdmMonitorViewModel> Monitores { get; set; }
        public IEnumerable<ProcessoAdmMonitorViewModel> MonitoresComSituacao(ESituacao situacao) => Monitores.Where(a => a.SituacaoValorID == situacao);
        public IEnumerable<ProcessoAdmNivelAcessoViewModel> NivelAcessosComSituacao(ESituacao situacao) => NivelAcessos.Where(a => a.SituacaoValorID == situacao);
        public IEnumerable<ProcessoAdmInteressadoViewModel> InteressadosComSituacao(ESituacao situacao) => Interessados.Where(a => a.SituacaoValorID == situacao);
        public bool UsuarioPodeVisualizarProcesso(UsuarioLogado usuarioLogado)
        {
            if (NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Público________Externo) return true;
                
            if(NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Público________Interno && (usuarioLogado.EhFuncionarioDoCrea) || Interessados.Any(i=>i.SituacaoValorID == ESituacao.ATIVO && i.CpfCnpj == usuarioLogado.CPF  || i.CpfCnpj == usuarioLogado.CNPJ)) return true;


            return NivelAcessosComSituacao(ESituacao.ATIVO) != null && NivelAcessosComSituacao(ESituacao.ATIVO).Any(x => x.UsuarioID == usuarioLogado.UsuarioID);
        }

        public string ObterAssunto()
        {
            return NivelAcessoValorID != ENivelAcessoProcessoAdministrativo.Restrito ? (Assunto ?? string.Empty).Length > 50 ? $"{Assunto.RecortarTexto(50)}..." : Assunto : string.Empty;
        }

        public bool PodeGerarPdf(UsuarioLogado usuarioLogado) => usuarioLogado != null
            && PossuiDocumentosValidosParaMergePDF
            && (NivelAcessoValorID != ENivelAcessoProcessoAdministrativo.Restrito || NivelAcessosComSituacao(ESituacao.ATIVO).Any(na => na.UsuarioID == usuarioLogado.UsuarioID));

        public bool PodeGerarPdfConsultaPublica => new[]
                                                   {
                                                       ENivelAcessoProcessoAdministrativo.Público________Externo,
                                                       ENivelAcessoProcessoAdministrativo.Público________Interno
                                                   }.Contains(NivelAcessoValorID) && PossuiDocumentosValidosParaMergePDF;
    }
}