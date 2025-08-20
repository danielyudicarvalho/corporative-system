namespace Domain.Logic.Entities.Processo.AutoInfracao
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Processo;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class ProcessoAIInstanciaJulgadora : BaseEntity
    {
        public int ProcessoAIInstanciaJulgadoraID { get; set; }
        public string Descricao { get; set; }
        public int? AreaID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public ETipoInstanciaJulgadora TipoInstanciaJulgadoraValorID { get; set; }
        public int? ProcessoAIProximaInstanciaJulgadoraID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public string SiglaArea => Area != null ? Area.Sigla : Descricao;
        public string SiglaComDescricao => Area != null ? $"{Area.DescricaoComSigla}" : Descricao;

        public virtual Area Area { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual ProcessoAIInstanciaJulgadora ProcessoAIProximaInstanciaJulgadora { get; set; }

        public virtual ICollection<Valor> Niveis { get; set; } = new List<Valor>();
        public virtual ICollection<Cargo> Cargos { get; set; } = new List<Cargo>();

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public void VerificaSeEhAInstancia(ETipoInstanciaJulgadora instancia)
        {
            if (TipoInstanciaJulgadoraValorID == instancia) return;

            AdicionarQuebraDeRegra($"A instância julgadora é {SiglaComDescricao}!");
        }

        public void VerificaSeEstaComSituacao(ESituacao situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"A instância julgadora {SiglaComDescricao} não está com a situação {situacaoValorID.Descricao()}!");
        }

        public void VerificaSePodeSerUtilizadoNaGeracaoDoProcessoAI()
        {
            VerificaSeEstaComSituacao(ESituacao.ATIVO);
            if (!EhValido) return;

            if (!new[] { ETipoInstanciaJulgadora.Câmara, ETipoInstanciaJulgadora.Plenário_do_CREA___MS }.Contains(TipoInstanciaJulgadoraValorID))
                AdicionarQuebraDeRegra("Só é permitido adicionar câmaras ou plenário na geração do processo de AI!");
        }

        public void VerificaSeEstaAtivoSendoPertencendoPrimeiraInstancia()
        {
            VerificaSeEstaComSituacao(ESituacao.ATIVO);
            if (!EhValido) return;

            if (Niveis.Any(n => n.ValorID == (int)ENivelInstanciaProcesso.Primeira_Instância)) return;

            AdicionarQuebraDeRegra($"A instância julgadora não pertence ao nível {ENivelInstanciaProcesso.Primeira_Instância.Descricao()}!");
        }

        public override string ToString()
        {
            return SiglaComDescricao;
        }
    }
}