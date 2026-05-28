//Crea una List < Libro > e inserta tres libros con Add()
List<Libro> libros = new List<Libro>();
libros.Add(new Libro("Cien años de soledad", "Gabriel García Márquez", 1967, 5));
libros.Add(new Libro("1984", "George Orwell", 1948, 3));
libros.Add(new Libro("El principito", "Antoine de Saint-Exupéry", 1943, 7));

// Muestra por consola todos los libros con un foreach y ToString()
foreach (Libro libro in libros)
{
    Console.WriteLine(libro.ToString());
}
// Recorre la lista y muestra solo los libros cuyo autor contenga el texto "Orwell". Usa Contains() 
//de String.
foreach (Libro libro in libros)
{
    if (libro.GetAutor().Contains("Orwell"))
    {
        Console.WriteLine(libro.ToString());
    }
}

//Muestra por consola la fecha actual en formato corto. Usa DateTime.Now y ToShortDateString()
Console.WriteLine(DateTime.Now.ToShortDateString());

// Método estático guardarLibros que recibe una List<Libro> y una ruta, y escribe cada libro en el archivo usando StreamWriter











