// Adivina el Número
/*
El popular juego donde el programa elige un número secreto y nosotros como jugadores debemos adivinarlo. Dando pistas cada vez que no lo logramos y felicitandonos cuando acertamos.
Reglas y pasos del juego:

1. El programa tiene un rango de números dentro de los cuales elegir. Esa elección se gurda para no olvidarla urante el juego.
2. El número elegido será aleatorio y se actualizará con cada partida.
3. El programa tendrá interacción con el usuario, de modo que el jugador adivine en el número elegido mediante pistas.
4. La selección del usuario se leerá, devolverá y comparará con la guadada.
5. Durante el proceso el programa decidirá si es correcta o no para actuar en consecuencia: dar más pistas o felicitar al jugador por su victoria.
*/

const int MIN = 0;
const int MAX = 100;

//Paso 1 y 2. 
Random aleatorio = new Random(); //Clase objeto = new Clase();
int secreto = aleatorio.Next(MIN, MAX+1); //Rango entre 2 variables, último núm exclusivo, se suma 1 pra incluirlo
// Console.WriteLine(secreto);

int conversion;
bool numerico;

do //bucle que se hace al menos una vez (do-while)
{
    //Paso 3
    Console.WriteLine("¿En que número estoy pensando?");
    string seleccion = Console.ReadLine() ?? string.Empty;

    //Paso 4
    numerico = int.TryParse(seleccion, out conversion);
    if (numerico == false)
    {
        Console.WriteLine("Parece que no escribiste un número. Intenta de nuevo.");
    }
    else if (conversion < MIN || conversion > MAX)
    {
        Console.WriteLine($"El número está fuera del rango permitido para jugar. Rango permitido: {MIN} - {MAX}. Intenta de nuevo.");
    }
    else
    {
        //Paso 5
        if (conversion == secreto)
        {
            Console.WriteLine("Felicidades!! Has adivinado el número!");
        }
        else if (conversion < secreto)
        {
            Console.WriteLine("El número que buscas es más grande. Intenta de nuevo.");
        }
        else
        {
            Console.WriteLine("El número que buscas es más pequeño. Intenta de nuevo.");
        }
    } 
} while (!numerico || conversion != secreto);
