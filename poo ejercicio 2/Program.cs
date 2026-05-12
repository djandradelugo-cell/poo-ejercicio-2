using poo_ejercicio_2;

    Animal Leon = new Animal();
Leon.especie = "Leon";
Leon.nombre = "Simba";
Leon.altura = "1 metro 30 cm";
Leon.genero = "Masculino";
Leon.dieta = "Carnivoro";

Animal Jirafa = new Animal();
Jirafa.especie = "Jirafa";
Jirafa.nombre = "Melman";
Jirafa.altura = "6 Metros";
Jirafa.genero = "Masculino";
Jirafa.dieta = "herbivoro";


Console.WriteLine("- - - Simba - - -");
Leon.Dormir();
string resultadoComer = Leon.comer("carne");
Console.WriteLine(resultadoComer);


Console.WriteLine("\n- - - Melman - - -");
Jirafa.correr();
string resultadoComer2 = Jirafa.comer("plantas");
Console.WriteLine(resultadoComer2);
Console.WriteLine();
Console.WriteLine();
Console.WriteLine();

Console.WriteLine("\nPresione cualquier tecla para cerrar el programa");
Console.ReadKey();
