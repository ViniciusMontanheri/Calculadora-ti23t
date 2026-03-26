using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculadoraTI23T
{
    class ControlCalculadora
    {
        //Variáveis Globais
        ModelCalculadora model;//Começando a conectar a control e a model

        //Construtor vazio da classe ModelCalculadora
        public ControlCalculadora()
        {
            this.model = new ModelCalculadora();//Efetivando a ligação com a Model
        }//fim do construtor vazio

        public ControlCalculadora(double num1, double num2)
        {
            this.model = new ModelCalculadora(num1, num2);
        }//fim do construtor com parâmetros

        //Método de Menu
        public string mostrarMenu()
        {
            return "--------- Menu --------\n\n" +
                   "Escolha uma das opções abaixo: \n" +
                   "0. Sair\n" +
                   "1. Somar\n" +
                   "2. Subtrair\n" +
                   "3. Multiplicar\n" +
                   "4. Dividir\n" +
                   "5. Potencia\n" +
                   "6. Raiz Primeiro Número\n" +
                   "7. Raiz Segundo Número\n" +
                   "8. Tabuada\n" +
                   "9. ATV1 Verifique se um ano é bissexto\n" +
                   "10. ATV2 Verifique se um número está entre 100 e 200\n" +
                   "11. ATV3 Verifique se um número está dentro de um intervalo\n" +
                   "12. ATV4 Verifique se um número está dentro de um intervalo\n" +
                   "13. ATV5 Leia um número e diga se está entre os 10 maiores valores já lidos\n" +
                   "14. ATV6 Verifique se um triângulo é equilátero, isósceles ou escaleno\n" +
                   "15. ATV7 Leia um número de 1 a 7 e mostre o dia da semana\n" +
                   "16. ATV8 Verifique se uma senha digitada é válida\n" +
                   "22. ATV14 Dizer qual é o maior e qual é o menor\n";
        }//fim do método

        public void realizarOperacao()
        {
            int opcao = 0;//Declarar do lado de fora do do...while()
            do
            {
                Console.WriteLine(this.mostrarMenu());//Chamar o menu
                opcao = Convert.ToInt32(Console.ReadLine());//Leia
                
                switch (opcao)
                {
                    case 0:
                        Console.WriteLine("Obrigado!");
                        break;
                    case 1:
                        this.coletar();//Pegar o que o usuário está digitando
                        Console.WriteLine("A soma é: " + this.model.somar());
                        break;
                    case 2:
                        Console.WriteLine("A subtração é: " + this.model.subtrair());
                        break;
                    case 3:
                        this.coletar();//Pegar o que o usuário está digitando
                        Console.WriteLine("A multiplicação é: " + this.model.multiplicar());
                        break;
                    case 4:
                        this.coletar();//Pegar o que o usuário está digitando
                        if (this.model.dividir() == -1)
                        {
                            Console.WriteLine("Impossível dividir por zero!");
                        }
                        else
                        {
                            Console.WriteLine("A divisão é: " + this.model.dividir());
                        }
                        break;
                    case 5:
                        this.coletar();//Pegar o que o usuário está digitando
                        Console.WriteLine("A potência é: " + this.model.potencia());
                        break;
                    case 6:
                        Console.WriteLine("Informe um número:");
                        this.model.setNum1(Convert.ToInt32(Console.ReadLine()));

                        Console.WriteLine("A raiz do primeiro número é: " + this.model.raizPrimeiroNumero());
                        break;
                    case 7:
                        Console.WriteLine("Informe um número:");
                        this.model.setNum2(Convert.ToInt32(Console.ReadLine()));

                        Console.WriteLine("A raiz do segundo número é: " + this.model.raizSegundoNumero());
                        break;
                    case 8:
                        Console.WriteLine("Informe um número:");
                        this.model.setNum(Convert.ToInt32(Console.ReadLine()));

                        Console.WriteLine(this.model.tabuada((int)this.model.getNum()));
                        break;
                    case 9://ATIVIDADE 1
                        Console.WriteLine("Informe um ano:");
                        int ano = Convert.ToInt32(Console.ReadLine());
                        //Chamar o método do bissexto
                        Console.WriteLine(this.model.bissexto(ano));
                        break;
                    case 10://ATIVIDADE 2
                        Console.WriteLine("Informe um número:");
                        this.model.setNum(Convert.ToDouble(Console.ReadLine()));

                        if (this.model.getNum() >= 100 && this.model.getNum() <= 200)
                        {
                            Console.WriteLine("O número está entre 100 e 200");
                        }
                        else
                        {
                            Console.WriteLine("O número NÃO está entre 100 e 200");
                        }
                        break;
                    case 11://ATIVIDADE 3
                        Console.WriteLine("Informe a idade:");
                        this.model.setIdade(Convert.ToInt32(Console.ReadLine()));

                        while (this.model.getIdade() < 0 || this.model.getIdade() > 150)
                        {
                            Console.WriteLine("Idade inválida. Digite novamente:");
                            this.model.setIdade(Convert.ToInt32(Console.ReadLine()));
                        }
                        if (this.model.getIdade() < 16)
                        {
                            Console.WriteLine("Não pode votar");
                        }
                        else
                        {
                            Console.WriteLine("Pode votar");
                        }
                        break;
                    case 12://ATIVIDADE 4
                        do
                        {
                            Console.WriteLine("Chute um número para adivinhar qual é o intervalo!");
                            this.model.setNum(Convert.ToInt32(Console.ReadLine()));

                            if (this.model.getNum() < 20 || this.model.getNum() >= 30)
                            {
                                Console.WriteLine("Errou! Tente novamente");
                            }
                            else
                            {
                                Console.WriteLine("Parabéns! Você acertou");
                            }

                        }while (this.model.getNum() < 20 || this.model.getNum() > 29);
                        break;
                    case 13://ATIVIDADE 5
                        while (true)
                            {
                                Console.WriteLine("Digite um número (-1 para sair):");
                                this.model.setNum(Convert.ToInt32(Console.ReadLine()));

                                if (this.model.getNum() == -1)
                                {
                                    break;
                                }

                                int antes = this.model.getMaiores().Count;

                                this.model.adicionarNumero((int)this.model.getNum());

                                int depois = this.model.getMaiores().Count;

                                if (depois > antes || this.model.getMaiores().Contains((int)this.model.getNum()))
                                {
                                    Console.WriteLine("Entrou no Top 10!");
                                }
                                else
                                {
                                    Console.WriteLine("Não entrou no Top 10.");
                                }

                                Console.WriteLine(this.model.mostrarTop10());
                            }
                        break;
                    case 14://ATIVIDADE 6
                        List<double> lados = new List<double>();
                        do
                        {
                            lados.Clear();
                            for (int i = 0; i < 3; i++)
                            {
                                Console.WriteLine($"Diga o {i + 1}° lado do triangulo");
                                double valor = Convert.ToDouble(Console.ReadLine());

                                lados.Add(valor);
                            }
                            if (lados[0] + lados[1] <= lados[2] || lados[0] + lados[2] <= lados[1] || lados[1] + lados[2] <= lados[0])
                            {
                                Console.WriteLine("Erro! Informe um valor valido");
                            }
                        }
                        while (lados[0] + lados[1] <= lados[2] || lados[0] + lados[2] <= lados[1] || lados[1] + lados[2] <= lados[0]);

                        if (lados[0] == lados[1] && lados[1] == lados[2])
                            Console.WriteLine("Esse triangulo é um Equilátero");
                        else if ((lados[0] == lados[1]) || (lados[1] == lados[2]) || (lados[2] == lados[0]))
                            Console.WriteLine("Esse triangulo é um Isósceles");
                        else
                            Console.WriteLine("Esse triangulo é um Escaleno");
                        break;
                    case 15://AIVIDADE 7
                        Console.WriteLine("Escolha um dia da semana:\n" + "1 - 2 - 3 - 4 - 5 - 6 - 7");
                        opcao = Convert.ToInt32(Console.ReadLine());

                        switch (opcao)
                        {
                            case 1:
                                Console.WriteLine("É domingo");
                                break;
                            case 2:
                                Console.WriteLine("É segunda-feira");
                                break;
                            case 3:
                                Console.WriteLine("É terça-feira");
                                break;
                            case 4:
                                Console.WriteLine("É quarta-feira");
                                break;
                            case 5:
                                Console.WriteLine("É quinta-feira");
                                break;
                            case 6:
                                Console.WriteLine("É sexta-feira");
                                break;
                            case 7:
                                Console.WriteLine("É sábado");
                                break;
                        }
                        break;
                    case 16://ATIVIDADE 8 - Verificar senha
                        string senhaCorreta = "1234";
                        string senhaDigitada;

                        do
                        {
                            Console.WriteLine("Digite a senha:");
                            senhaDigitada = Console.ReadLine();

                            if (senhaDigitada == senhaCorreta)
                            {
                                Console.WriteLine("Senha válida!");
                            }
                            else
                            {
                                Console.WriteLine("Senha inválida. Tente novamente.");
                            }

                        } while (senhaDigitada != senhaCorreta);

                        break;






                    case 22://ATIVIDADE 14
                        Console.WriteLine(this.model.definirMaiorMenor());
                        break;
                        default:
                        Console.WriteLine("Informe um valor entre 0 e 4");
                        break;
                }//fim do escolha
            }while (opcao != 0);
        }//fim do método

        public void coletar()
        {
            Console.WriteLine("\n\nInforme o primeiro número: ");
            this.model.setNum1(Convert.ToDouble(Console.ReadLine()));//Peguei o primeiro número

            Console.WriteLine("\n\nInforme o segundo número: ");
            this.model.setNum2(Convert.ToDouble(Console.ReadLine()));//Peguei o segundo número
        }//fim do coletar
    }//fim da classe
}//fim do projeto