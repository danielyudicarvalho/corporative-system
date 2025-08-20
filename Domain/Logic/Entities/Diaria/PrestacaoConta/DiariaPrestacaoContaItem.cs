namespace Domain.Logic.Entities.Diaria.PrestacaoConta
{
    using Architecture;
    using Autenticacao;
    using Cadastro.Arquivo;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using Solicitacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class DiariaPrestacaoContaItem : BaseEntity
    {
        public DiariaPrestacaoContaItem() { }

        public DiariaPrestacaoContaItem(DiariaPrestacaoContaItem item, DiariaSolicitacaoRoteiro roteiro, int usuarioID)
        {
            DiariaSolicitacaoRoteiroID = roteiro?.DiariaSolicitacaoRoteiroID ?? 0;
            Roteiro = roteiro;
            AnexosRoteiro = item.AnexosRoteiro;
            Placa = item.Placa;
            Marca = item.Marca;
            Modelo = item.Modelo;

            SituacaoValorID = ESituacaoDiariaPrestacaoContaItem.ATIVO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }


        public int DiariaPrestacaoContaItemID { get; set; }
        public int DiariaPrestacaoContaID { get; set; }
        public int DiariaSolicitacaoRoteiroID { get; set; }
        public string Placa { get; set; }
        public string Modelo { get; set; }
        public string Marca { get; set; }
        public ESituacaoDiariaPrestacaoContaItem SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual DiariaPrestacaoConta PrestacaoConta { get; set; }
        public virtual DiariaSolicitacaoRoteiro Roteiro { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual ICollection<SumarioAnexo> AnexosRoteiro { get; set; } = new List<SumarioAnexo>();

        public List<Anexo> Anexos { get; set; } = new List<Anexo>();

        public override bool EstadoValido()
        {
            if (DiariaSolicitacaoRoteiroID <= 0 || Roteiro == null)
            {
                AdicionarQuebraDeRegra("Informe o roteiro!");
                return false;
            }

            if (Roteiro.EhMeioDeTransporte(new[] { EMeioTransporte.Aéreo, EMeioTransporte.Ônibus }) && !AnexosRoteiro.Any())
                AdicionarQuebraDeRegra($"Informe o anexo do {Roteiro.MeioTransporteValorID.Descricao()}!");

            if (Roteiro.MeioTransporteValorID == EMeioTransporte.Veículo_Próprio)
            {
                if (string.IsNullOrEmpty(Placa) || !Placa.ValidarPlacaVeiculo())
                    AdicionarQuebraDeRegra("Informe a Placa do veículo válida!");

                if (string.IsNullOrEmpty(Marca))
                    AdicionarQuebraDeRegra("Informe a Marca do veículo!");

                if (string.IsNullOrEmpty(Modelo))
                    AdicionarQuebraDeRegra("Informe o Modelo do veículo!");
            }

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de cadastro");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de cadastro!");

            return EhValido;
        }
    }
}