namespace Domain.Logic.Entities.Atendimento
{
    using ConstantTypes;
    using DepartamentoAssessoriaTecnica;
    using System.Collections.Generic;
    using System.Linq;

    public class ProcessoPessoaFisica : Processo
    {
        public ProcessoPessoaFisica() { }

        public ProcessoPessoaFisica(Solicitacao solicitacao, string rnp, int usuarioID) : base(usuarioID)
        {
            ProcessoID = solicitacao.SolicitacaoID;
            RegistroNacionalProfissional = rnp;
            solicitacao.Arts.Select(item => new ArtProcessoPessoaFisica(item, usuarioID)).ToList().ForEach(art => Arts.Add(art));
            solicitacao.RegistrosAtivos.Select(item => new TituloProcessoPessoaFisica(item, usuarioID)).ToList().ForEach(titulo => Titulos.Add(titulo));
            solicitacao.ResponsabilidadesTecnicasExclusaoAtivas.Select(item => new ProcessoPFExclusaoResponsabilidade(item, usuarioID)).ToList().ForEach(resp => ResponsabilidadesTecnicasExclusao.Add(resp));
        }

        public string RegistroNacionalProfissional { get; set; }
        public bool EhSecai { get; set; }

        public virtual ICollection<TituloProcessoPessoaFisica> Titulos { get; set; } = new List<TituloProcessoPessoaFisica>();
        public virtual ICollection<ArtProcessoPessoaFisica> Arts { get; set; } = new List<ArtProcessoPessoaFisica>();
        public virtual ICollection<ProcessoPFExclusaoResponsabilidade> ResponsabilidadesTecnicasExclusao { get; set; } = new List<ProcessoPFExclusaoResponsabilidade>();

        public IEnumerable<TituloProcessoPessoaFisica> TitulosAtivos => Titulos.Where(x => x.SituacaoValorID == ESituacaoTituloProcessoPessoaFisica.ATIVO);
        public IEnumerable<ArtProcessoPessoaFisica> ArtsValidas => Arts.Where(x => x.SituacaoValorID == ESituacaoArtProcessoPessoaFisica.ATIVA && (x.Art == null || !new[] { ESituacaoART.CANCELADA, ESituacaoART.SUBSTITUÍDA, ESituacaoART.NULA }.Contains(x.Art.SituacaoValorID)));
        public IEnumerable<ProcessoPFExclusaoResponsabilidade> ResponsabilidadesTecnicasExclusaoAtivas => ResponsabilidadesTecnicasExclusao.Where(x => x.SituacaoValorID == ESituacaoProcessoPFExclusaoResponsabilidade.ATIVO);

        public List<ArtProcessoPessoaFisica> ObterArtsParaGerarCertidao()
        {
            return ArtsValidas.Where(x => x.ArtID.HasValue && AreasResponsaveisAtivas.Any(ar => ar.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado
                && h.Relato.SituacaoRelatoValorID == ESituacaoRelato.DEFERIDO
                && h.HistoricoRelatoID == ar.Historico.Last(hr => hr.SituacaoValorID == ESituacaoHistoricoRelato.Relatado).HistoricoRelatoID
                && h.Relato.RelatoPessoaFisica.Itens.Any(rpi => rpi.NumeroArt == x.Art.Numero && (!rpi.SituacaoValorID.HasValue || rpi.SituacaoValorID == ESituacaoRelatoPessoaFisicaItem.DEFERIR))))).ToList();
        }
    }
}