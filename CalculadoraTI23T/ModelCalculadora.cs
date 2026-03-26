using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculadoraTI23T
{
    class ModelCalculadora
    {
        //1º Variáveis = GLOBALMENTE = Código inteiro enxerga elas
        private double num1;//Encapsular a variável
        private double num2;
        private double num;
        private double idade;
        private double resultado;
        private List<int> numeros;

        //Método que instancia as variáveis = dá valores iniciais
        //2º Método construtor
        public ModelCalculadora()
        {
            this.num1      = 0;
            this.num2      = 0;
            this.num       = 0;
            this.idade     = 0;
            this.resultado = 0;
            this.numeros = new List<int>();
        }//fim do construtor

        public ModelCalculadora(double num1, double num2)
        {
            this.num1 = num1;
            this.num2 = num2;
        }//fim do construtor com parâmetros

        //3º Método GET - Consulta
        public double getNum1()
        {
            return this.num1;
        }//fim do método get

        public double getNum2()
        {
            return this.num2;
        }//fim do get

        public double getNum()
        {
            return this.num;
        }

        public double getIdade()
        {
            return this.idade;
        }

        public double getResultado()
        {
            return this.resultado;

        }//fim do get

        public List<int> getMaiores()
        {
            return this.numeros
                .OrderByDescending(x => x)
                .Take(10)
                .ToList();
        }

        //4º Métodos set - Modificadores
        public void setNum1(double num1)
        {
            this.num1 = num1;
        }//fim do set

        public void setNum2(double num2)
        {
            this.num2 = num2;
        }//fim do set

        public void setNum(double num)
        {
            this.num = num;
        }

        public void setIdade(double idade)
        {
            this.idade = idade;
        }

        public void setResultado(double resultado)
        {
            this.resultado = resultado;
        }//fim do set

        public void adicionarNumero(int num)
        {
            if (this.numeros.Count < 10)
            {
                this.numeros.Add(num);
            }
            else
            {
                int menor = this.numeros.Min();

                if (num > menor)
                {
                    this.numeros.Remove(menor);
                    this.numeros.Add(num);
                }
            }
        }

        public string mostrarTop10()
        {
            var ordenados = this.numeros
                .OrderByDescending(x => x);

            string msg = "Top 10 números:\n";

            foreach (var n in ordenados)
            {
                msg += n + "\n";
            }

            return msg;
        }

        //Operações aritméticas
        public double somar()
        {
            this.setResultado(this.getNum1() + this.getNum2());//Alterando a resultado
            return this.getResultado();//Mostrando o resultado
        }//fim do método

        public double subtrair()
        {
            this.setResultado(this.getNum1() - this.getNum2());
            return this.getResultado();
        }//fim do subtrair

        public double multiplicar()
        {
            this.setResultado(this.getNum1() * this.getNum2());
            return this.getResultado();
        }//fim do multiplicar

        public double dividir()
        {
            if (this.getNum2() == 0)
            {
                return -1;//Flag = Porque ele vai indicar que não da para dividir por zero
            }
            else
            {
                this.setResultado(this.getNum1() / this.getNum2());
                return this.getResultado();
            }
        }//fim do dividir

        //Potencia
        public double potencia()
        {
            this.setResultado(Math.Pow(this.getNum1(), this.getNum2()));
            return this.getResultado();
        }//fim do metodo

        //Raiz
        public double raizPrimeiroNumero()
        {
            this.setResultado(Math.Sqrt(this.getNum1()));
            return this.getResultado();
        }//fim do primerio numero

        public double raizSegundoNumero()
        {
            this.setResultado(Math.Sqrt(this.getNum2()));
            return this.getResultado();
        }//fim do segundo numero

        public string tabuada(int num)
        {
            string msg = "";
            int i = 0;
            for (i = 0; i <= 10; i++)
            {
                msg += "\n" + num + " * " + i + " = " + (num * i);
            }//fim do for
            return msg;
        }//fim do método

        public string bissexto(int ano)
        {
            if(ano % 4 == 0)
            {
                return $"{ano} é bissexto";//Interpolação 
            }
            else
            {
                return $"{ano} NÃO é bissextos";
            }
        }

        //Exercicio 14
        public string definirMaiorMenor()
        {
            int num = 0;
            int maior = 0;
            int menor = 0;
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine((i + 1) + " número: ");
                num = Convert.ToInt32(Console.ReadLine());

                //Instanciar
                if (i == 0)
                {
                    maior = num;
                    menor = num;
                }

                //Comparação
                if(num > maior)
                {
                    maior = num;
                }
                if(num < menor)
                {
                    menor = num;
                }
            }//fim do for
            return $"O maior é {maior} e o menor é {menor}";
        }

    }//fim da classe Model
}//fim do projetoCalculadoraTI23T
