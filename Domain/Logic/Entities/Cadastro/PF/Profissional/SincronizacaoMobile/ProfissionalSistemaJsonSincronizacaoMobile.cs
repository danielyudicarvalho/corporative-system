namespace Domain.Logic.Entities.Cadastro.PF.Profissional.SincronizacaoMobile
{
    using ConstantTypes;
    using Newtonsoft.Json;
    using System;
    using static System.DateTime;

    public class ProfissionalSistemaJsonSincronizacaoMobile
    {
        public ProfissionalSistemaJsonSincronizacaoMobile() { }

        public ProfissionalSistemaJsonSincronizacaoMobile(ProfissionalSistema profissionalSistema)
        {
            ProfissionalSistemaID = profissionalSistema.PessoaID;
            Cpf = profissionalSistema.Cpf;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoProfissionalSistemaJsonSincronizacaoMobile.ATIVO;
            DataAtualizacao = profissionalSistema.DataAtualizacaoProfissional;

            Json = JsonConvert.SerializeObject(new ProfissionalSistemaSincronizacaoMobile(profissionalSistema));
        }

        public int ProfissionalSistemaJsonSincronizacaoMobileID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public string Cpf { get; set; }
        public string Json { get; set; }
        public DateTime DataCadastro { get; set; }
        public ESituacaoProfissionalSistemaJsonSincronizacaoMobile SituacaoValorID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        internal void Cancelar()
        {
            SituacaoValorID = ESituacaoProfissionalSistemaJsonSincronizacaoMobile.CANCELADO;
            DataAtualizacao = Now;
        }
    }
}