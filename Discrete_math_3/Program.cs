using Discrete_math_3.Service;
using System.Text;

namespace Discrete_math_3
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            try
            {
                string formula = File.ReadAllText("C:\\Users\\FTFT003\\Documents\\university\\Discrete_math_3\\Discrete_math_3\\formula.txt",
                    encoding: Encoding.UTF8)
                    .Trim();
                Console.WriteLine($"Formula = {formula}");

                var validator = new FormulaValidator();
                if (!validator.Validate(formula))
                {
                    Console.WriteLine("Incorrect Formula");
                    return;
                }
                Console.WriteLine("Correct Formula");

                var variableExtractor = new VariableExctractor();
                var variables = variableExtractor.Extract(formula);
                Console.WriteLine($"Variables: {string.Join(", ", variables)}");

                var booleanEvaluator = new BooleanEvaluator(formula, variables);
                var truthTable = booleanEvaluator.BuildTruthTable();
                var results = booleanEvaluator.GetResult();

                Console.WriteLine();
                Console.WriteLine("Turth Table");
                PrintTruthTable(variables, truthTable, results);

                var analyzer = new FunctionAnalyzer(variables, truthTable, results);
                var (essential, fictitious) = analyzer.FindEssentialAndFictitiousVariables();
                Console.WriteLine();
                Console.WriteLine($"Essentials variables: {string.Join(", ", essential)}");
                Console.WriteLine($"Fictitoues variables: {string.Join(", ", fictitious)}");

                Console.WriteLine();
                Console.WriteLine("Function after deleting fictitious variables");
                var reducedEvaluator = new BooleanEvaluator(formula, essential);
                var reducedTruthTable = reducedEvaluator.BuildTruthTable();
                var reducedResults = reducedEvaluator.GetResult();
                PrintTruthTable(essential, reducedTruthTable, reducedResults);

                var formsGenerator = new BooleanFormsGenerator(essential, reducedTruthTable, reducedResults);

                Console.WriteLine($"\nDual Function: {formsGenerator.GetDualFunction()}");
                Console.WriteLine($"\nSNDF: {formsGenerator.GetSDNF()}");
                Console.WriteLine($"\nSKNF: {formsGenerator.GetSKNF()}");
                Console.WriteLine($"\nANF: {formsGenerator.GetANF()}");
                Console.WriteLine($"\nDualSDNF: {formsGenerator.GetDualSDNF()}");
                Console.WriteLine($"\nDualSKNF: {formsGenerator.GetDualSKNF()}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
        static void PrintTruthTable(List<string> variables, List<Dictionary<string, bool>> truthTable, List<bool> results)
        {
            if (variables.Count == 0)
                return;

            foreach (var v in variables)
                Console.Write($"{v}\t");
            Console.WriteLine("F");
            Console.WriteLine(new string('-', (variables.Count + 1) * 8));

            for (int i = 0; i < truthTable.Count; i++)
            {
                foreach (var v in variables)
                    Console.Write($"{(truthTable[i][v] ? 1 : 0)}\t");
                Console.WriteLine($"{(results[i] ? 1 : 0)}");
            }
        }
    }
}
