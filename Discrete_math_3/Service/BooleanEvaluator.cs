namespace Discrete_math_3.Service
{
    internal class BooleanEvaluator
    {
        private string? _formula;
        private List<string>? _variables;
        private List<Dictionary<string, bool>>? _truthTable;
        private List<bool>? _results;

        public BooleanEvaluator(string formula, List<string> variables)
        {
            this._formula = formula;
            this._variables = variables;
            _truthTable = new List<Dictionary<string, bool>>();
            _results = new List<bool>();
        }

        public List<Dictionary<string, bool>> BuildTruthTable()
        {
            _truthTable!.Clear();
            _results!.Clear();

            int n = _variables!.Count;
            if (n == 0)
                return _truthTable;

            int rows = (int)Math.Pow(2, n);
            // Alternative
            //int rows = 1 << n;

            for (int i = 0; i < rows; i++)
            {
                var row = new Dictionary<string, bool>();
                int temp = i;
                for (int j = n - 1; j >= 0; j--)
                {
                    bool val = temp % 2 == 1;
                    row[_variables[j]] = val;
                    temp /= 2;
                }

                _truthTable!.Add(row);
                bool result = Evalute(row);
                _results!.Add(result);
            }

            return _truthTable;
        }

        public List<bool> GetResult() => _results!;
        private bool Evalute(Dictionary<string, bool> values)
        {
            string expr = _formula!;

            foreach (var v in _variables!)
            {
                expr = expr.Replace(v, values[v] ? "1" : "0");
            }

            expr = expr.Replace(" ", "");
            return ParseExpression(expr);
        }

        private bool ParseExpression(string expr)
        {
            expr = expr.Replace("[", "(").Replace("]", ")");

            int bracketLevel = 0;
            for (int i = 0; i < expr.Length; i++)
            {
                if (expr[i] == '(')
                    bracketLevel++;
                if (expr[i] == ')')
                    bracketLevel--;

                if (bracketLevel == 0 && i > 0)
                {
                    char op = expr[i];
                    if (op == '+')
                        return ParseExpression(expr.Substring(0, i)) ||
                            ParseExpression(expr.Substring(i + 1));
                    if (op == '&')
                        return ParseExpression(expr.Substring(0, i)) &&
                            ParseExpression(expr.Substring(i + 1));
                    if (op == '~')
                        return ParseExpression(expr.Substring(0, i)) ==
                            ParseExpression(expr.Substring(i + 1));
                    if (op == '⊕')
                        return ParseExpression(expr.Substring(0, i)) ^
                            ParseExpression(expr.Substring(i + 1));
                    if (op == '>')
                        return !ParseExpression(expr.Substring(0, i)) ||
                            ParseExpression(expr.Substring(i + 1));
                    if (op == '|')
                        return !(ParseExpression(expr.Substring(0, i)) &&
                            ParseExpression(expr.Substring(i + 1)));
                    if (op == '!')
                        return !(ParseExpression(expr.Substring(0, i)) ||
                            ParseExpression(expr.Substring(i + 1)));
                }
            }
            if (expr[0] == '(' && expr[expr.Length - 1] == ')')
                return ParseExpression(expr.Substring(1, expr.Length - 2));
            if (expr[0] == '-')
                return !ParseExpression(expr.Substring(1));
            if (expr == "1")
                return true;
            if (expr == "0")
                return false;

            throw new Exception($"Parcing Error: {expr}");
        }
    }
}
