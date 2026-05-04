using System;
using System.Reflection;
class Program

{
    static void Main(string[] args)
    {   
        string nombre = "Leonidas";
        int edad = 19;
        double altura = 0.77;
        string ciudad = "Argentina";

          
        var miNombre = "lucio";
        var miPlata = 1000;
        var miDeuda = 1;

        var tipoDeMiDeuda= miDeuda.GetType();
        var tipoDeMiNombre=miNombre.GetType();
        var tipoDeMiPlata=miPlata.GetType();

               

        bool esMayorDeEdad = true;

        

        char inicial = 'C';
        

        Console.WriteLine(nombre);
        Console.WriteLine(edad);
        Console.WriteLine(altura);
        Console.WriteLine(ciudad);
        Console.WriteLine(miDeuda);
        Console.WriteLine(miNombre);
        Console.WriteLine(miPlata);
        Console.WriteLine(esMayorDeEdad);
        Console.WriteLine(inicial);
 

         
        //6 
        Console.WriteLine("Me llamo: "+nombre+ " mi edad es: "+ edad+ " y vivo en " + ciudad);

        //7 
        /*
        Error:
        tp3.cs(59,22): error CS0029: No se puede convertir implícitamente el tipo 'string' en 'int'

        int entero = "hola";
        */


        //8
        /*

        Error:
        tp3.cs(59,24): error CS1525: El término de la expresión ';' no es válido
        tp3.cs(59,25): error CS1002: Se esperaba ;
        
        int variable = ;
        Console.WriteLine(variable);
      
        */    
      Console.ReadKey();}


}