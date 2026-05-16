namespace Discrete_math_3.Service
{
    internal class FormulaValidator
    {
        public bool Validate(string formula)
        {
            String clean = formula.Replace(" ", "").Replace("\t", "").Replace("\n", "").Replace("\r", "");
            int balance = 0;
            foreach (char c in clean)
            {
                if (c == '(' || c == '[')
                    balance++;
                if (c == ')' || c == ']')
                    balance--;
                if (balance < 0)
                    return false;

            }
            if (balance != 0)
                return false;
            foreach (char c in clean)
            {
                if (!char.IsLetterOrDigit(c) && c != '_' && c != '(' && c != ')' &&
                    c != '[' && c != ']' && c != '+' && c != '⊕' && c != '~' && c != '>' && c != '|' && c != '!'
                    && c != '-')
                {
                    return false;
                }
            }
            return true;
        }
    }
}
