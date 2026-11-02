using Proyecto_Programacion_web.Domain.Entities;

namespace Proyecto_Programacion_web.Application.Interfaces;

public interface IGymValidationService
{
    Task<bool> IsMembershipActiveAsync(int membershipId, CancellationToken cancellationToken = default);
    Task<bool> IsRoomAvailableAsync(int roomId, DateTime start, DateTime end, int? reservationId = null, int? privateClassId = null, CancellationToken cancellationToken = default);
}
