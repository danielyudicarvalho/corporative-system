namespace Domain.Logic.Entities.Cadastro.Arquivo
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro.Arquivo;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public class Documento : BaseEntity
    {
        public Documento() { }

        public Documento(string descricao, bool eHAtuomatico, ETipoDocumentoAutomatico? tipoDocumentoAutomaticoValorID, int usuarioID)
        {
            Descricao = descricao;
            EhAutomatico = eHAtuomatico;
            TipoDocumentoAutomaticoValorID = tipoDocumentoAutomaticoValorID;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoDocumento.PENDENTE;
            DataCadastro = Now;
        }

        public int DocumentoID { get; set; }
        public string Descricao { get; set; }
        public ESituacaoDocumento SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public bool EhAutomatico { get; set; }
        public ETipoDocumentoAutomatico? TipoDocumentoAutomaticoValorID { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<Metadado> Metadados { get; set; } = new List<Metadado>();
        public virtual ICollection<DocumentoServico> Servicos { get; set; } = new List<DocumentoServico>();

        public IEnumerable<Metadado> MetadadosObrigatorios => Metadados.Where(x => x.EhObrigatorio);

        public bool PodeSerCancelado => SituacaoValorID == ESituacaoDocumento.ATIVO;
        public bool PodeSerAtivado => SituacaoValorID != ESituacaoDocumento.ATIVO;
        public bool PodeVincularOuDesvincularServico => SituacaoValorID != ESituacaoDocumento.CANCELADO;

        public void AdicionarMetadado(Metadado metadado)
        {
            metadado.ValidarNovoMetadado(this);
            if (metadado.EhValido)
                Metadados.Add(metadado);
            else
            {
                AdicionarMensagens(metadado.ObterMensagens());
                EhValido = false;
            }
        }

        public void RemoverMetadado(int metadadoID)
        {
            var metadado = Metadados.FirstOrDefault(x => x.MetadadoID == metadadoID);
            if (metadado == null)
            {
                AdicionarQuebraDeRegra("Metadado não encontrado!");
                return;
            }

            Metadados.Remove(metadado);
        }

        public void VincularServico(DocumentoServico documentoServico, int usuarioID)
        {
            documentoServico.ConfiguraCamposParaInsercao(usuarioID);
            documentoServico.ValidarNovoServico(this);
            if (documentoServico.EhValido)
                Servicos.Add(documentoServico);
            else
            {
                AdicionarMensagens(documentoServico.ObterMensagens());
                EhValido = false;
            }
        }

        public void DesvincularServico(DocumentoServico documentoServico, int usuarioID)
        {
            documentoServico.VerificaSePodeDesvincularServico(Servicos.ToList());
            if (!documentoServico.EhValido)
            {
                AdicionarMensagens(documentoServico.ObterMensagens());
                EhValido = false;
                return;
            }

            var servico = Servicos.Last(s => s.ServicoID == documentoServico.ServicoID && s.PodeSerCancelado);
            servico.Cancelar(usuarioID);
        }

        public void Editar(Documento documento, int usuarioID)
        {
            if (!PodeSerEditado()) return;

            Descricao = documento.Descricao;
            EhAutomatico = documento.EhAutomatico;
            TipoDocumentoAutomaticoValorID = documento.TipoDocumentoAutomaticoValorID;

            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }

        public void Cancelar(int usuarioID)
        {
            if (!PodeSerCancelado) return;

            SituacaoValorID = ESituacaoDocumento.CANCELADO;
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }

        public void Ativar(int usuarioID)
        {
            if (!PodeSerAtivado) return;

            SituacaoValorID = ESituacaoDocumento.ATIVO;
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Descricao))
            {
                AdicionarQuebraDeRegra("Informe a Descrição");
                return false;
            }

            if (!EhAutomatico && !MetadadosObrigatorios.Any())
            {
                AdicionarQuebraDeRegra("Informe ao menos um metadado obrigatório para o Documento!");
                return false;
            }

            return true;
        }

        public void VerificaSePodeSerCancelado()
        {
            if (!PodeSerCancelado)
                AdicionarQuebraDeRegra($"O documento não pode ser cancelado pois está {SituacaoValorID.Descricao()}!");
        }

        public void VerificaSePodeSerAtivado()
        {
            if (!PodeSerAtivado)
                AdicionarQuebraDeRegra($"O documento não pode ser ativado pois está {SituacaoValorID.Descricao()}!");
        }

        public bool PodeSerEditado()
        {
            if (SituacaoValorID != ESituacaoDocumento.PENDENTE)
                AdicionarQuebraDeRegra($"O Documento está com situação {SituacaoValorID.Descricao()} portanto não pode ser Atualizado!");

            return EhValido;
        }

        public void VerificaSeEstaComSituacaoDiferenteDeCancelado()
        {
            if (SituacaoValorID != ESituacaoDocumento.CANCELADO) return;

            AdicionarQuebraDeRegra($"Não é permitido realizar operações em um documento {SituacaoValorID.Descricao()}!");
        }

        public bool MetadadoJaCadastrado(Metadado metadado)
        {
            return Metadados.Any(x => x.Descricao == metadado.Descricao && x.TipoMetaDadoValorID == metadado.TipoMetaDadoValorID);
        }

        public List<Area> ObterAreasDosServicos()
        {
            var areas = new List<Area>();
            foreach (var documentoServico in Servicos)
            {
                foreach (var area in documentoServico.Servico.AreasPermitidas)
                {
                    if (areas.Any(a => a.AreaID == area.AreaID)) continue;

                    areas.Add(area);
                }
            }

            return areas;
        }
    }
}