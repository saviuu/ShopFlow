namespace ShopFlow.Shared.Events;

public record UserRegisteredEvent(
    Guid UserId,
    string Email,
    string FullName,
    DateTime RegisteredAt
);

public record OrderCreatedEvent(
    Guid OrderId,
    Guid UserId,
    List<OrderItemEvent> Items,
    decimal TotalAmount,
    DateTime CreatedAt
);

public record OrderItemEvent(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice
);

public record PaymentApprovedEvent(
    Guid OrderId,
    Guid PaymentId,
    decimal Amount,
    DateTime ApprovedAt
);

public record PaymentFailedEvent(
    Guid OrderId,
    Guid PaymentId,
    string Reason,
    DateTime FailedAt
);

public record OrderStatusChangedEvent(
    Guid OrderId,
    Guid UserId,
    string PreviousStatus,
    string NewStatus,
    DateTime ChangedAt
);

public record StockDecrementedEvent(
    Guid ProductId,
    int Quantity,
    DateTime DecrementedAt
);
