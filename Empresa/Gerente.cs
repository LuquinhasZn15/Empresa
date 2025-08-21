using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empresa
{
    public class Gerente : Funcionario // Indica herança da classe funcionario
    {
        public override double comissao() // Sobrescrevendo o método comissao da classe Funcionario
        {
            return base.comissao() * 0.05; // Retorna 5% do valor da comissão base
        }
    }
    

    }

