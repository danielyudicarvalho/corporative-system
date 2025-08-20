namespace Domain.Logic.Entities.Receituario.Credenciamento
{
    using Architecture;
    using Autenticacao;
    using Cadastro.PF.Profissional;
    using Commons.Util;
    using ConstantTypes;
    using System;
    using System.Linq;
    using static System.DateTime;
    using System.Collections.Generic;
    using Externa;

    public class ReceitaAgroCredenciamentoProfissional : BaseEntity
    {
        public ReceitaAgroCredenciamentoProfissional()
        {
        }
        public ReceitaAgroCredenciamentoProfissional(int profissionalID,int usuarioID)
        {
            ProfissionalSistemaID = profissionalID;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public int ReceitaAgroCredenciamentoProfissionalID { get; set; }
        public int ReceitaAgroCredenciamentoID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public ESituacaoReceitaAgroCredenciamentoProfissional SituacaoValorID { get; set; }
        public DateTime? DataAtivacaoRejeicao { get; set; }
        public int? UsuarioCancelamentoID { get; set; }
        public DateTime? DataCancelamento { get; set; }

        public virtual ReceitaAgroCredenciamento ReceitaAgroCredenciamento { get; set; }
        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioCancelamento { get; set; }
        public virtual ICollection<ReceitaAgroExterna> ReceitasExterna { get; set; }


        public void VerificaSePodeRealizarAprovacao()
        {
            if(SituacaoValorID == ESituacaoReceitaAgroCredenciamentoProfissional.AGUARDANDO_APROVAÇÃO) return;

            AdicionarQuebraDeRegra($"Não é permitido realizar aprovação pois a solicitação não está {ESituacaoReceitaAgroCredenciamentoProfissional.AGUARDANDO_APROVAÇÃO.Descricao()} ");
        }

        public void Autorizar(bool autoriza)
        {
            VerificaSePodeRealizarAprovacao();
            if(!EhValido) return;

            SituacaoValorID = autoriza
                ? ESituacaoReceitaAgroCredenciamentoProfissional.ATIVO
                : ESituacaoReceitaAgroCredenciamentoProfissional.NÃO_AUTORIZADO;
            DataAtivacaoRejeicao = Now;
        }

        public bool PodeSerDesvinculado => new[] { ESituacaoReceitaAgroCredenciamentoProfissional.AGUARDANDO_APROVAÇÃO, ESituacaoReceitaAgroCredenciamentoProfissional.ATIVO }.Contains(SituacaoValorID);

        public override bool EstadoValido()
        {
            if (ProfissionalSistemaID <= 0)
                AdicionarQuebraDeRegra("Informe o Profissional!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de cadastro!");

            if (SituacaoValorID == 0)
                AdicionarQuebraDeRegra("Informe a Situação!");

            return EhValido;
        }

        public void VerificaSePodeSerDesviculado()
        {
            if (PodeSerDesvinculado) return;

            AdicionarQuebraDeRegra($"O profissional {ProfissionalSistema.Nome} não pode ser desvinculado porque está {SituacaoValorID.Descricao()}!");
        }

        public void Desvincular(int usuarioID)
        {
            if (!PodeSerDesvinculado) return;

            SituacaoValorID = ESituacaoReceitaAgroCredenciamentoProfissional.CANCELADO;
            DataCancelamento = Now;
            UsuarioCancelamentoID = usuarioID;
        }
    }
}