using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empresa
{
    public class Vendedores : Funcionario
    { 
        public override double comissao() // Sobrescrevendo o método comissao da classe Funcionario
        {
            return base.comissao() * 0.10; // Retorna 10% do valor da comissão base
        }

    }
}
