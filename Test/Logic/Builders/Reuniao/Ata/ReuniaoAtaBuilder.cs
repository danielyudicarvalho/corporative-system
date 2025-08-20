namespace Test.Logic.Builders.Reuniao.Ata
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Reuniao.Ata;
    public class ReuniaoAtaBuilder
    {
        private int reuniaoAtaID;
        private int reuniaoID;
        private string titulo;
        private string texto;
        private ESituacaoReuniaoAta situacaoValorID;
        private int usuarioCadastroID;
        private DateTime dataCadastro;

        public static ReuniaoAtaBuilder CriarUmaNovaAta()
        {
            return new ReuniaoAtaBuilder();
        }

        public ReuniaoAtaBuilder ComReuniaoAtaID(int reuniaoAtaID)
        {
            this.reuniaoAtaID = reuniaoAtaID;
            return this;
        }

        public ReuniaoAtaBuilder ComrRuniaoID(int reuniaoID)
        {
            this.reuniaoID = reuniaoID;
            return this;
        }

        public ReuniaoAtaBuilder ComTitulo(string titulo)
        {
            this.titulo = titulo;
            return this;
        }

        public ReuniaoAtaBuilder ComTexto(string texto)
        {
            this.texto = texto;
            return this;
        }

        public ReuniaoAtaBuilder ComSituacaoValorID(ESituacaoReuniaoAta situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        public ReuniaoAtaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        public ReuniaoAtaBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        public ReuniaoAtaBuilder ComDataCadastro()
        {
            return ComDataCadastro(DateTime.Now);
        }

        public ReuniaoAta Criar()
        {
            return new ReuniaoAta
            {
                ReuniaoAtaID = reuniaoAtaID,
                ReuniaoID = reuniaoID,
                Titulo = titulo,
                Texto = texto,
                SituacaoValorID = situacaoValorID,
                UsuarioCadastroID = usuarioCadastroID,
                DataCadastro = dataCadastro
            };
        }
    }
}
