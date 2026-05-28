using System;

public class Libro
{
    // atributos
    private string Titulo;
    private string Autor;
    private int Anio;
    private int Disponibles;

    // Constructor con parámetros
    public Libro(string titulo, string autor, int anio, int disponibles)
    {
        Titulo = titulo;
        Autor = autor;
        Anio = anio;
        Disponibles = disponibles;
    }
    //Las propiedades publicas (o metodos get) para cada atributo.Ambas opciones son validas.
    public string GetTitulo()
    {
        return Titulo;
    }
    public string GetAutor()
    {
        return Autor;
    }
    public int GetAnio()
    {
        return Anio;
    }
    public int GetDisponibles()
    {
        return Disponibles;
    }
    // Método ToString()
    public override string ToString()
    {
        return $"{Titulo} - {Autor} ({Anio})";
    }


}