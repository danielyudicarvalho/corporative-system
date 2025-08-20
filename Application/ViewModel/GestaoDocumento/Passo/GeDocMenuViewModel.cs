namespace Application.ViewModel.GestaoDocumento.Passo
{
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class GeDocMenuViewModel
    {
        public Guid Codigo { get; set; }
        public List<EAcaoGeDoc> PassosJaCadastrados { get; set; } = new List<EAcaoGeDoc>();
        public EPassoGeDoc PassoAtual { get; set; }

        public bool LiberarMenu(EPassoGeDoc item)
        {
            switch (item)
            {
                case EPassoGeDoc.Passo_1________Dados_Documento:
                    return true;
                case EPassoGeDoc.Passo_2________Nível_Acesso:
                    return PassosJaCadastrados.Any(p => p == EAcaoGeDoc.Passo_1________Dados_Documento);
                case EPassoGeDoc.Passo_3________Palavra_Chave:
                    return PassosJaCadastrados.Any(p => p == EAcaoGeDoc.Passo_2________Nível_Acesso);
            }

            return false;
        }
    }
}