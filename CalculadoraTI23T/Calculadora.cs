using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculadoraTI23T
{
    internal class ModelCalculadora
    {
        //1 Variáveis = GLOBALMENTE = Código inteiro enxerga elas
        private double num1;//Encapsular a variável
        private double num2;
        private double resultado;

        //Método que instancia as variáveis = dá valor inicial as variáveis
        //2 Método construtor

        public ModelCalculadora()
        {
            this.num1 = 0;
            this.num2 = 0;
            this.resultado = 0;
        }//fim do construtor

        public ModelCalculadora(double num1, double num2)
        {
            this.num1 = num1;
            this.num2 = num2;
            this.resultado = resultado;
        }//fim do construtor com parâmetros 

        public double getNum1()
        {
            return this.num1;
        }//fim do método get

        public double getNum2()
        {
            return this.num2;
        }//fim de método get

        public double getResultado()
        {
            return this.resultado;
        }//fim do método get

        //4 Métodos set - Modificadores

        public void setNum1(double num1)
        {
            this.num1 = num1;
        }//fim do método set

        public void setNum2(double num2)
        {
            this.num2 = num2;
        }//fim do método set

        public void setResultado(double resultado)
        {
            this.resultado = resultado;
        }//fim do método set

        //Operações aritméticas

        public double somar()
        {
            this.setResultado(this.getNum1() + this.getNum2()); //Alterando o resultado
            return this.getResultado();//Mostando o resultado
        }//Fim do método

        public double subtrair()
        {
            this.setResultado(this.getNum1() - this.getNum2());//Alterando o resultado
            return this.getResultado();//Mostrando o resultado
        }//fim do método

        public double multiplicar()
        {
            this.setResultado(this.getNum1() * this.getNum2());//Alterando o resultado
            return this.getResultado();//Mostrando o resultado
        }//fim do método

        public double dividir()
        {
            if (this.getNum22() == 0)
            {
                return -1;//flag = Porque ele vai indicar que não da para dividir por zero
            }
            else
            {
                this.setResultado(this.getNum1() / this.getNum2());//Alterando o resultado
                return this.getResultado();//Mostrando o resultado
            }
        }//fim do método
    }//fim da classe Model
}//fim do projetoCalcualdoraTI23T
