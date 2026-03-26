/*
 * ============================================================
 *  CALCULADORA EM C#
 *  Disciplina: Programação
 *  Descrição: Classe que implementa as 4 operações básicas
 *             de uma calculadora (soma, subtração,
 *             multiplicação e divisão).
 * ============================================================
 */

using System;

namespace Calculadora
{
    // CLASSE: Calculator
    // Uma "classe" é como um molde/modelo que agrupa dados e comportamentos
    // relacionados. Aqui ela agrupa tudo que uma calculadora precisa fazer.
    public class Calculator
    {
        // --------------------------------------------------------
        // PROPRIEDADES (variáveis que pertencem à classe)
        // --------------------------------------------------------

        // Guarda o primeiro número digitado pelo usuário
        // "double" é um tipo de dado para números decimais (ex: 3.14)
        private double primeiroNumero;

        // Guarda o segundo número digitado pelo usuário
        private double segundoNumero;

        // Guarda o resultado da operação realizada
        private double resultado;


        // --------------------------------------------------------
        // MÉTODO: Somar
        // --------------------------------------------------------
        // Um "método" é um bloco de código que executa uma tarefa específica.
        // "public"  → pode ser chamado de fora da classe
        // "double"  → o método RETORNA um número decimal
        // "double a, double b" → parâmetros (os dois números que vamos somar)
        // --------------------------------------------------------
        public double Somar(double a, double b)
        {
            // Armazena os valores recebidos nas propriedades da classe
            primeiroNumero = a;
            segundoNumero  = b;

            // Realiza a operação de adição e guarda em "resultado"
            resultado = primeiroNumero + segundoNumero;

            // "return" devolve o resultado para quem chamou esse método
            return resultado;
        }


        // --------------------------------------------------------
        // MÉTODO: Subtrair
        // --------------------------------------------------------
        // Funciona igual ao Somar, mas usa o operador de subtração (-)
        // --------------------------------------------------------
        public double Subtrair(double a, double b)
        {
            primeiroNumero = a;
            segundoNumero  = b;

            // Subtrai o segundo número do primeiro
            resultado = primeiroNumero - segundoNumero;

            return resultado;
        }


        // --------------------------------------------------------
        // MÉTODO: Multiplicar
        // --------------------------------------------------------
        // Usa o operador de multiplicação (*) para calcular o produto
        // de dois números.
        // --------------------------------------------------------
        public double Multiplicar(double a, double b)
        {
            primeiroNumero = a;
            segundoNumero  = b;

            // Multiplica os dois números usando o operador *
            resultado = primeiroNumero * segundoNumero;

            return resultado;
        }


        // --------------------------------------------------------
        // MÉTODO: Dividir
        // --------------------------------------------------------
        // A divisão tem um caso especial: não podemos dividir por ZERO.
        // Em matemática isso é indefinido, e no C# causaria um erro
        // chamado "DivideByZeroException". Por isso, verificamos antes.
        // --------------------------------------------------------
        public double Dividir(double a, double b)
        {
            primeiroNumero = a;
            segundoNumero  = b;

            // VERIFICAÇÃO DE SEGURANÇA:
            // Se o segundo número for zero, lançamos uma exceção
            // com uma mensagem explicando o problema.
            // "throw" interrompe o método e avisa que algo deu errado.
            if (segundoNumero == 0)
            {
                throw new DivideByZeroException("Erro: Não é possível dividir por zero!");
            }

            // Se chegou aqui, é seguro dividir
            resultado = primeiroNumero / segundoNumero;

            return resultado;
        }


