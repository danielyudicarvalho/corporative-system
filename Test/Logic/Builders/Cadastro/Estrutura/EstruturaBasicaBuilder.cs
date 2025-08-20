namespace Test.Logic.Builders.Cadastro.Estrutura
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Cadastro.Calendario;
    using Domain.Logic.Entities.Cadastro.Estrutura;
    using System;
    using System.Collections.Generic;

    public class EstruturaBasicaBuilder
    {

        private int estruturaBasicaID;
        private int areaID;
        private int calendarioID;
        private ESituacaoEstruturaBasica situacaoValorID;
        private int usuarioCadastroID;
        private DateTime dataCadastro;
        private Area area;
        private Calendario calendario;
        private IList<EstruturaBasicaPessoa> pessoas = new List<EstruturaBasicaPessoa>();

        public static EstruturaBasicaBuilder CriarUmaNovaEstruturaBasica()
        {
            return new EstruturaBasicaBuilder();
        }

        public EstruturaBasicaBuilder ComEstruturaBasicaID(int estruturaBasicaID)
        {
            this.estruturaBasicaID = estruturaBasicaID;
            return this;
        }

        public EstruturaBasicaBuilder ComAreaID(int areaID)
        {
            this.areaID = areaID;
            return this;
        }
        public EstruturaBasicaBuilder ComArea(Area area)
        {
            this.area = area;
            areaID = area.AreaID;
            return this;
        }

        public EstruturaBasicaBuilder ComCalendarioID(int calendarioID)
        {
            this.calendarioID = calendarioID;
            return this;
        }

        public EstruturaBasicaBuilder ComCalendario(Calendario calendario)
        {
            this.calendario = calendario;
            calendarioID = calendario.CalendarioID;
            return this;
        }

        public EstruturaBasicaBuilder ComSituacaoValorID(ESituacaoEstruturaBasica situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }


        public EstruturaBasicaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        public EstruturaBasicaBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        public EstruturaBasicaBuilder AdicionarPessoa(EstruturaBasicaPessoa pessoa)
        {
            pessoas.Add(pessoa);
            return this;
        }

        public EstruturaBasica Criar()
        {
            return new EstruturaBasica
            {
                AreaID = areaID,
                CalendarioID = calendarioID,
                SituacaoValorID = situacaoValorID,
                UsuarioCadastroID = usuarioCadastroID,
                DataCadastro = dataCadastro,
                Area = area,
                Calendario = calendario,
                Integrantes = pessoas
            };
        }
    }
}