using System;
using System.Collections.Generic;
using System.Linq;

class CalculaIRA {
    private static Dictionary<int, int> disciplinasCh = new Dictionary<int, int>();
    private static Dictionary<int, int> disciplinasNotas = new Dictionary<int, int>();
    private static List<int> primeiraPassada = new List<int>();
    private static int id = 0;
    
    static double Calcular(Dictionary<int, int> ch, Dictionary<int, int> notas){
        foreach (var item in ch){
            if (notas.ContainsKey(item.Key)){
                int p = item.Value * notas[item.Key];
                primeiraPassada.Add(p);
            }
        }
        int notasPonderadas = primeiraPassada.Sum();
        int chSomatorio = ch.Sum(item => item.Value);
        double resultado = (double)notasPonderadas / chSomatorio;
        
        return resultado;
    }
    
    static void Main(){
        string area = "";
        
        while (true){
            Console.WriteLine("=======================================================================");
            Console.WriteLine("|      ( PARA A PRÓXIMA PERGUNTA, VALEM APENAS AS OPÇÕES ABAIXO )     |");
            Console.WriteLine("=======================================================================");
            Console.WriteLine("| 1. Exatas                        | 6. Ciências da Saúde             |");
            Console.WriteLine("| 2. Humanas                       | 7. Ciências Biológicas           |");
            Console.WriteLine("| 3. Linguística                   | 8. Ciências Agrárias             |");
            Console.WriteLine("| 4. Ciências Sociais Aplicadas    | 9. Multidisciplinar              |");
            Console.WriteLine("| 5. Engenharias                   |                                  |");
            Console.WriteLine("=======================================================================");
            
            Console.Write("Seu curso é de qual área?");
            area = Console.ReadLine();
            Console.WriteLine();
            
            Console.Write("Insira a quantidade de disciplinas que você cursou esse semestre");
            int qtdDisciplinas = int.Parse(Console.ReadLine());
            Console.WriteLine();
            
            for (int i=0; i < qtdDisciplinas; i++){
                Console.Write("Insira a carga horária da disciplina");
                int chDisciplina = int.Parse(Console.ReadLine());
                
                Console.Write("Insira a nota alcançada nessa disciplina");
                int notaDisciplina = int.Parse(Console.ReadLine());
                
                disciplinasCh[id] = chDisciplina;
                disciplinasNotas[id] = notaDisciplina;
                id++;
                Console.WriteLine();
            }
            break;
        }
        double ira = Calcular(disciplinasCh, disciplinasNotas);
        Console.WriteLine($"Seu IRA é aproximadamente: {ira:F2}");
    }
}
