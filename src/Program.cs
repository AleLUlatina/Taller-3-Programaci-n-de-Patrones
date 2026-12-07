namespace SalaEventos;

public class Program
{
    public static void Main(string[] args)
    {
        GestorReservas gestor = new GestorReservas();
        gestor.CargarDatosIniciales();

        DateTime martes = ProximoDiaDeSemana(DayOfWeek.Tuesday);
        DateTime sabado = ProximoDiaDeSemana(DayOfWeek.Saturday);

        Console.WriteLine("=== Sistema de reservas de salas de eventos ===");
        Console.WriteLine();

        Console.WriteLine(gestor.CrearReserva(1, 1, martes, 9, 3, false, true, "TEXTO"));
        Console.WriteLine();

        Console.WriteLine(gestor.CrearReserva(1, 1, new DateTime(2026, 12, 5), 9, 3, false, true, "TEXTO"));
        Console.WriteLine();

        Console.WriteLine(gestor.CrearReserva(2, 3, martes, 13, 8, true, true, "TEXTO"));
        Console.WriteLine();

        Console.WriteLine(gestor.CrearReserva(3, 1, martes.AddDays(1), 14, 4, false, false, "JSON"));
        Console.WriteLine();

        Console.WriteLine(gestor.CrearReserva(4, 2, sabado, 8, 6, true, false, "HTML"));
        Console.WriteLine();

        Console.WriteLine(gestor.CrearReserva(1, 1, martes, 10, 2, false, false, "TEXTO"));
        Console.WriteLine();

        Console.WriteLine(gestor.ReporteDelDia(martes, "TEXTO"));
        Console.WriteLine();
        Console.WriteLine(gestor.EnviarComprobante(1, "TEXTO"));
        Console.WriteLine();
        Console.WriteLine(gestor.CrearReserva(4, 1, new DateTime(2027, 12, 25), 11, 2, false, false, "TEXTO"));
        
        var ana = new DatosReserva(1, "Ana Vargas", "ana@correo.cr", "Sala Pequena", 20,
                                new DateTime(2026, 11, 10), 9, 3, 40680.00m);
        var hotel = new DatosReserva(2, "Hotel La Colina", "eventos@lacolina.cr", "Auditorio", 150,
                                    new DateTime(2026, 11, 10), 13, 4, 232689.60m);

        var agenda = new AgendaDeReservas();
        var correo = new AvisoPorCorreo();
        var bitacora = new Bitacora();
        var avisoAdmin = new AvisoAlAdministrador();
        agenda.Suscribir(correo);
        agenda.Suscribir(bitacora);
        agenda.Suscribir(avisoAdmin); 

        agenda.Confirmar(ana);
        agenda.Confirmar(hotel);

        foreach (var linea in correo.Enviados) Console.WriteLine(linea);
        foreach (var linea in bitacora.Lineas) Console.WriteLine(linea);
        foreach (var linea in avisoAdmin.Avisos) Console.WriteLine(linea);

    }

    private static DateTime ProximoDiaDeSemana(DayOfWeek dia)
    {
        DateTime f = DateTime.Today.AddDays(1);
        while (f.DayOfWeek != dia) { f = f.AddDays(1); }
        return f;
    }

}

