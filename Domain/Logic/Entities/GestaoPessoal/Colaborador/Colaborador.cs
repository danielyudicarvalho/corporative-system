namespace Domain.Logic.Entities.GestaoPessoal.Colaborador
{
    using Architecture;
    using Autenticacao;
    using Cadastro.PF;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.GestaoPessoal;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador.Acesso;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador.Afastamento;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public partial class Colaborador : BaseEntity
    {
        public Colaborador() { }

        public Colaborador(int pessoaFisicaID, int cargoID, DateTime dataInicio, DateTime dataValidade)
        {
            PessoaFisicaID = pessoaFisicaID;
            DataValidade = dataValidade;
            Efetivo = false;
            Enquadramentos.Add(new ColaboradorEnquadramentoFuncional(cargoID, dataInicio));
        }

        public int ColaboradorID { get; set; }
        public int PessoaFisicaID { get; set; }
        public int? Matricula { get; set; }
        public ETipoConselho? TipoConselhoValorID { get; set; }
        public string NumeroConselho { get; set; }
        public int? ColaboradorEnquadramentoFuncionalID { get; set; }
        public bool Efetivo { get; set; }
        public DateTime? DataValidade { get; set; }
        public ESituacaoColaborador SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual PessoaFisica PessoaFisica { get; set; }
        public virtual ColaboradorEnquadramentoFuncional EnquadramentoFuncional { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<ColaboradorEnquadramentoFuncional> Enquadramentos { get; set; } = new List<ColaboradorEnquadramentoFuncional>();
        public virtual ICollection<ColaboradorHistorico> Historicos { get; set; } = new List<ColaboradorHistorico>();
        public virtual ICollection<ColaboradorAfastamento> Afastamentos { get; set; } = new List<ColaboradorAfastamento>();
        public virtual ICollection<ColaboradorAcessoForaExpediente> AcessosForaExpediente { get; set; } = new List<ColaboradorAcessoForaExpediente>();

        public IEnumerable<ColaboradorEnquadramentoFuncional> EnquadramentosAtivos => Enquadramentos.Where(l => l.SituacaoValorID == ESituacaoColaboradorEnquadramentoFuncional.ATIVO);

        public override bool EstadoValido()
        {
            EstadoValidoDadosColaborador();

            EstadoValidoLotacoesAtivas();

            EstadoValidoEnquadramentoAtivo();

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            return EhValido;
        }
       
        public bool EnquadramentoFuncionalEstaAtivo()
        {
            return EnquadramentoFuncional?.SituacaoValorID == ESituacaoColaboradorEnquadramentoFuncional.ATIVO;
        }
        
        internal void AdicionarHistorico(EAcaoColaborador acaoValorID, Colaborador colaborador, Colaborador colaboradorEdicao, int usuarioID)
        {
            var historico = new ColaboradorHistorico(acaoValorID, usuarioID);
            historico.CriarHistorico(colaborador, colaboradorEdicao);
            historico.EstadoValido();
            if (historico.EhValido)
            {
                Historicos.Add(historico);
                return;
            }
            
            AdicionarQuebrasDeRegra(historico.ObterMensagens());
        }
        
        internal void EstadoValidoEdicao()
        {
            EstadoValidoDadosColaborador();
            EstadoValidoEnquadramentoAtivo();

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (DataAtualizacao == null || DataAtualizacao == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Atualização!");

            if (UsuarioAtualizacaoID == null || UsuarioAtualizacaoID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Atualização!");
        }

        private void VerificaSeEstaComSituacao(ESituacaoColaborador situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"O colaborador {PessoaFisica?.Nome} não está {situacaoValorID.Descricao()}!");
        }
        private void AdicionarEnquadramentoFuncional(ColaboradorEnquadramentoFuncional enquadramentoFuncional, int usuarioID)
        {
            enquadramentoFuncional.ConfigurarCamposInsercao(usuarioID);
            enquadramentoFuncional.EstadoValido();
            if (enquadramentoFuncional.EhValido)
            {
                EnquadramentoFuncional = enquadramentoFuncional;
                Enquadramentos.Add(enquadramentoFuncional);
                return;
            }
            
            AdicionarQuebrasDeRegra(enquadramentoFuncional.ObterMensagens());
        }
        private void AtribuirSituacao(ESituacaoColaborador situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            InformarUsuarioDataAtualizacao(usuarioID);
           
        }
        private void FinalizarLotacoesAtivas(int usuarioID)
        {
            foreach (var pessoaArea in PessoaFisica.PessoasAreasValidas)
            {
                pessoaArea.Finalizar(Now, usuarioID);
                if (pessoaArea.EhValido) continue;

                AdicionarQuebrasDeRegra(pessoaArea.ObterMensagens());                
                return;
            }

        }
        private void FinalizarEnquadramentosAtivos(int usuarioID)
        {
            foreach (var enquadramento in EnquadramentosAtivos)
            {
                enquadramento.Finalizar(usuarioID);
                if (enquadramento.EhValido) continue;

                
                AdicionarQuebrasDeRegra(enquadramento.ObterMensagens());
            }
        }
        private void EstadoValidoDadosColaborador()
        {
            if (PessoaFisicaID <= 0 || PessoaFisica == null)
                AdicionarQuebraDeRegra("Obrigatório informar o Colaborador!");

            if (Efetivo)
            {
                if (!Matricula.HasValue || Matricula <= 0)
                    AdicionarQuebraDeRegra("Obrigatório informar a Matrícula quando o colaborador for efetivo!");

                if (DataValidade.HasValue)
                    AdicionarQuebraDeRegra("Não é permitido informar a Data de Validade quando o colaborador for efetivo!");
            }
            else
            {
                if (!DataValidade.HasValue || DataValidade == MinValue)
                    AdicionarQuebraDeRegra("Obrigatório informar a Data de Validade quando o colaborador não for efetivo!");
                else if (DataValidade < Today)
                    AdicionarQuebraDeRegra($"A Data de Validade não pode ser menor que {Today.ToShortDateString()}!");
            }
        }
        private void EstadoValidoLotacoesAtivas()
        {
            if (!PessoaFisica.PessoasAreasValidas.Any())
                AdicionarQuebraDeRegra("Obrigatório informar ao menos uma Área de Lotação!");
        }
        private void EstadoValidoEnquadramentoAtivo()
        {
            if (!EnquadramentosAtivos.Any())
                AdicionarQuebraDeRegra("Obrigatório informar o Enquadramento Funcional!");
            else
            {
                var enquadramento = EnquadramentosAtivos.Last();
                enquadramento.EstadoValido();
                if (!enquadramento.EhValido)
                {
                    EhValido = false;
                    AdicionarMensagens(enquadramento.ObterMensagens());
                    return;
                }

                if (enquadramento.Cargo.EnquadramentoFuncionalExigeInfoConselho())
                {
                    if (!TipoConselhoValorID.HasValue)
                        AdicionarQuebraDeRegra("Obrigatório informar o Tipo do Conselho!");

                    if (string.IsNullOrWhiteSpace(NumeroConselho))
                        AdicionarQuebraDeRegra("Obrigatório informar o Número do Conselho!");
                }
                else
                {
                    if (TipoConselhoValorID.HasValue)
                        AdicionarQuebraDeRegra("Não é permitido informar o Tipo do Conselho quando o Enquadramento Funcional não exigir a informação!");

                    if (!string.IsNullOrWhiteSpace(NumeroConselho))
                        AdicionarQuebraDeRegra("Não é permitido informar o Número do Conselho quando o Enquadramento Funcional não exigir a informação!");
                }
            }
        }

        private void InformarUsuarioDataAtualizacao(int usuarioID) 
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }


    }
}