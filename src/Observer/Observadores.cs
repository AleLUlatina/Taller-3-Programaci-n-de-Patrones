using System.Globalization;
public class AvisoPorCorreo : IObservadorDeReservas
{
    public List<string> Enviados { get; } = new();

    public void ReservaConfirmada(DatosReserva r) =>
        Enviados.Add("Enviado a " + r.Correo + ": reserva #" + r.Id + " confirmada");
}

public class Bitacora : IObservadorDeReservas
{
    public List<string> Lineas { get; } = new();

    public void ReservaConfirmada(DatosReserva r) =>
        Lineas.Add(r.Fecha.ToString("yyyy-MM-dd") + " #" + r.Id + " " + r.Sala + " " +
                    r.Total.ToString(CultureInfo.InvariantCulture));
}

public class AvisoAlAdministrador : IObservadorDeReservas
{
    public List<string> Avisos { get; } = new();

    public void ReservaConfirmada(DatosReserva r)
    {
     
            Avisos.Add("Reserva confirmada de " + r.Sala + ", " +
                        r.Fecha.ToString("yyyy-MM-dd") + " para " + r.Capacidad + " personas");
            
    }
}