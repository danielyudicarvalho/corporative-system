namespace Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema
{
    using System;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    public class ProfissionalSistemaAnalistaTecnicoBuilder
    {
        private int profissionalSistemaAnalistaTecnicoID;
        private int profissionalSistemaID;
        private ETipoAutorizacaoAnalistaTecnico tipoAutorizacaoValorID;
        private DateTime dataInicio;
        private DateTime? dataFinal;
        private int usuarioCadastroID;
        private DateTime dataCadastro;
        private DateTime? dataAtualizacao;
        private int? usuarioAtualizacaoID;

        public static ProfissionalSistemaAnalistaTecnicoBuilder CriarUmaNovaProfissionalSistemaAnalistaTecnicoBuilder()
        {
            return new ProfissionalSistemaAnalistaTecnicoBuilder();
        }

        public ProfissionalSistemaAnalistaTecnicoBuilder ComProfissionalSistemaAnalistaTecnicoID(int profissionalSistemaAnalistaTecnicoID)
        {
            this.profissionalSistemaAnalistaTecnicoID = profissionalSistemaAnalistaTecnicoID;
            return this;
        }

        public ProfissionalSistemaAnalistaTecnicoBuilder ComProfissionalSistemaID(int profissionalSistemaID)
        {
            this.profissionalSistemaID = profissionalSistemaID;
            return this;
        }

        public ProfissionalSistemaAnalistaTecnicoBuilder ComTipoAutorizacaoValorID(ETipoAutorizacaoAnalistaTecnico tipoAutorizacaoValorID)
        {
            this.tipoAutorizacaoValorID = tipoAutorizacaoValorID;
            return this;
        }
        public ProfissionalSistemaAnalistaTecnicoBuilder ComDataInicio(DateTime dataInicio)
        {
            this.dataInicio = dataInicio;
            return this;
        }

        public ProfissionalSistemaAnalistaTecnicoBuilder ComDataFinal(DateTime dataFinal)
        {
            this.dataFinal = dataFinal;
            return this;
        }


        public ProfissionalSistemaAnalistaTecnicoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        public ProfissionalSistemaAnalistaTecnicoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        public ProfissionalSistemaAnalistaTecnicoBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            this.usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        public ProfissionalSistemaAnalistaTecnicoBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            this.dataAtualizacao = dataAtualizacao;
            return this;
        }

        public ProfissionalSistemaAnalistaTecnico Criar()
        {
            return new ProfissionalSistemaAnalistaTecnico
            {
                ProfissionalSistemaAnalistaTecnicoID =  profissionalSistemaAnalistaTecnicoID,
                ProfissionalSistemaID = profissionalSistemaID,
                TipoAutorizacaoValorID = tipoAutorizacaoValorID,
                DataInicio = dataInicio,
                DataFinal = dataFinal,
                UsuarioCadastroID = usuarioCadastroID,
                DataCadastro = dataCadastro,
                UsuarioAtualizacaoID = usuarioAtualizacaoID,
                DataAtualizacao = dataAtualizacao
            };
        }
    }
}
