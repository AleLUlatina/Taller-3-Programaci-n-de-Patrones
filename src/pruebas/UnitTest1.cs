using Moq;
using SalaEventos;

namespace pruebas;

public class UnitTest1
{
    private static readonly DatosReserva Ana = new(1, "Ana Vargas", "ana@correo.cr", "Sala Pequena", 20, DateTime.Today.AddDays(1), 9, 3, 40680.00m);

    [Fact]
    public void AvisaAlObservadorCuandoSeConfirmaUnaReserva()
    {
        var observador = new Mock<IObservadorDeReservas>();
        var agenda = new AgendaDeReservas();
        agenda.Suscribir(observador.Object);

        agenda.Confirmar(Ana);

        observador.Verify(o => o.ReservaConfirmada(Ana), Times.Once);
        
    }   

    [Fact]
    public void NoAvisaAlObservadorSiLaReservaNoSeConfirma()
    {
        var observador = new Mock<IObservadorDeReservas>();
        var agenda = new AgendaDeReservas();
        agenda.Suscribir(observador.Object);

        observador.Verify(o => o.ReservaConfirmada(It.IsAny<DatosReserva>()), Times.Never);
    }

    [Fact]
    public void AvisaADosObservadoresCuandoSeConfirmaUnaReserva()
    {
        var Observador1 = new Mock<IObservadorDeReservas>();
        var Observador2 = new Mock<IObservadorDeReservas>();
        var agenda = new AgendaDeReservas();
        agenda.Suscribir(Observador1.Object);
        agenda.Suscribir(Observador2.Object);

        agenda.Confirmar(Ana);

        Observador1.Verify(o => o.ReservaConfirmada(Ana), Times.Once);
        Observador2.Verify(o => o.ReservaConfirmada(Ana), Times.Once);
    }

    [Fact]
    public void CrearReserva_RetornaErrorSiHoraInicioEstaFueraDelHorario()
    {
        var gestor = PrepararGestor();

        var resultado = gestor.CrearReserva( 1, 1, DateTime.Today.AddDays(1), 21, 1, false, false, "TEXTO");

        Assert.Equal("ERROR: hora de inicio fuera del horario", resultado);
    }

    [Fact]
    public void CrearReserva_RetornaErrorSiReservaPasaDelCierre()
    {
        var gestor = PrepararGestor();

        var resultado = gestor.CrearReserva( 1, 1, DateTime.Today.AddDays(1), 20, 3, false, false, "TEXTO");

        Assert.Equal("ERROR: la reserva se pasa del cierre", resultado);
    }

    private static GestorReservas PrepararGestor()
    {
        GestorReservas.Clientes.Clear();
        GestorReservas.Salas.Clear();
        GestorReservas.Reservas.Clear();
        GestorReservas.SiguienteId = 1;

        var gestor = new GestorReservas();
        gestor.CargarDatosIniciales();
        return gestor;
    }
}
