namespace Test.Logic.Builders.Cadastro.Estrutura
{
    using System;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Cadastro.Estrutura;
    public class EstruturaBasicaPessoaBuilder
    {

        private int estruturaBasicaPessoaID;
        private int estruturaBasicaID;
        private int pessoaAreaID;
        private ESituacaoEstruturaBasicaPessoa situacaoValorID;
        private int? estruturaBasicaPessoaEfetivaID;
        private string numeroDecisao;
        private int usuarioCadastroID;
        private DateTime dataCadastro;
        private int? usuarioAtualizacaoID;
        private DateTime? dataAtualizacao;
        private EstruturaBasica estruturaBasica;
        private PessoaArea pessoaArea;
        private EstruturaBasicaPessoa efetivo;
        private readonly IList<EstruturaBasicaPessoa> suplentes = new List<EstruturaBasicaPessoa>();
        
        public static EstruturaBasicaPessoaBuilder CriarUmNovoIntegrante()
        {
            return new EstruturaBasicaPessoaBuilder();
        }

        public EstruturaBasicaPessoaBuilder ComEstruturaBasicaPessoaID(int estruturaBasicaPessoaID)
        {
            this.estruturaBasicaPessoaID = estruturaBasicaPessoaID;
            return this;
        }

        public EstruturaBasicaPessoaBuilder ComEstruturaBasicaID(int estruturaBasicaID)
        {
            this.estruturaBasicaID = estruturaBasicaID;
            return this;
        }

        public EstruturaBasicaPessoaBuilder ComPessoaAreaID(int pessoaAreaID)
        {
            this.pessoaAreaID = pessoaAreaID;
            return this;
        }

        public EstruturaBasicaPessoaBuilder ComSituacaoValorID(ESituacaoEstruturaBasicaPessoa situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        public EstruturaBasicaPessoaBuilder ComEstruturaBasicaPessoaEfetivaID(int estruturaBasicaPessoaEfetivaID)
        {
            this.estruturaBasicaPessoaEfetivaID = estruturaBasicaPessoaEfetivaID;
            return this;
        }

        public EstruturaBasicaPessoaBuilder ComNumeroDecisao(string numeroDecisao)
        {
            this.numeroDecisao = numeroDecisao;
            return this;
        }

        public EstruturaBasicaPessoaBuilder ComPessoaArea(EstruturaBasicaPessoa efetivo)
        {
            this.efetivo = efetivo;
            estruturaBasicaPessoaEfetivaID = efetivo.EstruturaBasicaPessoaID;
            return this;
        }



        public EstruturaBasicaPessoaBuilder ComPessoaArea(PessoaArea pessoaArea)
        {
            this.pessoaArea = pessoaArea;
            pessoaAreaID = pessoaArea.PessoaAreaID;
            return this;
        }

        public EstruturaBasicaPessoaBuilder ComEstruturaBasica(EstruturaBasica estruturaBasica)
        {
            this.estruturaBasica = estruturaBasica;
            estruturaBasicaID = estruturaBasica.EstruturaBasicaID;
            return this;
        }

        public EstruturaBasicaPessoaBuilder AdicionarSuplente(EstruturaBasicaPessoa suplente)
        {
            suplentes.Add(suplente);
            return this;
        }
        public EstruturaBasicaPessoa Criar()
        {
            return new EstruturaBasicaPessoa
            {
                EstruturaBasicaPessoaID = estruturaBasicaPessoaID,
                EstruturaBasicaID = estruturaBasicaID,
                PessoaAreaID = pessoaAreaID,
                SituacaoValorID = situacaoValorID,
                EstruturaBasicaPessoaEfetivaID = estruturaBasicaPessoaEfetivaID,
                NumeroDecisao = numeroDecisao,
                UsuarioCadastroID = usuarioCadastroID,
                DataCadastro = dataCadastro,
                UsuarioAtualizacaoID = usuarioAtualizacaoID,
                DataAtualizacao = dataAtualizacao,
                EstruturaBasica = estruturaBasica,
                PessoaArea = pessoaArea,
                Efetivo = efetivo,
                Suplentes = suplentes
            };
        }
    }
}
