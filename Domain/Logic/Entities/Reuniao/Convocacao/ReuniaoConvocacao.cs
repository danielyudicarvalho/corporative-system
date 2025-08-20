namespace Domain.Logic.Entities.Reuniao.Convocacao
{
    using Architecture;
    using Autenticacao;
    using Cadastro.PF;
    using Commons.Util;
    using ConstantTypes;
    using Cadastro.Arquivo;
    using Pauta;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public partial class ReuniaoConvocacao : BaseEntity
    {
        public const string TextoNumeroMensagemEletronica = "NumeroMensagemEletronica";

        public ReuniaoConvocacao() { }

        public ReuniaoConvocacao(string texto, List<ReuniaoConvocado> convocados, int usuarioID)
        {
            Texto = texto;
            Convocados = convocados;
            SituacaoValorID = ESituacaoReuniaoConvocacao.ATIVA;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public int ReuniaoConvocacaoID { get; set; }
        public int ReuniaoPautaID { get; set; }
        public int? ReuniaoConvocacaoSubstituidaID { get; set; }
        public string Texto { get; set; }
        public DateTime? DataEnvio { get; set; }
        public int? UsuarioEnvioID { get; set; }
        public ESituacaoReuniaoConvocacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ReuniaoPauta Pauta { get; set; }
        public virtual ReuniaoConvocacao ConvocacaoSubstituida { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioEnvio { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<ReuniaoConvocado> Convocados { get; set; } = new List<ReuniaoConvocado>();

        public IEnumerable<ReuniaoConvocado> ConvocadosAtivos => Convocados.Where(c => c.SituacaoValorID == ESituacaoReuniaoConvocado.ATIVO);

        internal void VerificaSeReuniaoNaoFoiIniciada()
        {
            Pauta.VerificaSePossuiReuniaoValidaDiferenteDeCancelada();
            if (Pauta.EhValido) return;

            AdicionarQuebrasDeRegra(Pauta.ObterMensagens());
        }

        internal void VerificaSeEstaComSituacao(ESituacaoReuniaoConvocacao situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A convocação não está com a situação {situacao.Descricao()}!");
        }

        internal void RegistrarLeitura(Guid id, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoConvocacao.ATIVA);
            VerificaSeReuniaoNaoFoiIniciada();
            if (!EhValido) return;

            var convocado = ObterConvocadoPorId(id);
            if (convocado == null)
            {
                AdicionarQuebraDeRegra("Convocado não encontrado!");
                return;
            }

            convocado.RegistrarLeitura(usuarioID);
            if (!convocado.EhValido)
            {
                AdicionarQuebrasDeRegra(convocado.ObterMensagens());
                return;
            }

            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void RegistrarPresenca(Guid id, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoConvocacao.ATIVA);
            VerificaSeReuniaoNaoFoiIniciada();
            if (!EhValido) return;

            var convocado = ObterConvocadoPorId(id);
            if (convocado == null)
            {
                AdicionarQuebraDeRegra("Convocado não encontrado!");
                return;
            }

            convocado.RegistrarPresenca(usuarioID);
            if (!convocado.EhValido)
            {
                AdicionarQuebrasDeRegra(convocado.ObterMensagens());
                return;
            }

            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void RegistrarAusencia(Guid id, string justificativa, SumarioAnexo sumarioAnexo, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoConvocacao.ATIVA);
            VerificaSeReuniaoNaoFoiIniciada();
            if (!EhValido) return;

            var convocado = ObterConvocadoPorId(id);
            if (convocado == null)
            {
                AdicionarQuebraDeRegra("Convocado não encontrado!");
                return;
            }

            convocado.RegistrarAusencia(justificativa, sumarioAnexo, usuarioID);
            if (!convocado.EhValido)
            {
                AdicionarQuebrasDeRegra(convocado.ObterMensagens());
                return;
            }

            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void AdicionarConvocado(string nome, string email, string descricao, int usuarioID)
        {
            AdicionarConvocado(new ReuniaoConvocado(nome, email, descricao, usuarioID));
        }

        internal void AdicionarConvocado(PessoaFisica pessoaFisica, string descricao, int usuarioID)
        {
            AdicionarConvocado(new ReuniaoConvocado(pessoaFisica?.PessoaID ?? 0, pessoaFisica, descricao, usuarioID));
        }

        internal void AdicionarConvocado(ReuniaoConvocado convocado)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoConvocacao.ATIVA);
            if (!EhValido) return;

            Pauta.VerificaSePossuiReuniaoValidaDiferenteDeCancelada();
            if (!Pauta.EhValido)
            {
                AdicionarQuebrasDeRegra(Pauta.ObterMensagens());
                return;
            }

            if (convocado.EstadoValido())
            {
                if (ConvocadosAtivos.Any(c => c.Email == convocado.Email))
                {
                    AdicionarQuebraDeRegra($"O e-mail {convocado.Email} já foi informado para outro convocado!");
                    return;
                }

                Convocados.Add(convocado);
                return;
            }

            AdicionarQuebrasDeRegra(convocado.ObterMensagens());
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(Texto))
                AdicionarQuebraDeRegra("Obrigatório informar o texto!");
            else if (Texto.Contains(TextoNumeroMensagemEletronica))
                AdicionarQuebraDeRegra("Obrigatório informar o número da mensagem eletrônica!");

            if (!ConvocadosAtivos.Any())
                AdicionarQuebraDeRegra("Obrigatório informar ao menos um convocado!");
            else if (new[] { EFinalidadeReuniao.Plenária, EFinalidadeReuniao.Câmara_especializada }.Contains(Pauta.Agenda.FinalidadeValorID) && ConvocadosAtivos.All(c => !c.CargoID.HasValue))
                AdicionarQuebraDeRegra("Obrigatório informar ao menos um conselheiro!");
            else if (new[] { EFinalidadeReuniao.Comissão, EFinalidadeReuniao.Diretoria }.Contains(Pauta.Agenda.FinalidadeValorID) && ConvocadosAtivos.All(c => !c.CargoID.HasValue))
                AdicionarQuebraDeRegra("Obrigatório informar ao menos um integrante!");
            else
            {
                if (new[] { EFinalidadeReuniao.Plenária, EFinalidadeReuniao.Câmara_especializada, EFinalidadeReuniao.Comissão, EFinalidadeReuniao.Diretoria }.Contains(Pauta.Agenda.FinalidadeValorID)
                    && ConvocadosAtivos.All(c => c.Cargo == null))
                    AdicionarQuebraDeRegra("Obrigatório informar ao menos um convocado!");

                foreach (var convocado in ConvocadosAtivos)
                {
                    if (convocado.EstadoValido()) continue;

                    AdicionarQuebrasDeRegra(convocado.ObterMensagens());
                }
            }

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            return EhValido;
        }

        internal void CancelarConvocado(Guid id, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoConvocacao.ATIVA);
            if (!EhValido) return;

            Pauta.VerificaSePossuiReuniaoValidaDiferenteDeCancelada();
            if (!Pauta.EhValido)
            {
                AdicionarQuebrasDeRegra(Pauta.ObterMensagens());
                return;
            }

            var convocado = ObterConvocadoPorId(id);
            if (convocado == null)
            {
                AdicionarQuebraDeRegra("Não foi possível localizar o convocado!");
                return;
            }

            convocado.Cancelar(usuarioID);
            if (convocado.EhValido) return;

            AdicionarQuebrasDeRegra(convocado.ObterMensagens());
        }

        internal ReuniaoConvocado ObterConvocadoPorId(Guid id)
        {
            return Convocados.FirstOrDefault(x => x.Id == id);
        }

        internal void Cancelar(int usuarioID)
        {
            if (SituacaoValorID != ESituacaoReuniaoConvocacao.ATIVA) return;

            ConvocadosAtivos.Where(c => c.PodeSerCancelado()).Select(c => c.Id).ToList().ForEach(id => CancelarConvocado(id, usuarioID));
            if (!EhValido) return;

            AtribuirSituacao(ESituacaoReuniaoConvocacao.CANCELADA, usuarioID);
        }

        internal void AdicionarConvocadoSuplente(Guid id, int usuarioID)
        {
            var convocado = ObterConvocadoPorId(id);
            if (convocado == null)
            {
                AdicionarQuebraDeRegra("Não foi possível localizar o convocado!");
                return;
            }

            convocado.VerificaSePodeSolicitarConvocacaoSuplente();
            if (!convocado.EhValido)
            {
                AdicionarQuebrasDeRegra(Pauta.ObterMensagens());
                return;
            }

            AdicionarConvocado(new ReuniaoConvocado(convocado, usuarioID));
        }

        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
        private void AtribuirSituacao(ESituacaoReuniaoConvocacao situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            InformarUsuarioDataAtualizacao(usuarioID);
        }
    }
}