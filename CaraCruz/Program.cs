//Cara o Cruz
// Si la suerte pudiera decidir entre 2 valores: si o no. Entonces este es el juego definitivo, una moneda es lanzada y la suerte decide.

// Reglas:
/*
*/

Console.WriteLine("¿Qué tal jugador, qué tal van las cosas?");
Console.WriteLine("Veo que al igual que yo llevas mucho tiempo aquí atrapado, que te parece si para pasar el tiempo jugamos 'Cara o Cruz'?");

bool salir = false;
string? entrada;

while (!salir)
{
    Console.WriteLine("1) Claro! hagámoslo!!");
    Console.WriteLine("2) No estoy interesado ahora");
    Console.WriteLine("Elige una opción:");
    entrada = Console.ReadLine();

    if (!int.TryParse(entrada, out int opcion))
    {
        Console.WriteLine("Escribe un número válido.");
        continue;
    }

    switch (opcion)
    {
        case 1:
            Console.WriteLine("Bien!! Dejame explicarte las reglas:");
            break;
        
        case 2:
            Console.WriteLine("Vale, tu te lo pierdes entonces.");
            salir = true;
            break;
    }
}




