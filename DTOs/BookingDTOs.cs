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
    public bool PolicyAccepted { get; set; } = true;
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

    // Operational safeguards on READY_TO_SHIP, RETURNED, COMPLETED
    public string? InventoryCode { get; set; }
    public string? PreDispatchCondition { get; set; }
    public string? TamperSealCode { get; set; }
    public string? PackingChecklistJson { get; set; }
    public List<PackingChecklistItemDto>? PackingChecklist { get; set; }
    public string? PrePackPhotosJson { get; set; }
    public List<PrePackPhotoDto>? PrePackPhotos { get; set; }
    public string? PickupInstructions { get; set; }
    public string? ReturnConditionGrade { get; set; }
    public string? ReturnConditionNotes { get; set; }
    public string? ReturnConditionPhotoUrl { get; set; }
    public string? DepositRefundStatus { get; set; }
}

public class ReportBookingIssueDto
{
    public string IssueType { get; set; } = "DAMAGED"; // DAMAGED | MISSING_ITEM | WRONG_FIT
    public string Details { get; set; } = string.Empty;
    public string? PhotoUrl { get; set; }
}

public class AssignBackupCourierDto
{
    public string BackupCourierName { get; set; } = string.Empty;
    public string? BackupCourierPhone { get; set; }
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

    // Policy & Operational Safeguards
    public DateTime? PolicyAcceptedAt { get; set; }
    public decimal LateFeePerDay { get; set; }
    public string? InventoryCode { get; set; }
    public string? PreDispatchCondition { get; set; }
    public string? TamperSealCode { get; set; }
    public string? ListingIncludedItemsJson { get; set; }
    public List<string> ListingIncludedItems { get; set; } = new List<string>();
    public string? PackingChecklistJson { get; set; }
    public List<PackingChecklistItemDto> PackingChecklist { get; set; } = new List<PackingChecklistItemDto>();
    public string? PrePackPhotosJson { get; set; }
    public List<PrePackPhotoDto> PrePackPhotos { get; set; } = new List<PrePackPhotoDto>();
    public string? BackupCourierName { get; set; }
    public string? BackupCourierPhone { get; set; }
    public string? PickupInstructions { get; set; }
    public DateTime? ReturnReminderSentAt { get; set; }
    public DateTime? ReturnReceivedAt { get; set; }
    public DateTime? CustomerIssueReportedAt { get; set; }
    public string? CustomerIssueType { get; set; }
    public string? CustomerIssueDetails { get; set; }
    public string? CustomerIssuePhotoUrl { get; set; }
    public string? ReturnConditionGrade { get; set; }
    public string? ReturnConditionNotes { get; set; }
    public string? ReturnConditionPhotoUrl { get; set; }
    public string? DepositRefundStatus { get; set; }
    public DateTime? ReturnInspectedAt { get; set; }

    public string? PaymentStatus { get; set; }
    public string? TransactionId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class PackingChecklistItemDto
{
    public string Item { get; set; } = string.Empty;
    public bool Packed { get; set; }
}

public class PrePackPhotoDto
{
    public string Label { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}
