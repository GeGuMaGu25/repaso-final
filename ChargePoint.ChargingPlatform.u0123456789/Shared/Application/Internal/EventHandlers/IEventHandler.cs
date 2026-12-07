using ChargePoint.ChargingPlatform.u0123456789.Shared.Domain.Model.Events;
using Cortex.Mediator.Notifications;

namespace ChargePoint.ChargingPlatform.u0123456789.Shared.Application.Internal.EventHandlers;

public interface IEventHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IEvent
{
}