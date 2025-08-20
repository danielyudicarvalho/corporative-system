using Domain.Logic.Entities.Postagem;

namespace Domain.Logic.Entities.Cadastro.Postagem
{
    using Architecture;
    using Autenticacao;
    using Correios;
    using System;
    using System.Collections.Generic;
    using static System.DateTime;

    public class RelatorioPostagem : BaseEntity
    {
        public RelatorioPostagem() {}

        public RelatorioPostagem(DateTime dataPostagem,int convenioCorreiosID, int usuarioID)
        {
            DataPostagem = dataPostagem;
            ConvenioCorreiosID = convenioCorreiosID;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int RelatorioPostagemID { get; set; }
        public DateTime DataPostagem { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int ConvenioCorreiosID { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual ConvenioCorreios ConvenioCorreios { get; set; }

        public virtual ICollection<ControlePostagem> Postagens { get; set; } = new List<ControlePostagem>();

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public void EstadoValido(DateTime dataLimite)
        {
            if (ConvenioCorreiosID <= 0)
                AdicionarQuebraDeRegra("Convênio dos correios não informados!");

            if (DataPostagem == MinValue)
                AdicionarQuebraDeRegra("Informe a Data da Postagem!");
            else
            {
                if (DataPostagem < dataLimite.Date)
                    AdicionarQuebraDeRegra($"A Data da Postagem não pode ser menor que {dataLimite.ToShortDateString()}!");

                if (DataPostagem > Today)
                    AdicionarQuebraDeRegra($"A Data da Postagem não pode ser maior que {Today.ToShortDateString()}!");
            }

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");
        }
    }
}