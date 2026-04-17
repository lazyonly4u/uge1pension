using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public struct Value
{
    public int Number { get; }

    public Value(int number)
    {
        Number = number;
    }

    // Value displayed when printed
    public override string ToString()
    {
        return Number.ToString();
    }
}
