using System;
public class NullValueExeption : Exception
{
    public NullValueExeption(string ExeptionMassage) : base(ExeptionMassage) { }
    public NullValueExeption() : base("Your vertical is null value") { }
}
