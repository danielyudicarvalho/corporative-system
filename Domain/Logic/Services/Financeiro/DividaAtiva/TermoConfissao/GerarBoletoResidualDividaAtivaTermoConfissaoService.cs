namespace Domain.Logic.Services.Financeiro.DividaAtiva.TermoConfissao
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes.Financeiro;
    using Entities.Autenticacao;
    using Entities.DividaAtiva.MemoriaCalculo;
    using Entities.DividaAtiva.TermoConfissao;
    using Entities.Financeiro;
    using Entities.Financeiro.Boleto;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Service.Modules.DividaAtiva;
    using Interfaces.Service.Modules.Financeiro.Boleto;
    using Interfaces.Service.Modules.Financeiro.DividaAtiva.TermoConfissao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;
    public partial class Gerar2ViaBoletoDividaAtivaTermoConfissaoService 
    {


        public DividaAtivaTermoConfissao GerarResidual(int dividaAtivaTermoConfissaoID, int mariorNumeroParcela, UsuarioLogado usuarioLogado)
        {
            throw new NotImplementedException();
        }
    }
}