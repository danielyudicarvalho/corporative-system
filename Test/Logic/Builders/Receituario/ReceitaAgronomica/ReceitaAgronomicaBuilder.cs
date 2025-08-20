namespace Test.Logic.Builders.Receituario.ReceitaAgronomica
{
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using System;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Receituario;
    using Domain.Logic.Entities.Art;

    internal class ReceitaAgronomicaBuilder
    {
        private int profissionalID;
        private int receitaAgronomicaID;
        private DateTime dataCadastro;
        private ESituacaoReceituario situacaoValorID;
        private int? usuarioAtualizacaoID;
        private DateTime? dataAtualizacao;
        private string numeroReceita;
        private string numeroReceitaExterno;
        private DateTime dataEmissao;
        private int? localDescarteEmbalagemID;
        private int? culturaIDIAGRO;
        private string culturaDescricao;
        private bool excluido;
        private DateTime? dataExclusao;
        private string motivoCancelamento;
        private DateTime? dataCancelamento;
        private int? usuarioCancelamentoID;
        private int? receitaAgroExternaID;
        private ReceitaAgronomicaProdutor produtor;
        private ProfissionalSistema profissional;
        private Art art;
        private int? artID;

        private readonly List<ReceitaAgronomicaRecomendacaoTecnica> recomendacoes = new List<ReceitaAgronomicaRecomendacaoTecnica>();

        internal static ReceitaAgronomicaBuilder CriarUmaNovaReceitaAgronomica()
        {
            return new ReceitaAgronomicaBuilder();
        }

        internal ReceitaAgronomicaBuilder ComProfissionalID(int profissionalID)
        {
            this.profissionalID = profissionalID;
            return this;
        }

        internal ReceitaAgronomicaBuilder ComProfissionalSistema(ProfissionalSistema profissional)
        {
            this.profissional = profissional;
            profissionalID = profissional.PessoaID;
            return this;
        }

        internal ReceitaAgronomicaBuilder ComCulturaIDIAGRO(int culturaIDIAGRO)
        {
            this.culturaIDIAGRO = culturaIDIAGRO;
            return this;
        }

        internal ReceitaAgronomicaBuilder ComCulturaDescricao(string culturaDescricao)
        {
            this.culturaDescricao = culturaDescricao;
            return this;
        }

        internal ReceitaAgronomicaBuilder ComReceitaAgronomicaProdutor(ReceitaAgronomicaProdutor produtor)
        {
            this.produtor = produtor;
            return this;
        }

        internal ReceitaAgronomicaBuilder ComReceitaAgronomicaID(int receitaAgronomicaID)
        {
            this.receitaAgronomicaID = receitaAgronomicaID;
            return this;
        }

        internal ReceitaAgronomicaBuilder ComLocalDescarteEmbalagemID(int localDescarteEmbalagemID)
        {
            this.localDescarteEmbalagemID = localDescarteEmbalagemID;
            return this;
        }

        internal ReceitaAgronomicaBuilder ComSituacao(ESituacaoReceituario situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        internal ReceitaAgronomicaBuilder ComMotivoCancelamento(string motivoCancelamento)
        {
            this.motivoCancelamento = motivoCancelamento;
            return this;
        }

        internal ReceitaAgronomicaBuilder ComDataCancelamento(DateTime dataCancelamento)
        {
            this.dataCancelamento = dataCancelamento;
            return this;
        }

        internal ReceitaAgronomicaBuilder ComReceitaAgroExternaID(int receitaAgroExternaID)
        {
            this.receitaAgroExternaID = receitaAgroExternaID;
            return this;
        }

        internal ReceitaAgronomicaBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            this.dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal ReceitaAgronomicaBuilder ComUsuarioCancelamentoID(int usuarioCancelamentoID)
        {
            this.usuarioCancelamentoID = usuarioCancelamentoID;
            return this;
        }

        internal ReceitaAgronomicaBuilder ComArtID(int artID)
        {
            this.artID = artID;
            return this;
        }

        internal ReceitaAgronomicaBuilder ComArt(Art art)
        {
            this.art = art;
            artID = art.ArtID;
            return this;
        }

        internal ReceitaAgronomicaBuilder ComDataEmissao(DateTime dataEmissao)
        {
            this.dataEmissao = dataEmissao;
            return this;
        }

        internal ReceitaAgronomicaBuilder ComNumeroReceitaExterno(string numeroReceitaExterno)
        {
            this.numeroReceitaExterno = numeroReceitaExterno;
            return this;
        }

        internal ReceitaAgronomicaBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        internal ReceitaAgronomicaBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            this.usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal ReceitaAgronomicaBuilder ComNumeroReceita(string numeroReceita)
        {
            this.numeroReceita = numeroReceita;
            return this;
        }

        internal ReceitaAgronomicaBuilder SendoExcluido()
        {
            excluido = true;
            return this;
        }

        internal ReceitaAgronomicaBuilder ComDataExclusao(DateTime dataExclusao)
        {
            this.dataExclusao = dataExclusao;
            return this;
        }

        internal ReceitaAgronomicaBuilder AdicionarRecomendacao(ReceitaAgronomicaRecomendacaoTecnica recomendacao)
        {
            recomendacoes.Add(recomendacao);
            return this;
        }

        internal ReceitaAgronomica Criar()
        {
            return new ReceitaAgronomica
            {
                ReceitaAgronomicaID = receitaAgronomicaID,
                ProfissionalID = profissionalID,
                ProfissionalSistema = profissional,
                SituacaoValorID = situacaoValorID,
                DataCadastro = dataCadastro,
                MotivoCancelamento = motivoCancelamento,
                DataCancelamento = dataCancelamento,
                UsuarioAtualizacaoID = usuarioAtualizacaoID,
                DataAtualizacao = dataAtualizacao,
                Excluido = excluido,
                NumeroReceita = numeroReceita,
                NumeroReceitaExterno = numeroReceitaExterno,
                DataEmissao = dataEmissao,
                LocalDescarteEmbalagemID = localDescarteEmbalagemID,
                CulturaIDIAGRO = culturaIDIAGRO,
                CulturaDescricao = culturaDescricao,
                ReceitaAgroExternaID = receitaAgroExternaID,
                ReceitaAgronomicaProdutor = produtor,
                RecomendacoesTecnicas = recomendacoes,
                Art = art,
                ArtID = artID,
                UsuarioCancelamentoID = usuarioCancelamentoID,
                DataExclusao = dataExclusao
            };
        }
    }
}