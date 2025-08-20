namespace Domain.Logic.Entities.Processo.Administrativo
{
    using System.Linq;
    using ConstantTypes;
    using Documento;
    public partial class ProcessoAdministrativo
    {
        public int QuantidadeDeDocumentosPorVolume => 100;


        public int ObterProximaOrdemVolume()
        {
            return Volumes.Any() ? Volumes.Max(x => x.Ordem + 1) : 1;
        }

        public void VerificaSeNaoPossuiVolumeGerado()
        {
            if (Volumes.Any())
                AdicionarQuebraDeRegra($"O processo {NumeroProtocoloFormatado} já possui volume cadastrado!");
        }

        public void VerificaSePodeGerarVolumes()
        {
            VerificaSeNaoPossuiVolumeGerado();

            if (DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Count(d => d.ProcessoAdmVolumeID == null) < QuantidadeDeDocumentosPorVolume)
                AdicionarQuebraDeRegra($"O processo {NumeroProtocoloFormatado} não possui a quantidade de documentos para cadastrar um novo volume!");
        }

        public void GerarVolumes(int usuarioID)
        {
            VerificaSePodeGerarVolumes();

            if (!EhValido) return;

            var qtdItens = DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Count();
            var qtdPaginas = qtdItens > QuantidadeDeDocumentosPorVolume ? qtdItens / QuantidadeDeDocumentosPorVolume : 0;
            if (qtdItens % QuantidadeDeDocumentosPorVolume > 0) qtdPaginas++;

            for (int i = 0; i < qtdPaginas; i++)
            {
                var volume = new ProcessoAdmVolume(ObterProximaOrdemVolume(), usuarioID);

                AdicionarVolume(volume);

                if (!EhValido) return;

                var inicioPesquisa = i * QuantidadeDeDocumentosPorVolume;

                foreach (var documento in DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                    .OrderBy(x => x.DataCadastro).Skip(inicioPesquisa).Take(QuantidadeDeDocumentosPorVolume))
                {
                    volume.Documentos.Add(documento);
                }

            }
        }
        internal void AtribuirDocumentoEmVolume(int usuarioID)
        {
            var volume = Volumes.LastOrDefault();
            var documentos = DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).Where(x => x.ProcessoAdmVolumeID == null);

            if (volume == null || !documentos.Any()) return;

            foreach (var documento in documentos)
            {
                if (volume.CalcularSaldo(QuantidadeDeDocumentosPorVolume) <= 0)
                {
                    volume = new ProcessoAdmVolume(ObterProximaOrdemVolume(), usuarioID);

                    AdicionarVolume(volume);

                    if (!EhValido) return;
                }

                volume.Documentos.Add(documento);
            }
        }


        private void AdicionarVolume(ProcessoAdmVolume volume)
        {
            if (volume.EstadoValido())
                Volumes.Add(volume);
            else
                AdicionarQuebrasDeRegra(volume.ObterMensagens());

        }
    }
}
