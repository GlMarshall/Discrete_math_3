namespace Discrete_math_3.Service
{
    internal class FunctionAnalyzer
    {
        private List<string>? _variables;
        private List<Dictionary<string, bool>>? _truthTable;
        private List<bool>? _results;

        public FunctionAnalyzer(List<string>? variables, List<Dictionary<string, bool>>? truthTable, List<bool>? results)
        {
            _variables = variables;
            _truthTable = truthTable;
            _results = results;
        }

        public (List<string> essential, List<string> fictitious) FindEssentialAndFictitiousVariables()
        {
            var essential = new List<string>();
            var fictitious = new List<string>();

            int n = _variables!.Count;
            int rows = _results!.Count;

            for (int i = 0; i < n; i++)
            {
                bool isEssential = false;

                for (int j = 0; j < rows; j++)
                {
                    int twin = 0;
                    int divisor = (int)Math.Pow(2, n - i - 1);

                    int currentBit = (i / divisor) % 2;

                    if (currentBit == 0)
                        twin = i + divisor;
                    else
                        twin = i - divisor;

                    if (twin >= 0 && twin < rows && _results![i] != _results![twin])
                    {
                        isEssential = true;
                        break;
                    }
                }

                if (isEssential)
                    essential.Add(_variables![i]);
                else
                    fictitious.Add(_variables![i]);
            }
            return (essential, fictitious);
        }
    }
}