        // --------------------------------------------------------
        // MÉTODO: FormatarNotacaoCientifica
        // --------------------------------------------------------
        // Converte números maiores que 10 dígitos para notação E+
        // Exemplo: 12345678901 → 1.23457E+10
        // --------------------------------------------------------
        public string FormatarNotacaoCientifica(double numero)
        {
            // Obtém o valor absoluto para contar os dígitos
            double numeroAbsoluto = Math.Abs(numero);
            
            // Converte para string e conta os dígitos (sem ponto decimal)
            string numeroStr = numeroAbsoluto.ToString();
            int digitosSemPonto = numeroStr.Replace(".", "").Replace("-", "").Length;
            
            // Se tem mais de 10 dígitos, usa notação científica
            if (digitosSemPonto > 10)
            {
                // "E6" garante 6 dígitos significativos em notação científica
                return numero.ToString("E6");
            }
            
            return numero.ToString();
        }


        // --------------------------------------------------------
        // MÉTODO: Calcular  (método principal / dispatcher)
        // --------------------------------------------------------
        // Este método recebe a operação como texto ("+", "-", "*", "/")
        // e chama o método correto. Isso é chamado de "dispatcher":
        // ele direciona para a função certa com base na operação.
        //
        // "string operacao" → recebe o símbolo da operação como texto
        // --------------------------------------------------------
        public double Calcular(double a, double b, string operacao)
        {
            // "switch" é uma estrutura de decisão que compara uma variável
            // com vários casos possíveis, como um menu de opções.
            switch (operacao)
            {
                case "+":
                    return Somar(a, b);       // Chama o método Somar

                case "-":
                    return Subtrair(a, b);    // Chama o método Subtrair

                case "*":
                    return Multiplicar(a, b); // Chama o método Multiplicar

                case "/":
                    return Dividir(a, b);     // Chama o método Dividir

                // "default" é executado se nenhum case anterior for verdadeiro
                // (ou seja, se a operação digitada não for reconhecida)
                default:
                    throw new InvalidOperationException($"Operação '{operacao}' não é reconhecida.");
            }
        }
    }


    // ============================================================
    //  PROGRAMA PRINCIPAL (ponto de entrada da aplicação)
    // ============================================================
    // A classe "Program" e o método "Main" são o ponto de partida
    // de qualquer programa C#. É a primeira coisa que o computador executa.
    // ============================================================
    class Program
    {
        static void Main(string[] args)
        {
            // Cria uma instância (objeto) da classe Calculator
            // "new Calculator()" = "construa uma calculadora para mim"
            Calculator calc = new Calculator();

            Console.WriteLine("======================================");
            Console.WriteLine("         CALCULADORA EM C#            ");
            Console.WriteLine("======================================\n");

            // Loop principal: continua até o usuário digitar "sair"
            // "while(true)" = repete para sempre, até um "break" interromper
            while (true)
            {
                // Solicita e lê o primeiro número
                Console.Write("Digite o primeiro número (ou 'sair' para fechar): ");
                string entrada1 = Console.ReadLine();

                // Verifica se o usuário quer sair
                if (entrada1.ToLower() == "sair") break;

                // Solicita e lê a operação
                Console.Write("Digite a operação (+, -, *, /): ");
                string operacao = Console.ReadLine();

                // Solicita e lê o segundo número
                Console.Write("Digite o segundo número: ");
                string entrada2 = Console.ReadLine();

                // "try-catch": bloco para tratar erros sem travar o programa
                // "try"   → tenta executar o código
                // "catch" → captura o erro se algo der errado
                try
                {
                    // "double.Parse()" converte texto (string) para número decimal
                    double num1 = double.Parse(entrada1);
                    double num2 = double.Parse(entrada2);

                    // Chama o método Calcular passando os dois números e a operação
                    double resultado = calc.Calcular(num1, num2, operacao);

                    // Exibe o resultado formatado
                    Console.WriteLine($"\n  Resultado: {num1} {operacao} {num2} = {resultado}\n");
                }
                catch (Exception erro)
                {
                    // Se qualquer erro acontecer, exibe a mensagem sem travar o programa
                    // "erro.Message" contém o texto explicando o que deu errado
                    Console.WriteLine($"\n  [ERRO] {erro.Message}\n");
                }
            }

            Console.WriteLine("\nCalculadora encerrada. Até mais!");
        }
    }
}
