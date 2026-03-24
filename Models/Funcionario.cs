using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Aula04Colecoes.Models.Enuns;



namespace Aula04Colecoes.Models
{
    public class Funcionario
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";
        public string Cpf { get; set; } = string.Empty;
        public DateTime DataAdmissao { get; set; }
        public decimal Salario { get; set; }
        public TipoFuncionarioEnum TipoFuncionario { get; set; }

        public void ReajustarSalario()
        {
            Salario = Salario + (Salario * 10 / 100);
        }

        public decimal CalcularDescontoVT(decimal percentual)
        {
            decimal desconto = Salario * percentual/100;
            return desconto;
        }




    }
}