Console.Write("Введите выражение: ");
string s = Console.ReadLine();

string prefix = ToPrefix(s);
Console.WriteLine("Префикс: " + prefix);

Console.ReadLine();
    

    static string ToPrefix(string s)
{
    s = new string(s.Where(c => c != ' ').ToArray());

    char[] arr = s.Reverse().ToArray();

    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i] == '(') arr[i] = ')';
        else if (arr[i] == ')') arr[i] = '(';
    }

    Stack<char> st = new Stack<char>();
    string res = "";

    foreach (char c in arr)
    {
        if (char.IsLetterOrDigit(c))
        {
            res += c;
        }
        else if (c == '(')
        {
            st.Push(c);
        }
        else if (c == ')')
        {
            while (st.Peek() != '(')
                res += st.Pop();
            st.Pop();
        }
        else
        {
            while (st.Count > 0 && st.Peek() != '(' && Priority(st.Peek()) >= Priority(c))
                res += st.Pop();

            st.Push(c);
        }
    }

    while (st.Count > 0)
        res += st.Pop();

    return new string(res.Reverse().ToArray());
}

static int Priority(char c)
{
    if (c == '+' || c == '-') return 1;
    if (c == '*' || c == '/') return 2;
    if (c == '^') return 3;
    return 0;
}


