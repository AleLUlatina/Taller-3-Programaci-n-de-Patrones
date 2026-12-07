public class AgendaDeReservas
{
    private readonly List<IObservadorDeReservas> _observadores = new();
    private readonly List<DatosReserva> _reservas = new();

    public int Cantidad => _reservas.Count;

    public void Suscribir(IObservadorDeReservas observador) => _observadores.Add(observador);
    public void Desuscribir(IObservadorDeReservas observador) => _observadores.Remove(observador);

    public void Confirmar(DatosReserva r)
    {
        _reservas.Add(r);
        foreach (var observador in _observadores)
        {
            observador.ReservaConfirmada(r);
        }
    }
}