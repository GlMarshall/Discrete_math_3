namespace Discrete_math_3.Service
{
    internal class BooleanFormsGenerator
    {
        private List<string>? _variables;
        private List<Dictionary<string, bool>>? _truthTable;
        private List<bool>? _results;

        public BooleanFormsGenerator(List<string>? variables, List<Dictionary<string, bool>>? truthTable, List<bool>? results)
        {
            _variables = variables;
            _truthTable = truthTable;
            _results = results;
        }

        public string GetDualFunction()
        {
            var dual = new List<bool>();
            for (int i = 0; i < _results!.Count; i++)
                dual.Add(!_results![_results!.Count - i - 1]);

            var terms = new List<string>();
            var n = _variables!.Count;
            for (int i = 0; i < dual.Count; i++)
            {
                if (dual[i])
                {
                    var term = new List<string>();
                    int temp = i;
                    var values = new bool[n];

                    for (int j = n - 1; j >= 0; j--)
                    {
                        values[j] = temp % 2 == 1;
                        temp /= 2;
                    }

                    for (int j = 0; j < n; j++)
                    {
                        if (values[j])
                            term.Add($"{_variables![j]}");
                        else
                            term.Add(_variables![j]);
                    }

                    terms.Add("(" + string.Join(" ∧ ", term) + ")");
                }
            }
            return terms.Count == 0 ? "0" : string.Join(" ∨ ", terms);
        }

        public string GetSDNF()
        {
            var terms = new List<string>();
            var n = _variables!.Count;

            for (int i = 0; i < _results!.Count; i++)
            {
                if (_results![i])
                {
                    var term = new List<string>();

                    int temp = i;
                    var values = new bool[n];
                    for (int j = n - 1; j >= 0; j--)
                    {
                        values[j] = temp % 2 == 1;
                        temp /= 2;
                    }

                    for (int j = 0; j < n; j++)
                    {
                        if (!values[j])
                            term.Add($"¬{_variables![j]}");
                        else
                            term.Add(_variables![j]);
                    }
                    terms.Add("(" + string.Join(" ∧ ", term) + ")");
                }
            }
            return terms.Count == 0 ? "0" : string.Join(" ∨ ", terms);
        }

        public string GetSKNF()
        {
            var terms = new List<string>();
            int n = _variables!.Count;

            for (int i = 0; i < _results!.Count; i++)
            {
                if (!_results![i])
                {
                    var term = new List<string>();

                    int temp = i;
                    var values = new bool[n];
                    for (int j = n - 1; j >= 0; j--)
                    {
                        values[j] = temp % 2 == 1;
                        temp /= 2;
                    }

                    for (int j = 0; j < n; j++)
                    {
                        if (!values[j])
                            term.Add($"¬{_variables![j]}");
                        else
                            term.Add(_variables![j]);
                    }
                    terms.Add("(" + string.Join(" ∧ ", term) + ")");
                }
            }
            return terms.Count == 0 ? "0" : string.Join(" ∨ ", terms);
        }

        public string GetANF()
        {
            int n = _variables!.Count;
            int rows = _results!.Count;

            if (rows == 0) return "0";

            bool[] anf = new bool[rows];
            for (int i = 0; i < rows; i++)
                anf[i] = _results![i];

            for (int varIdx = 0; varIdx < n; varIdx++)
            {
                int step = (int)Math.Pow(2, varIdx);

                for (int i = 0; i < rows; i++)
                {
                    if ((i / step) % 2 == 0)
                    {
                        int j = i + step;
                        if (j < rows)
                        {
                            anf[j] = anf[j] ^ anf[i];
                        }
                    }
                }
            }
            var terms = new List<string>();

            for (int i = 0; i < rows; i++)
            {
                if (anf[i])
                {
                    var termVars = new List<string>();
                    int temp = i;
                    for (int j = 0; j < n; j++)
                    {
                        if (temp % 2 == 1)
                            termVars.Add(_variables![n - j - 1]);
                        temp /= 2;
                    }
                    termVars.Reverse();
                    if (termVars.Count == 0)
                        terms.Add("1");
                    else
                        terms.Add(string.Join("", termVars));
                }
            }
            return terms.Count == 0 ? "0" : string.Join(" ⊕ ", terms);
        }
        public string GetDualSDNF()
        {
            var dual = new List<bool>();
            for (int i = 0; i < _results!.Count; i++)
                dual.Add(!_results![_results.Count - 1 - i]);

            var terms = new List<string>();
            int n = _variables!.Count;

            for (int i = 0; i < dual.Count; i++)
            {
                if (dual[i])
                {
                    var term = new List<string>();
                    int temp = i;
                    var values = new bool[n];
                    for (int j = n - 1; j >= 0; j--)
                    {
                        values[j] = temp % 2 == 1;
                        temp /= 2;
                    }

                    for (int j = 0; j < n; j++)
                    {
                        if (!values[j])
                            term.Add($"¬{_variables![j]}");
                        else
                            term.Add(_variables![j]);
                    }
                    terms.Add("(" + string.Join(" ∧ ", term) + ")");
                }
            }
            return terms.Count == 0 ? "0" : string.Join(" ∨ ", terms);
        }

        public string GetDualSKNF()
        {
            var dual = new List<bool>();
            for (int i = 0; i < _results!.Count; i++)
                dual.Add(!_results[_results!.Count - 1 - i]);

            var terms = new List<string>();
            int n = _variables!.Count;

            for (int i = 0; i < dual.Count; i++)
            {
                if (!dual[i])
                {
                    var term = new List<string>();
                    int temp = i;
                    var values = new bool[n];

                    for (int j = n - 1; j >= 0; j--)
                    {
                        values[j] = temp % 2 == 1;
                        temp /= 2;
                    }

                    for (int j = 0; j < n; j++)
                    {
                        if (!values[j])
                            term.Add($"¬{_variables![j]}");
                        else
                            term.Add(_variables![j]);
                    }
                    terms.Add("(" + string.Join(" ∧ ", term) + ")");
                }
            }
            return terms.Count == 0 ? "0" : string.Join(" ∨ ", terms);
        }
    }
}