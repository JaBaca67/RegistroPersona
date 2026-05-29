/*Registrar los datos de una persona
 * nombres, apellidos, sexo, edad
 */

using System;
using System.Collections.Generic;
struct Persona
{
    public string Nombres;
    public string Apellidos;
    public Boolean sexo;
    public int Edad;
}

class Program()
{
    static Persona[] personas = new Persona[10];

    public static void Agregar(String nom, String ape, int edad, Boolean sexo, int posicion)
    {
        Persona per = new Persona();
        per.Nombres = nom;
        per.Apellidos = ape;
        per.Edad = edad;
        per.sexo = sexo;
        personas[posicion] = per;
        Console.Beep();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Registro Guardado");
        Console.ResetColor();

    }

    public static void PedirDatos(int pos)
    {
        string Nombres;
        string Apellidos;
        bool Sexo;
        int Edad;

        Console.Write("Dime tu nombre: ");
        Nombres = Console.ReadLine()!;
        Console.Write("Dime tu apellido: ");
        Apellidos = Console.ReadLine()!;
        Console.Write("Dime tu sexo [True: Hombre - False: Mujer]:");
        Sexo = Boolean.Parse(Console.ReadLine()!);
        Console.Write("Dime tu edad: ");
        Edad = int.Parse(Console.ReadLine()!);
        Agregar(Nombres, Apellidos, Edad, Sexo, pos);
    }

    public static void Menu()
    {
        int op = 0, pos = 0;

        do
        {
            Console.Clear();
            Console.WriteLine("1. Agregar Persona");
            Console.WriteLine("2. Mostrar");
            Console.WriteLine("3. Eliminar");
            Console.WriteLine("4. Salir");
            Console.WriteLine("Elige una opcion: ");
            op = int.Parse(Console.ReadLine()!);

        } while (op != 4);
    }
    

    public static void Main()
    {

        Menu();
    }
}



