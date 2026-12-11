namespace Biblioteca.Entidades;

// Error que se le puede mostrar al usuario
public class ReglaNegocioException(string mensaje) : Exception(mensaje);

// El registro solicitado no existe
public class NoEncontradoException(string mensaje) : Exception(mensaje);
