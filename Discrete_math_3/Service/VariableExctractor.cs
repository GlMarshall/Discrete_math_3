namespace Discrete_math_3.Service
{
    internal class VariableExctractor
    {
        public List<string> Extract(string formula)
        {
            var variables = new List<string>();
            string buffer = "";

            foreach (char c in formula)
            {
                if (char.IsLetter(c))
                    buffer += c;
                else if (c == '_' && buffer.Length > 0)
                    buffer += c;
                else if (char.IsDigit(c) && buffer.Length > 0 && buffer.Contains('_'))
                    buffer += c;
                else
                {
                    if (buffer.Length > 0 && buffer.Contains('_') && char.IsDigit(buffer[buffer.Length - 1]))
                    {
                        if (!variables.Contains(buffer))
                            variables.Add(buffer);
                    }
                    buffer = "";
                }
            }
            if (buffer.Length > 0 && buffer.Contains('_') && char.IsDigit(buffer[buffer.Length - 1]))
            {
                if (!variables.Contains(buffer))
                    variables.Add(buffer);
            }
            variables.Sort();
            return variables;
        }
    }
}
