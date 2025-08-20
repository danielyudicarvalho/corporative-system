namespace Domain.Logic.Entities.Cadastro
{
    using System.Collections.Generic;
    using System;
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using Arquivo;
    using System.Linq;
    using Domain.Logic.ConstantTypes.Cadastro;
    public class Restricao : Auditor
    {
        public int RestricaoID { get; set; }
        public int? PessoaID { get; set; }
        public string NumeroDocumento { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public string Observacao { get; set; }
        public int? TituloProfissionalID { get; set; }
        public ESituacaoRestricao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Pessoa Pessoa { get; set; }
        public virtual TituloProfissional TituloProfissional { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual ICollection<Valor> Tipos { get; set; } = new List<Valor>();

        //não mapeado
        public Anexo Anexo { get; set; }


        public bool PossuiTipo(ETipoRestricao tipo)
        {
            return Tipos.Any(t => t.ValorID == tipo.ToInt32());
        }

        internal void VerificaSeEstaComSituacao(ESituacaoRestricao situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A restrição não está{situacao.Descricao()}!");
        }


        internal void VerificaSePodeSerFinalizada(DateTime dataFinal)
        {
            VerificaSeEstaComSituacao(ESituacaoRestricao.ATIVO);

            if (DataInicio > dataFinal)
            {
                AdicionarQuebraDeRegra("A data final não pode ser menor que a data de início.");
                return;
            }
            if (dataFinal > DateTime.Today)
                AdicionarQuebraDeRegra("A data final não pode ser maior que a data atual.");
        }

        internal void Editar(Restricao restricao, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoRestricao.ATIVO);

            if (!EhValido) return;

            Tipos.Clear();

            Tipos = restricao.Tipos;
            PessoaID = restricao.PessoaID;
            TituloProfissionalID = restricao.TituloProfissionalID;
            NumeroDocumento = restricao.NumeroDocumento;
            DataInicio = restricao.DataInicio;
            Observacao = restricao.Observacao;

            InformarUsuarioDataAtualizacao(usuarioID);

        }


        internal void Cancelar(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoRestricao.ATIVO);

            if (!EhValido) return;

            SituacaoValorID = ESituacaoRestricao.CANCELADO;
            InformarUsuarioDataAtualizacao(usuarioID);
        }


        internal void Finalizar(DateTime datafinal, int usuarioID)
        {

            VerificaSePodeSerFinalizada(datafinal);
            if (!EhValido) return;

            DataFinal = datafinal;
            SituacaoValorID = ESituacaoRestricao.FINALIZADO;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void InformarUsuarioDataCadastroSituacao(int usuarioID)
        {
            if(RestricaoID >0) return;

            SituacaoValorID = ESituacaoRestricao.ATIVO;
            DataCadastro = DateTime.Now;
            UsuarioCadastroID = usuarioID;
        }

        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            DataAtualizacao = DateTime.Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        public override bool EstadoValido()
        {
            if (!Tipos.Any())
            {
                AdicionarQuebraDeRegra("Informe ao menos um Tipo para a restrição.");
                return false;
            }

            if(PossuiTipo(ETipoRestricao.Interrompe_prazo_processual) && Tipos.Count >1)
                AdicionarQuebraDeRegra($"O Tipo {ETipoRestricao.Interrompe_prazo_processual.Descricao()} não pode ser agrupado com outros tipos de restrição!");

            if (PossuiTipo(ETipoRestricao.Interrompe_prazo_processual) && (PessoaID.HasValue || TituloProfissionalID.HasValue))
                AdicionarQuebraDeRegra($"Não é permitido informar a Pessoa Física/Jurídica ou o Título do profissional para o tipo {ETipoRestricao.Interrompe_prazo_processual.Descricao()}.");

            if (!PossuiTipo(ETipoRestricao.Interrompe_prazo_processual) && (!PessoaID.HasValue || PessoaID <= 0) && (!TituloProfissionalID.HasValue || TituloProfissionalID <= 0))
                AdicionarQuebraDeRegra("Informe a Pessoa Física/Jurídica ou o Título do profissional.");

            if (PessoaID != null && PessoaID != 0 && TituloProfissionalID != null && TituloProfissionalID != 0)
                AdicionarQuebraDeRegra("Uma restrição não pode ser cadastrada para uma Pessoa Física/Jurídica e um Título ao mesmo tempo.");

            if (string.IsNullOrEmpty(NumeroDocumento))
                AdicionarQuebraDeRegra("Informe o Número do documento.");

            if (DataInicio == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a Data de início.");

            if (string.IsNullOrEmpty(Observacao))
                AdicionarQuebraDeRegra("Informe a Observação.");

            if (RestricaoID == 0 && Anexo == null)
                AdicionarQuebraDeRegra("Informe o anexo para comprovar a restrição.");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            if (DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            return EhValido;
        }
    }
}
