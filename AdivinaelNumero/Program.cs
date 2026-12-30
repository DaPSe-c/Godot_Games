// Adivina el Número
/*
El popular juego donde el programa elije un número secreto y nosotros como jugadores debamos adivinarlo. Ofreciend pistas cada vez que no lo logramos y felicitandonos cuando acertamos.
Reglas y pasos del juego:

1. El programa tendrá una lista de opciones numéricas para elegir, dicho valor seleccionado se almacena en una variable para que no la olvide durante el juego.
2. La selección será aleatoria y será nueva en cada partida.
3. El programa tendrá interacción con el usuario, de modo que el jugador adivine en el número elegido.
4. La selección del usuario se leerá, devolverá y comparará con la almacenada.
5. El programa decidirá si es correcta o no para actuar en consecuencia: repetir la pregunta o felicitar al jugador por su victoria.


1. El programa contara con un rango de valores numericos enteros entre los cuales podrá elegir, digamos (0-100)
2. El programa seleccionará un valor de forma aleatoria en el momento de iniciar el juego, pero el jugador no sabrá cuál es
3. El programa debera guardar ese valor en una nueva variable para recordarlo durante la ejecucion
4. La primera interacción y que se repetira en cada intento será una pregunta del estilo: "¿En que número estoy pensando?"
5. Después de preguntar el programa recibira la entrada del juegador con una palabra o un numero
6. El programa comparara la entrada con el numero guardado, donde de ser igual felicitara al jugador y terminara la partida, o por el contrarrio ofrecera 2 tipos de pistas: 1)Soy un numero mas pequeño 2)Soy un numero mas grande

*/


//Paso 1 y 2. 
Random aleatorio = new Random(); //Clase objeto = new Clase();
int secreto = aleatorio.Next(0, 11); //Rango entre 0 y 100. 101 exclusivo
// Console.WriteLine(secreto);
//Next es el método de Random que permite definir un mínimo y un máximo entero
//el mínimo es inclusivo pero el máximo exclusivo, por eso se usa 101 en lugar de 100.

//Paso 3, 4 y 5.
int conversion;

do
{
    Console.WriteLine("¿En que número estoy pensando?");
    string eleccion = Console.ReadLine();
    conversion = int.Parse(eleccion);

    if (conversion == secreto)
    {
        Console.WriteLine("Felicidades!! Has adivinado el número!");
    }
    else if (conversion < secreto)
    {
        Console.WriteLine("El número que buscas es más grande. Intentemos de nuevo.");
    }
    else
    {
        Console.WriteLine("El número que buscas es más pequeño. Intentemos de nuevo.");
    }
} while (conversion != secreto);
