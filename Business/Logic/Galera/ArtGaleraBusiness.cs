namespace Business.Logic.Galera
{
    using Architecture;
    using Commons.Util;
    using DepartamentoAssessoriaTecnica.Processo;
    using Domain.Logic.ConstantTypes.Galera;
    using Domain.Logic.Entities.Galera;
    using LinqKit;
    using Repository.Logic.Modules.Galera;
    using Repository.Logic.Modules.IGalera;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using static System.DateTime;

    public class ArtGaleraBusiness : BaseBusiness<ArtSistemaLegado>, IDisposable
    {
        private readonly IArtGaleraRepository _repository;

        private ArtWebGaleraBusiness _artWebGaleraBusiness;
        private ArtWebGaleraBusiness artWebGaleraBusiness => _artWebGaleraBusiness ?? (_artWebGaleraBusiness = new ArtWebGaleraBusiness());

        public ArtGaleraBusiness()
        {
            _repository = new ArtGaleraRepository();
        }

        public bool ExisteArtEmAberto(string cpfCnpj)
        {
            return _repository.Existe(x => x.SituacaoAtual != (byte)ESituacaoArtGalera.BAIXADA && x.SituacaoAtual != (byte)ESituacaoArtGalera.CANCELADA && x.SituacaoAtual != (byte)ESituacaoArtGalera.INVALIDA && x.Profissional.CPF.Equals(cpfCnpj));
        }

        public bool ExisteArtEmAbertoEmpresaContratada(string cpfCnpj, List<string> cpfProfissionaisExcecao = null)
        {
            return _repository.Existe(x => x.SituacaoAtual != (byte)ESituacaoArtGalera.BAIXADA && x.SituacaoAtual != (byte)ESituacaoArtGalera.CANCELADA && x.CpfCnpjContratante.Equals(cpfCnpj)
                && (cpfProfissionaisExcecao == null || cpfProfissionaisExcecao.All(y => y != x.Profissional.CPF)));
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        public ArtSistemaLegado Obter(int id)
        {
            var art = _repository.Obter(x => x.ArtID == id);
            if (art != null) CarregaObjetosArt(art);

            return art;
        }

        public ArtSistemaLegado ObterPorNumero(string numeroArt, string cpfProfissional)
        {
            var art = _repository.Obter(x => x.NumeroArt == numeroArt && x.Profissional.CPF == cpfProfissional);
            if (art != null) CarregaObjetosArt(art);

            return art;
        }

        public ArtSistemaLegado ObterPorNumeroCnpjContratada(string numeroArt, string cnpj)
        {
            var art = _repository.Obter(x => x.NumeroArt == numeroArt && x.EmpresaContratada.CNPJ == cnpj);
            if (art != null) CarregaObjetosArt(art);

            return art;
        }

        public ArtSistemaLegado ObterArtValidaPorNumero(string numeroArt, string cpfProfissional)
        {
            var art = _repository.Obter(x => x.NumeroArt == numeroArt && x.Profissional.CPF == cpfProfissional && x.SituacaoAtual == (byte)ESituacaoArtGalera.VÁLIDA);
            if (art != null) CarregaObjetosArt(art);

            return art;
        }

        public ArtSistemaLegado ObterArtBaixadaPorNumero(string numeroArt, string cpfProfissional)
        {
            var art = _repository.Obter(x => x.NumeroArt == numeroArt && x.Profissional.CPF == cpfProfissional && x.SituacaoAtual == (byte)ESituacaoArtGalera.BAIXADA);
            if (art != null) CarregaObjetosArt(art);

            return art;
        }

        public List<ArtSistemaLegado> ObterTodosCargoFuncaoNaoBaixadas(string cpfCnpjContratante, string cpfCnpjProfissional)
        {
            Expression<Func<ArtSistemaLegado, bool>> pesquisa = c => true;
            pesquisa = pesquisa.And(a => a.TipoArt == ETipoArtGalera.CARGO_FUNÇÃO && a.SituacaoAtual == (byte)ESituacaoArtGalera.VÁLIDA && a.CpfCnpjContratante == cpfCnpjContratante && a.DataBaixa == MinValue && a.Profissional != null && a.Profissional.CPF == cpfCnpjProfissional);

            var lista = _repository.ObterSomenteComPredicado(pesquisa).ToList();
            CarregaObjetosArt(lista);
            return lista;
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        public void BaixarArtGalera()
        {
            var processoBusiness = new ProcessoBusiness();

            var processosArtLegado = processoBusiness.ObterProcessosBaixaArtLegado().ToList();
            if (!processosArtLegado.Any())
            {
                AdicionarMensagem("Não foi encontrada nenhuma ART do Legado a ser baixada.", ETipoMensagem.AVISO);
                return;
            }

            var totalAtrBaixadas = 0;
            var totalNaoBaixadas = 0;
            var total = 0;
            var naoBaixadas = string.Empty;

            foreach (var processoPessoaFisica in processosArtLegado)
            {
                var cpf = processoPessoaFisica.Solicitacao.Pessoa.CpfCnpj;
                var protocolo = processoPessoaFisica.Solicitacao.Protocolo.NumeroProtocolo;

                foreach (var votacao in processoPessoaFisica.VotacoesProcesso.Where(x => x.NumeroArt != null && !x.ArtID.HasValue && !x.ExecutouBaixaLegado))
                {
                    var arts = _repository.ObterArtsPorNumeroPorCpfProfissional(votacao.NumeroArt, cpf);
                    if (!arts.Any() || arts.All(a => !a.EstaValida))
                    {
                        votacao.ExecutouBaixaLegado = true;
                        continue;
                    }

                    foreach (var artBaixa in arts.Where(a => a.EstaValida))
                    {
                        artBaixa.Baixar();
                        if (_repository.Atualizar(artBaixa))
                        {
                            votacao.ExecutouBaixaLegado = true;
                            totalAtrBaixadas++;
                        }
                        else
                        {
                            votacao.ExecutouBaixaLegado = false;
                            totalNaoBaixadas++;
                            naoBaixadas += "Protocolo: " + protocolo + " - ART numero: " + votacao.NumeroArt + ", ";
                        }

                        total++;
                    }
                }
            }

            processoBusiness.AtualizarProcessosBaixaArtLegado(processosArtLegado);
            AdicionarMensagemDeSucesso($"De um total de {total} ARTs, {totalAtrBaixadas} foram baixadas!");

            if (totalNaoBaixadas > 0)
            {
                naoBaixadas = naoBaixadas.Remove(naoBaixadas.Length - 2);
                naoBaixadas += ".";
                AdicionarMensagem("Não foram baixadas as ARTs: " + naoBaixadas, ETipoMensagem.ERRO);
            }
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        private void CarregaObjetosArt(ArtSistemaLegado art)
        {
            if (art.Sistema.ToLower() == "w") art.ArtWeb = artWebGaleraBusiness.ObterPorNumero(art.NumeroArt);
        }
        private void CarregaObjetosArt(List<ArtSistemaLegado> arts)
        {
            arts.ForEach(art => CarregaObjetosArt(art));
        }
    }
}