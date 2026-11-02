using Proyecto_Programacion_web.Application.Interfaces;
using Proyecto_Programacion_web.Domain.Entities;
using Proyecto_Programacion_web.Infrastructure.Data;

namespace Proyecto_Programacion_web.Infrastructure.Services;

public sealed class GymValidationService(
    IRepository<Membresia> memberships,
    IRepository<ReservaSala> reservations,
    GymDbContext db) : IGymValidationService
{
    public async Task<bool> IsMembershipActiveAsync(int membershipId, CancellationToken cancellationToken = default)
    {
        var membership = await memberships.GetByIdAsync(membershipId, cancellationToken);
        return membership is not null && membership.FechaInicio.Date <= DateTime.Today && membership.FechaFin.Date >= DateTime.Today;
    }

    public async Task<bool> IsRoomAvailableAsync(int roomId, DateTime start, DateTime end, int? reservationId = null, int? privateClassId = null, CancellationToken cancellationToken = default)
    {
        if (end <= start) return false;
        var existing = await reservations.GetAllAsync(cancellationToken);
        var reservationAvailable = existing.All(x => x.SalaId != roomId || x.Id == reservationId || x.Estado == EstadoReserva.Cancelada || end <= x.Inicio || start >= x.Fin);
        if (!reservationAvailable) return false;

        var hasPrivateClassConflict = db.ClasesPrivadas.Any(x => x.SalaId == roomId && x.Id != privateClassId && x.Estado == EstadoSolicitud.Aceptada && start < x.Fin && end > x.Inicio);
        return !hasPrivateClassConflict;
    }
}
