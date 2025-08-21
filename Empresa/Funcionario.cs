using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empresa
{
    public class Funcionario
    {
        public string Nome; // Propriedade somente leitura, definida no construtor
        public int Idade; //  Propriedade somente leitura, definida no construtor

        public virtual double comissao() // Método virtual que pode ser sobrescrito por classes derivadas
        {
            return 5000; // Retorna o valor base da comissão
        }   
    }
}
