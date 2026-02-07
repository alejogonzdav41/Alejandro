using System;

abstract class AbstractSample
{
    private string message;

    public AbstractSample(string message)
    {
        this.message = message;
    }

    protected string GetMessage()
    {
        return message;
    }

    // Método abstracto
    public abstract void PrintMessage(string msg);

    // Método virtual que invierte el mensaje
    public virtual string InvertMessage(string msg)
    {
        char[] chars = msg.ToCharArray();
        Array.Reverse(chars);
        return new string(chars);
    }
}

// Subclase 1: imprime el mensaje normal
class NormalMessage : AbstractSample
{
    public NormalMessage(string message) : base(message) { }

    public override void PrintMessage(string msg)
    {
        Console.WriteLine(msg);
    }
}

// Subclase 2: imprime el mensaje con mayúsculas y minúsculas invertidas
class InvertedCaseMessage : AbstractSample
{
    public InvertedCaseMessage(string message) : base(message) { }

    public override void PrintMessage(string msg)
    {
        Console.WriteLine(InvertirMayusculasMinusculas(msg));
    }

    // Sobrescribe InvertMessage
    public override string InvertMessage(string msg)
    {
        string invertido = base.InvertMessage(msg);
        return InvertirMayusculasMinusculas(invertido);
    }

    private string InvertirMayusculasMinusculas(string texto)
    {
        char[] resultado = new char[texto.Length];

        for (int i = 0; i < texto.Length; i++)
        {
            if (char.IsUpper(texto[i]))
                resultado[i] = char.ToLower(texto[i]);
            else if (char.IsLower(texto[i]))
                resultado[i] = char.ToUpper(texto[i]);
            else
                resultado[i] = texto[i];
        }

        return new string(resultado);
    }
}

// Clase MessageManager
class MessageManager
{
    public void Ejecutar()
    {
        AbstractSample msg1 = new NormalMessage("Hola Mundo");
        AbstractSample msg2 = new InvertedCaseMessage("Hola Mundo");

        msg1.PrintMessage("Hola Mundo");
        msg2.PrintMessage("Hola Mundo");
    }
}

// Programa principal
class Program
{
    static void Main()
    {
        MessageManager manager = new MessageManager();
        manager.Ejecutar();
    }
}
