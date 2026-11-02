namespace Proyecto_Programacion_web.Application.DTOs;

public record DashboardDto(int Estudiantes, int Entrenadores, int Salas, int ActividadesHoy);
public record EstudianteDto(int Id, string Nombre, string Correo, bool TieneMembresiaActiva);
public record RutinaDto(int Id, string Nombre, string Estudiante, string Entrenador, int Ejercicios);
public record SalaDto(int Id, string Nombre, int Capacidad, bool Disponible);
public record ActividadDto(int Id, string Nombre, string Sala, string Entrenador, DateTime Inicio, DateTime Fin);
