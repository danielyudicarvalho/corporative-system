using Core.Logic.Autenticacao;
using Core.Logic.Cadastro;
using Core.Logic.ConstantTypes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Logic.Financeiro
{
    [Serializable]
    public class SolicitacaoBaixaAnuidade
    {
        public SolicitacaoBaixaAnuidade()
        {
            Anexos = new List<Anexo>();
        }

        public int SolicitacaoBaixaAnuidadeID { get; set; }

        public virtual SolicitacaoBaixaAnuidadeQuestionario Questionario { get; set; }

        public int ProfissionalSistemaPessoaID { get; set; }
        public virtual ProfissionalSistema ProfissionalSistemaPessoa { get; set; }

        public bool EhRenegociacao { get; set; }

        public ESituacaoSolicitacaoBaixaAnuidade SituacaoValorID { get; set; }

        public long? ProtocoloID { get; set; }
        public virtual Protocolo Protocolo { get; set; }

        public string Justificativa { get; set; }

        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<SolicitacaoBaixaAnuidadeAno> Anos { get; set; }
        public virtual ICollection<Titulo> Titulos { get; set; }

        public virtual ICollection<SolicitacaoBaixaAnuidade> SolicitacoesOrigem { get; set; }
        public virtual ICollection<SolicitacaoBaixaAnuidade> SolicitacoesDestino { get; set; }

        public List<Anexo> Anexos { get; set; }

        public bool PrecisaInformarRestoParcelamento
        {
            get
            {
                if (SituacaoValorID != ESituacaoSolicitacaoBaixaAnuidade.DEFERIDO)
                    return false;

                if (SolicitacoesDestino != null)
                {
                    // se ja tem uma outra soliciacao vinculada não precisa liberar pra 
                    if (SolicitacoesDestino.Any(d => d.SituacaoValorID != ESituacaoSolicitacaoBaixaAnuidade.INDEFERIDO &&
                                                     d.SituacaoValorID != ESituacaoSolicitacaoBaixaAnuidade.EXCLUÍDO))
                        return false;
                }

                if (Titulos == null || !Titulos.Any())
                    return false;

                if (!Anos.Any(a => a.TotalParcelas > 1))
                    return false;

                foreach (var t in Titulos.Where(x => x.SituacaoValorID == ESituacaoTitulo.ATIVO))
                {
                    var totalGuiasPagas = t.Guias.Count(g => g.SituacaoValorID == ESituacaoGuia.ATIVO && g.SaldoGuia <= 0);
                    if (t.TotalParcelas != totalGuiasPagas)
                        return true;
                }

                return false;
            }
        }
    }
}