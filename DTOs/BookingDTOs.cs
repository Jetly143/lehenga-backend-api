namespace Rent_Lehenga_Project.DTOs;

public class CreateBookingDto
{
    public long UserId { get; set; }
    public long ListingId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public decimal RentalAmount { get; set; } = 0.00m;
    public decimal SecurityDepositAmount { get; set; } = 0.00m;
    public decimal TotalAmount { get; set; }
    public string? DeliveryAddress { get; set; }
    public string? CustomerPhone { get; set; }
    public decimal? BustSize { get; set; }
    public decimal? WaistSize { get; set; }
    public decimal? SkirtLength { get; set; }
    public string? TailoringNotes { get; set; }
}

public class UpdateBookingStatusDto
{
    public string Status { get; set; } = string.Empty;
}

public class OwnerRejectBookingDto
{
    public string? Reason { get; set; }
}

public class BookingStageUpdateDto
{
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string? PhotoUrl { get; set; }
    public string? AgentName { get; set; }
}

public class PayBookingDto
{
    public decimal? Amount { get; set; }
    public string? PaymentMethod { get; set; }
    public string? TransactionId { get; set; }
}

public class CustomerConfirmDeliveryDto
{
    public string? Otp { get; set; }
    public string? Note { get; set; }
}

public class BookingResponseDto
{
    public long Id { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public long UserId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string? CustomerPhone { get; set; }

    public long ListingId { get; set; }
    public string ListingTitle { get; set; } = string.Empty;
    public string LehengaTitle { get; set; } = string.Empty;
    public string? ListingPhoto { get; set; }
    public string SupplyType { get; set; } = string.Empty;

    public long OwnerId { get; set; }
    public string OwnerName { get; set; } = string.Empty;
    public string? OwnerEmail { get; set; }
    public string? ShopName { get; set; }
    public string SourceName { get; set; } = string.Empty;

    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public decimal RentalAmount { get; set; }
    public decimal SecurityDepositAmount { get; set; }
    public decimal DepositAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = string.Empty;
    public string? DeliveryAddress { get; set; }
    public decimal? BustSize { get; set; }
    public decimal? WaistSize { get; set; }
    public decimal? SkirtLength { get; set; }
    public string? TailoringNotes { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime? OwnerApprovedAt { get; set; }
    public string? AlterationNotes { get; set; }
    public string? DeliveryAgentName { get; set; }
    public string? DispatchPhotoUrl { get; set; }
    public string? DeliveredPhotoUrl { get; set; }
    public string? DeliveryOtp { get; set; }
    public DateTime? DispatchedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public DateTime? CustomerConfirmedAt { get; set; }
    public string? CustomerConfirmationNote { get; set; }

    public string? PaymentStatus { get; set; }
    public string? TransactionId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
