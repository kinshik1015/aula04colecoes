using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using aula04colecoes.models;

namespace aula04colecoes
 {
    internal class Program
    {
        static List<Funcionario> lista = new List<Funcionario>();

        static void Main(string[] args)
        {
            CriarLista();
            Console.WriteLine("digite um id");
            int idDigitado = int.Parse(Console.ReadLine());
            obterportal(idDigitado);
            foreach (var funcionario in lista)
            {
                Console.WriteLine($"Id: {funcionario.id} - Nome: {funcionario.nome} - Salário: {funcionario.Salario}");
            }

            
            Contarfuncionarios();
             SomarSalarios();
            

           public static void ExibirLista()
        {  
                string dados = "";
                for (int i = 0; i < lista.Count; i++)
              {
                 dados += "=================\n";
                 dados += string.Format("Id: {0} \n", lista[i]. id);
                 dados += string.Format("Nome: {0} \n", lista[i].nome);
                 dados += string.Format("CPF: {0} \n", lista[i].Cpf);
                 dados += string.Format("Admissão: {0:dd/MM/yyyy} \n", lista[i].DataAdimissao);
                 dados += string.Format("Salário: {0:c2} \n", lista[i].Salario);
                 dados += string.Format("Tipo: {0} \n", lista[i]. TipoFuncionario);
                 dados += "================\n";
                 
              }
                 Console.WriteLine(dados);
         
        }



        }

    
               public static void AdicionarFuncionario()
                {
               Funcionario f = new Funcionario();
               console.WriteLine("Digite o nome: ");
              f.Nome Console.ReadLine();
               Console.WriteLine("Digite o salário: "); f.Salario decimal.Parse(Console.ReadLine());
             Console.WriteLine("Digite a data de admissão: ");
           f.DataAdimissao = DateTime.Parse(Console.ReadLine());
           if (string.IsNullOrEmpty(f.nome))
          { Console.WriteLine("O nome deve ser preenchido");
          return;
        }
          else if (f.Salario == 0)
       {      
          Console.WriteLine("Valor do salário não pode ser 0");
          return;
        }
          else
       {
          lista.Add(f);
          ExibirLista();
        }
    }
          public static void Contarfuncionarios()
        {
            
          int qtd = lista.Count();
          Console.WriteLine($" Existem {qtd} funcionarios ");
    
        }


        public static void SomarSalarios()
        {
            
          decimal somatorio = lista.Sum( x=> x.Salario);
          Console.WriteLine(string.Format("A soma dos salarios e {0:c2}.",somatorio));


        }


          public static void obterportal(int id)
        {

        Console.WriteLine("digite um id");    
        Funcionario fbusca = lista.Find(X500DistinguishedName => X500DistinguishedName.id ==id);
        Console.WriteLine($"encontrado: {fbusca.nome}");
        

        }


        public static void CriarLista()
        {
            Funcionario f1 = new Funcionario();
            f1.id = 1;
            f1.nome = "Neymar";
            f1.Cpf = "12345678910";
            f1.DataAdimissao = DateTime.Parse("01/01/2000");
            f1.Salario = 100000m;
            f1.TipoFuncionario = models.Enuns.TipoFuncionarioEnum.Clt;
            lista.Add(f1);

            Funcionario f2 = new Funcionario();
            f2.id = 2;
            f2.nome = "Messi";
            f2.Cpf = "22345678910";
            f2.DataAdimissao = DateTime.Parse("02/02/2005");
            f2.Salario = 120000m;
            f2.TipoFuncionario = models.Enuns.TipoFuncionarioEnum.Clt;
            lista.Add(f2);

            Funcionario f3 = new Funcionario();
            f3.id = 3;
            f3.nome = "Cristiano Ronaldo";
            f3.Cpf = "32345678910";
            f3.DataAdimissao = DateTime.Parse("03/03/2007");
            f3.Salario = 130000m;
            f3.TipoFuncionario = models.Enuns.TipoFuncionarioEnum.Clt;
            lista.Add(f3);

            Funcionario f4 = new Funcionario();
            f4.id = 4;
            f4.nome = "Mbappe";
            f4.Cpf = "42345678910";
            f4.DataAdimissao = DateTime.Parse("04/04/2018");
            f4.Salario = 110000m;
            f4.TipoFuncionario = models.Enuns.TipoFuncionarioEnum.Clt;
            lista.Add(f4);
        }
    }
}