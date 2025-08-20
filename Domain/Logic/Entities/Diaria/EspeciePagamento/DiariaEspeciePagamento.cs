namespace Domain.Logic.Entities.Diaria.EspeciePagamento
{
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public class DiariaEspeciePagamento : BaseEntity
    {
        public DiariaEspeciePagamento() { }
        public int DiariaEspeciePagamentoID { get; set; }
        public EEspeciePagamento EspecieValorID { get; set; }
        public ETipoBeneficiario? TipoBeneficiarioValorID { get; set; }
        public decimal Valor { get; set; }
        public decimal? ValorLimite { get; set; }
        public int Exercicio { get; set; }
        public DateTime? DataValidade { get; set; }
        public ESituacaoDiariaEspeciePagamento SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<UnidadeFederativa> UFs { get; set; } = new List<UnidadeFederativa>();


        public string ObterDescricaoUFParaMemoriaDeCalculo()
        {
            if (!UFs.Any()) return null;

            if (UFs.Count == 1) return $"Estado de {UFs.First().UF}";

            return "Outros Estados";
        }

        public void VerificaSeEstaComSituacao(ESituacaoDiariaEspeciePagamento situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A espécie de pagamento não está {situacao.Descricao()}!");
        }

        public void Ativar(int usuarioID)
        {
            VerificaSePodeAtivar();

            if (!EhValido) return;

            SituacaoValorID = ESituacaoDiariaEspeciePagamento.ATIVO;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        public void Cancelar(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoDiariaEspeciePagamento.CANCELADO) return;

            SituacaoValorID = ESituacaoDiariaEspeciePagamento.CANCELADO;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void InformarSituacaoUsuarioDataCadastro(int usuarioID)
        {
            if (DiariaEspeciePagamentoID != 0) return;

            SituacaoValorID = ESituacaoDiariaEspeciePagamento.PENDENTE;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        private void VerificaSePodeAtivar()
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaEspeciePagamento.PENDENTE);

            if(DataValidade < Today)
                AdicionarQuebraDeRegra("A espécie de pagamento está vencida!");
        }

        public override bool EstadoValido()
        {
            if (EspecieValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Espécie!");

            if (Valor <= 0)
                AdicionarQuebraDeRegra("Informe o Valor!");

            switch (EspecieValorID)
            {
                case EEspeciePagamento.Indenização_por_quilometro_rodado:
                    {
                        ValidarValorLimiteEDataValidade();
                        break;
                    }
                case EEspeciePagamento.Emissão_de_passagem_aérea:
                    VerificaSeUFsFoiInformada();
                    break;
                case EEspeciePagamento.Diária:
                    if (TipoBeneficiarioValorID == null || TipoBeneficiarioValorID <= 0)
                        AdicionarQuebraDeRegra("Informe o Tipo beneficiário!");

                    VerificaSeUFsFoiInformada();
                    break;
            }

            if (Exercicio <= 0)
                AdicionarQuebraDeRegra("Informe o Exercício!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Cadastro!");

            return EhValido;
        }

        internal void VerificaSePodeSerUtilizadaParaCalculoDeIndenizacaoPorQuilometroOuValorLimitePassagemAerea(int numeroRoteiro)
        {
            if (!ValorLimite.HasValue)
                AdicionarQuebraDeRegra($"A espécie de pagamento de {EspecieValorID.Descricao().ToLower()} não possui valor de limite para o roteiro {numeroRoteiro}!");

            if (!DataValidade.HasValue)
                AdicionarQuebraDeRegra($"A espécie de pagamento de {EspecieValorID.Descricao().ToLower()} não possui data de validade para o roteiro {numeroRoteiro}!");
            else if (DataValidade < Today)
                AdicionarQuebraDeRegra($"A espécie de pagamento de {EspecieValorID.Descricao().ToLower()} está com a data de validade vencida para o roteiro {numeroRoteiro}!");
        }

        private void VerificaSeUFsFoiInformada()
        {
            if (!UFs.Any())
                AdicionarQuebraDeRegra("Informe a(s) UF(s)!");
        }
        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
        private void ValidarValorLimiteEDataValidade()
        {
            if (ValorLimite == null || ValorLimite <= 0)
                AdicionarQuebraDeRegra("Informe o Valor Limíte!");

            if (ValorLimite < Valor)
                AdicionarQuebraDeRegra("O Valor Limíte não pode ser menor que o Valor!");

            if (DataValidade == null || DataValidade == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de validade!");

            if (DataValidade < Today)
                AdicionarQuebraDeRegra($"Data de Validade não pode ser menor que {Today.ToShortDateString()}!");
        }
    }
}