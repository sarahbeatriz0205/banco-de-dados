// Exercícios da Microsoft

using System;

public class NotasAlunos
{
	public static int Mean(int grade1, int grade2, int grade3, int grade4, int grade5)
	{
		int currentAssignments = 5;
		int mean = (grade1 + grade2 + grade3 + grade4 + grade5) / currentAssignments;
		return mean;
	}
	
	public static string Evaluate(int mean)
	{
		if (mean >= 97 && mean <=100)
		{
			return "A+";
		}
		if (mean >= 93 && mean <=96)
		{
			return "A";
		}
		if (mean >= 90 && mean <=92)
		{
			return "A-";
		}
		if (mean >= 87 && mean <=89)
		{
			return "B+";
		}
		if (mean >= 83 && mean <=86)
		{
			return "B";
		}
		return "Menos que isso já é analfabeto";
	}
	
    public static void Main()
    {
		string firstStudent = "Sophia";
		int sophia1 = 93;
		int sophia2 = 87;
		int sophia3 = 98;
		int sophia4 = 95;
		int sophia5 = 100;
		int sophiaSum = sophia1 + sophia2 + sophia3 + sophia4 + sophia5;
		int sophiaMean = Mean(sophia1, sophia2, sophia3, sophia4, sophia5);
		string sophiaEvaluate = Evaluate(sophiaMean);
		
		string secondStudent = "Nicolas";
		int nicolas1 = 80;
		int nicolas2 = 83;
		int nicolas3 = 82;
		int nicolas4 = 88;
		int nicolas5 = 85;
		int nicolasMean = Mean(nicolas1, nicolas2, nicolas3, nicolas4, nicolas5);
		string nicolasEvaluate = Evaluate(nicolasMean);
		
		string thirdStudent = "Zahiran";
		int zahirah1 = 84;
		int zahirah2 = 96;
		int zahirah3 = 73;
		int zahirah4 = 85;
		int zahirah5 = 79;
		int zahiranMean = Mean(zahirah1, zahirah2, zahirah3, zahirah4, zahirah5);
		string zahirahEvaluate = Evaluate(zahiranMean);
		
		string fourthStudent = "Jeong";
		int jeong1 = 90;
		int jeong2 = 92;
		int jeong3 = 98;
		int jeong4 = 100;
		int jeong5 = 97;
		int jeongMean = Mean(jeong1, jeong2, jeong3, jeong4, jeong5);
		string jeongEvaluate = Evaluate(jeongMean);
		
		string studentName = "Student";
		string gradeStudent = "Grade";
		
		string gradeTable = $"{studentName}\t{gradeStudent}\n\n{firstStudent}\t {sophiaMean}\t{sophiaEvaluate}\n{secondStudent}\t{nicolasMean}\t{nicolasEvaluate}\n{thirdStudent}\t{zahiranMean}\t{zahirahEvaluate}\n{fourthStudent}\t  {jeongMean}\t{jeongEvaluate}";
		Console.WriteLine(gradeTable);
	}
}