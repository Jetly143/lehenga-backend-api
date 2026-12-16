using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rent_Lehenga_Project.Data;
using Rent_Lehenga_Project.DTOs;
using Rent_Lehenga_Project.Models;

namespace Rent_Lehenga_Project.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly AppDbContext _context;

    public BookingsController(AppDbContext context)
    {
        _context = context;
    }

    private long? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                       ?? User.FindFirst("userId")?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !long.TryParse(userIdClaim, out var userId))
            return null;
        return userId;
    }

    private static readonly JsonSerializerOptions CaseInsensitiveJson = new() { PropertyNameCaseInsensitive = true };

    private static List<string> ParseListingIncludedItems(string? json, string? title)
    {
        if (!string.IsNullOrWhiteSpace(json))
        {
            try
            {
                var parsed = JsonSerializer.Deserialize<List<string>>(json, CaseInsensitiveJson);
                if (parsed != null && parsed.Count > 0)
                    return parsed.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
            }
            catch { }
        }
        var lower = (title ?? "").ToLower();
        var list = new List<string> { "Main Lehenga Skirt", "Embroidered Blouse / Choli", "Primary Bridal Dupatta" };
        if (lower.Contains("double dupatta") || lower.Contains("veil")) list.Add("Second Veil / Odhani");
        if (lower.Contains("jewellery") || lower.Contains("potli")) list.Add("Latkan / Jewellery / Potli Pouch");
        return list;
    }

    private static List<PackingChecklistItemDto> ParseChecklist(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new();
        try
        {
            return JsonSerializer.Deserialize<List<PackingChecklistItemDto>>(json, CaseInsensitiveJson) ?? new();
        }
        catch { return new(); }
    }

    private static List<PrePackPhotoDto> ParsePrePackPhotos(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new();
        try
        {
            return JsonSerializer.Deserialize<List<PrePackPhotoDto>>(json, CaseInsensitiveJson) ?? new();
        }
        catch { return new(); }
    }

    private static BookingResponseDto MapToResponse(Booking b)
    {
        var latestPayment = b.Payments?
            .OrderByDescending(p => p.CreatedAt)
            .FirstOrDefault();

        var coverPhoto = b.Listing?.Photos?
            .OrderByDescending(p => p.IsCover)
            .Select(p => p.PhotoUrl)
            .FirstOrDefault();

        var rentalAmt = b.RentalAmount > 0
            ? b.RentalAmount
            : (b.TotalAmount > b.SecurityDepositAmount ? b.TotalAmount - b.SecurityDepositAmount : b.TotalAmount);

        var owner = b.Listing?.Owner;
        var sourceName = b.Listing?.SupplyType == SupplyType.AdminOwn
            ? "LehengaVerse In-House"
            : (!string.IsNullOrWhiteSpace(owner?.ShopName) ? owner.ShopName : (owner?.Name ?? "Partner Closet"));

        return new BookingResponseDto
        {
            Id = b.Id,
            OrderCode = $"LV-{1000 + b.Id}",
            UserId = b.UserId,
            CustomerName = b.User?.Name ?? "Customer",
            CustomerEmail = b.User?.Email ?? "",
            CustomerPhone = b.CustomerPhone ?? b.User?.Phone,
            ListingId = b.ListingId,
            ListingTitle = b.Listing?.Title ?? "Designer Lehenga",
            LehengaTitle = b.Listing?.Title ?? "Designer Lehenga",
            ListingPhoto = coverPhoto,
            SupplyType = b.Listing?.SupplyType ?? SupplyType.P2PIndividual,
            OwnerId = b.Listing?.OwnerId ?? 0,
            OwnerName = owner?.Name ?? "Partner",
            OwnerEmail = owner?.Email,
            ShopName = owner?.ShopName,
            SourceName = sourceName,
            StartDate = b.StartDate,
            EndDate = b.EndDate,
            RentalAmount = rentalAmt,
            SecurityDepositAmount = b.SecurityDepositAmount,
            DepositAmount = b.SecurityDepositAmount,
            TotalAmount = b.TotalAmount,
            Status = b.Status,
            DeliveryAddress = b.DeliveryAddress,
            BustSize = b.BustSize,
            WaistSize = b.WaistSize,
            SkirtLength = b.SkirtLength,
            TailoringNotes = b.TailoringNotes,
            RejectionReason = b.RejectionReason,
            OwnerApprovedAt = b.OwnerApprovedAt,
            AlterationNotes = b.AlterationNotes,
            DeliveryAgentName = b.DeliveryAgentName,
            DispatchPhotoUrl = b.DispatchPhotoUrl,
            DeliveredPhotoUrl = b.DeliveredPhotoUrl,
            DeliveryOtp = b.DeliveryOtp,
            DispatchedAt = b.DispatchedAt,
            DeliveredAt = b.DeliveredAt,
            CustomerConfirmedAt = b.CustomerConfirmedAt,
            CustomerConfirmationNote = b.CustomerConfirmationNote,
            PolicyAcceptedAt = b.PolicyAcceptedAt,
            LateFeePerDay = b.LateFeePerDay > 0 ? b.LateFeePerDay : 500.00m,
            InventoryCode = !string.IsNullOrWhiteSpace(b.InventoryCode)
                ? b.InventoryCode
                : (!string.IsNullOrWhiteSpace(b.Listing?.InventoryCode) ? b.Listing.InventoryCode : $"INV-{b.ListingId:D4}"),
            PreDispatchCondition = !string.IsNullOrWhiteSpace(b.PreDispatchCondition)
                ? b.PreDispatchCondition
                : (b.Listing?.GarmentCondition ?? "Mint / Showpiece (Dry-Cleaned)"),
            TamperSealCode = b.TamperSealCode,
            ListingIncludedItemsJson = b.Listing?.IncludedItemsJson,
            ListingIncludedItems = ParseListingIncludedItems(b.Listing?.IncludedItemsJson, b.Listing?.Title),
            PackingChecklistJson = b.PackingChecklistJson,
            PackingChecklist = ParseChecklist(b.PackingChecklistJson),
            PrePackPhotosJson = b.PrePackPhotosJson,
            PrePackPhotos = ParsePrePackPhotos(b.PrePackPhotosJson),
            BackupCourierName = b.BackupCourierName,
            BackupCourierPhone = b.BackupCourierPhone,
            PickupInstructions = !string.IsNullOrWhiteSpace(b.PickupInstructions)
                ? b.PickupInstructions
                : $"Pack lehenga, blouse, dupatta and all jewellery pieces back into the LehengaVerse tamper-evident box. Courier pickup scheduled on {b.EndDate:dd MMM yyyy} between 10:00 AM - 2:00 PM.",
            ReturnReminderSentAt = b.ReturnReminderSentAt,
            ReturnReceivedAt = b.ReturnReceivedAt,
            CustomerIssueReportedAt = b.CustomerIssueReportedAt,
            CustomerIssueType = b.CustomerIssueType,
            CustomerIssueDetails = b.CustomerIssueDetails,
            CustomerIssuePhotoUrl = b.CustomerIssuePhotoUrl,
            ReturnConditionGrade = b.ReturnConditionGrade,
            ReturnConditionNotes = b.ReturnConditionNotes,
            ReturnConditionPhotoUrl = b.ReturnConditionPhotoUrl,
            DepositRefundStatus = b.DepositRefundStatus,
            ReturnInspectedAt = b.ReturnInspectedAt,
            PaymentStatus = latestPayment?.PaymentStatus ?? (b.Status == BookingStatus.PendingOwnerApproval || b.Status == BookingStatus.ApprovedAwaitingPayment || b.Status == BookingStatus.RejectedByOwner ? "UNPAID" : "SUCCESS"),
            TransactionId = latestPayment?.TransactionId,
            CreatedAt = b.CreatedAt,
            UpdatedAt = b.UpdatedAt
        };
    }

    private IQueryable<Booking> BuildDetailedQuery()
    {
        return _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Listing)
                .ThenInclude(l => l!.Owner)
            .Include(b => b.Listing)
                .ThenInclude(l => l!.Photos)
            .Include(b => b.Payments)
            .AsQueryable();
    }

    [HttpGet]
    public async Task<IActionResult> GetBookings(
        [FromQuery] long? userId,
        [FromQuery] long? ownerId,
        [FromQuery] string? status)
    {
        var query = BuildDetailedQuery();

        var currentId = GetCurrentUserId();
        if (currentId.HasValue)
        {
            var currentUser = await _context.Users.FindAsync(currentId.Value);
            if (currentUser != null)
            {
                if (currentUser.Role == UserRole.Customer)
                {
                    query = query.Where(b => b.UserId == currentUser.Id);
                }
                else if (currentUser.Role == UserRole.IndividualOwner || currentUser.Role == UserRole.ShopOwner)
                {
                    query = query.Where(b => b.Listing != null && b.Listing.OwnerId == currentUser.Id);
                }
            }
        }

        if (userId.HasValue)
            query = query.Where(b => b.UserId == userId.Value);

        if (ownerId.HasValue)
            query = query.Where(b => b.Listing != null && b.Listing.OwnerId == ownerId.Value);

        if (!string.IsNullOrEmpty(status) && status.ToUpper() != "ALL")
            query = query.Where(b => b.Status == status.ToUpper());

        var bookings = await query
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        return Ok(bookings.Select(MapToResponse));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetBookingById(long id)
    {
        var booking = await BuildDetailedQuery()
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null)
            return NotFound(new { message = "Booking not found." });

        return Ok(MapToResponse(booking));
    }

    /// <summary>
    /// Step 1: Customer sends Rental Booking Request (₹0 charged upfront -> PENDING_OWNER_APPROVAL)
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateBooking([FromBody] CreateBookingDto dto)
    {
        var user = await _context.Users.FindAsync(dto.UserId);
        if (user == null)
            return BadRequest(new { message = "Customer account not found." });

        var listing = await _context.Listings
            .Include(l => l.Owner)
            .Include(l => l.Photos)
            .Include(l => l.Bookings)
            .FirstOrDefaultAsync(l => l.Id == dto.ListingId);
        if (listing == null)
            return BadRequest(new { message = "Lehenga listing not found." });

        var activeStatuses = new[]
        {
            BookingStatus.Confirmed,
            BookingStatus.Alteration,
            BookingStatus.ReadyToShip,
            BookingStatus.Dispatched,
            BookingStatus.DeliveredPendingConfirm,
            BookingStatus.Delivered
        };
        var overlappingBookings = listing.Bookings
            .Where(b => activeStatuses.Contains(b.Status) && b.StartDate <= dto.EndDate && b.EndDate >= dto.StartDate)
            .ToList();
        var totalStock = listing.StockQty > 0 ? listing.StockQty : 1;
        if (overlappingBookings.Count >= totalStock)
        {
            var conflict = overlappingBookings.First();
            return BadRequest(new
            {
                message = $"This lehenga is already booked from {conflict.StartDate:dd MMM yyyy} to {conflict.EndDate:dd MMM yyyy}. Please choose free dates from the availability calendar."
            });
        }

        var dayCount = Math.Max(1, dto.EndDate.DayNumber - dto.StartDate.DayNumber);
        var calculatedRental = dto.RentalAmount > 0 ? dto.RentalAmount : listing.PricePerDay * dayCount;
        var deposit = dto.SecurityDepositAmount > 0 ? dto.SecurityDepositAmount : listing.SecurityDeposit;
        var total = dto.TotalAmount > 0 ? dto.TotalAmount : (calculatedRental + deposit);

        var booking = new Booking
        {
            UserId = dto.UserId,
            ListingId = dto.ListingId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            RentalAmount = calculatedRental,
            SecurityDepositAmount = deposit,
            TotalAmount = total,
            DeliveryAddress = dto.DeliveryAddress,
            CustomerPhone = dto.CustomerPhone ?? user.Phone,
            BustSize = dto.BustSize,
            WaistSize = dto.WaistSize,
            SkirtLength = dto.SkirtLength,
            TailoringNotes = dto.TailoringNotes,
            PolicyAcceptedAt = dto.PolicyAccepted ? DateTime.UtcNow : DateTime.UtcNow,
            LateFeePerDay = 500.00m,
            InventoryCode = !string.IsNullOrWhiteSpace(listing.InventoryCode) ? listing.InventoryCode : $"INV-{listing.Id:D4}",
            PreDispatchCondition = !string.IsNullOrWhiteSpace(listing.GarmentCondition) ? listing.GarmentCondition : "Mint / Showpiece (Dry-Cleaned)",
            PickupInstructions = $"Pack lehenga, blouse, dupatta & jewellery in the original tamper-evident box. Return pickup on {dto.EndDate:dd MMM yyyy} (10 AM - 2 PM).",
            Status = BookingStatus.PendingOwnerApproval,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        // Notify Owner
        _context.Notifications.Add(new Notification
        {
            UserId = listing.OwnerId,
            Type = "BOOKING_REQUEST",
            Message = $"New rental request from {user.Name} for {listing.Title} ({dto.StartDate:dd MMM} - {dto.EndDate:dd MMM}).",
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();

        var created = await BuildDetailedQuery().FirstAsync(b => b.Id == booking.Id);
        return CreatedAtAction(nameof(GetBookingById), new { id = booking.Id }, MapToResponse(created));
    }

    /// <summary>
    /// Step 2A: Owner (P2P / B2B / Admin) approves booking request -> APPROVED_AWAITING_PAYMENT
    /// </summary>
    [HttpPut("{id}/owner-approve")]
    public async Task<IActionResult> OwnerApprove(long id)
    {
        var booking = await BuildDetailedQuery().FirstOrDefaultAsync(b => b.Id == id);
        if (booking == null)
            return NotFound(new { message = "Booking request not found." });

        var currentId = GetCurrentUserId();
        if (currentId.HasValue)
        {
            var currentUser = await _context.Users.FindAsync(currentId.Value);
            var isAdminAllowed = currentUser?.Role == UserRole.Admin && booking.Listing?.SupplyType == SupplyType.AdminOwn;
            if (currentUser != null && booking.Listing?.OwnerId != currentUser.Id && !isAdminAllowed)
            {
                return StatusCode(403, new { message = "Forbidden: Only the P2P/B2B listing owner can approve this booking request." });
            }
        }

        booking.Status = BookingStatus.ApprovedAwaitingPayment;
        booking.OwnerApprovedAt = DateTime.UtcNow;
        booking.RejectionReason = null;
        booking.UpdatedAt = DateTime.UtcNow;

        _context.Notifications.Add(new Notification
        {
            UserId = booking.UserId,
            Type = "BOOKING_APPROVED",
            Message = $"Your request for {booking.Listing?.Title} is approved! Complete payment of ₹{booking.TotalAmount:N0} to lock your dates.",
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        return Ok(MapToResponse(booking));
    }

    /// <summary>
    /// Step 2B: Owner rejects booking request with reason -> REJECTED_BY_OWNER (No payment was taken)
    /// </summary>
    [HttpPut("{id}/owner-reject")]
    public async Task<IActionResult> OwnerReject(long id, [FromBody] OwnerRejectBookingDto? dto)
    {
        var booking = await BuildDetailedQuery().FirstOrDefaultAsync(b => b.Id == id);
        if (booking == null)
            return NotFound(new { message = "Booking request not found." });

        var currentId = GetCurrentUserId();
        if (currentId.HasValue)
        {
            var currentUser = await _context.Users.FindAsync(currentId.Value);
            var isAdminAllowed = currentUser?.Role == UserRole.Admin && booking.Listing?.SupplyType == SupplyType.AdminOwn;
            if (currentUser != null && booking.Listing?.OwnerId != currentUser.Id && !isAdminAllowed)
            {
                return StatusCode(403, new { message = "Forbidden: Only the P2P/B2B listing owner can decline this booking request." });
            }
        }

        booking.Status = BookingStatus.RejectedByOwner;
        booking.RejectionReason = string.IsNullOrWhiteSpace(dto?.Reason)
            ? "Outfit unavailable for selected dates or fitting constraints"
            : dto.Reason.Trim();
        booking.UpdatedAt = DateTime.UtcNow;

        _context.Notifications.Add(new Notification
        {
            UserId = booking.UserId,
            Type = "BOOKING_REJECTED",
            Message = $"Booking request for {booking.Listing?.Title} was declined. Reason: {booking.RejectionReason}",
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        return Ok(MapToResponse(booking));
    }

    /// <summary>
    /// Step 3: Customer completes Payment after Owner approval -> CONFIRMED
    /// </summary>
    [HttpPost("{id}/pay")]
    public async Task<IActionResult> PayForBooking(long id, [FromBody] PayBookingDto? dto)
    {
        var booking = await BuildDetailedQuery().FirstOrDefaultAsync(b => b.Id == id);
        if (booking == null)
            return NotFound(new { message = "Booking not found." });

        if (booking.Status != BookingStatus.ApprovedAwaitingPayment && booking.Status != BookingStatus.PendingOwnerApproval && booking.Status != BookingStatus.Pending)
        {
            return BadRequest(new { message = $"Booking is currently in '{booking.Status}' stage and cannot be paid again." });
        }

        if (booking.Status == BookingStatus.PendingOwnerApproval)
        {
            return BadRequest(new { message = "Owner approval is still pending. Payment unlocks once the P2P/B2B owner approves your request." });
        }

        var method = string.IsNullOrWhiteSpace(dto?.PaymentMethod) ? "UPI" : dto.PaymentMethod.Trim().ToUpper();
        var txnId = string.IsNullOrWhiteSpace(dto?.TransactionId)
            ? $"TXN_{method}_{Guid.NewGuid():N}".Substring(0, 20).ToUpper()
            : dto.TransactionId.Trim();

        var payment = new Payment
        {
            BookingId = booking.Id,
            Amount = dto?.Amount ?? booking.TotalAmount,
            PaymentStatus = PaymentStatus.Success,
            TransactionId = txnId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Payments.Add(payment);
        booking.Status = BookingStatus.Confirmed;
        booking.UpdatedAt = DateTime.UtcNow;

        if (booking.Listing != null)
        {
            _context.Notifications.Add(new Notification
            {
                UserId = booking.Listing.OwnerId,
                Type = "PAYMENT_RECEIVED",
                Message = $"Payment received ({txnId}) for {booking.Listing.Title}! Order is CONFIRMED. Please begin alteration & staging.",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });
        }

        await _context.SaveChangesAsync();

        var updated = await BuildDetailedQuery().FirstAsync(b => b.Id == id);
        return Ok(new
        {
            message = "Payment successful! Booking is now CONFIRMED and dates are locked.",
            transactionId = txnId,
            booking = MapToResponse(updated)
        });
    }

    /// <summary>
    /// Step 4 & 5: Staging Pipeline Updates (ALTERATION -> READY_TO_SHIP -> DISPATCHED -> DELIVERED_PENDING_CONFIRM -> RETURNED -> COMPLETED)
    /// </summary>
    [HttpPut("{id}/stage")]
    public async Task<IActionResult> UpdateStage(long id, [FromBody] BookingStageUpdateDto dto)
    {
        var booking = await BuildDetailedQuery().FirstOrDefaultAsync(b => b.Id == id);
        if (booking == null)
            return NotFound(new { message = "Booking not found." });

        var targetStage = (dto.Status ?? "").Trim().ToUpper();
        if (string.IsNullOrEmpty(targetStage))
            return BadRequest(new { message = "Target stage status is required." });

        var currentId = GetCurrentUserId();
        var currentUser = currentId.HasValue ? await _context.Users.FindAsync(currentId.Value) : null;

        if (targetStage == BookingStatus.Alteration)
        {
            booking.Status = BookingStatus.Alteration;
            booking.AlterationNotes = !string.IsNullOrWhiteSpace(dto.Notes)
                ? dto.Notes.Trim()
                : $"Custom fitting in progress (Bust {booking.BustSize ?? 36}\", Waist {booking.WaistSize ?? 30}\")";
        }
        else if (targetStage == BookingStatus.ReadyToShip)
        {
            booking.Status = BookingStatus.ReadyToShip;
            if (!string.IsNullOrWhiteSpace(dto.Notes))
                booking.AlterationNotes = dto.Notes.Trim();
            if (!string.IsNullOrWhiteSpace(dto.InventoryCode))
                booking.InventoryCode = dto.InventoryCode.Trim();
            if (!string.IsNullOrWhiteSpace(dto.PreDispatchCondition))
                booking.PreDispatchCondition = dto.PreDispatchCondition.Trim();
            booking.TamperSealCode = !string.IsNullOrWhiteSpace(dto.TamperSealCode)
                ? dto.TamperSealCode.Trim()
                : (booking.TamperSealCode ?? $"SEAL-LV-{10000 + booking.Id}");
            if (!string.IsNullOrWhiteSpace(dto.PackingChecklistJson))
                booking.PackingChecklistJson = dto.PackingChecklistJson;
            else if (dto.PackingChecklist != null && dto.PackingChecklist.Any())
                booking.PackingChecklistJson = JsonSerializer.Serialize(dto.PackingChecklist);

            if (!string.IsNullOrWhiteSpace(dto.PrePackPhotosJson))
                booking.PrePackPhotosJson = dto.PrePackPhotosJson;
            else if (dto.PrePackPhotos != null && dto.PrePackPhotos.Any())
                booking.PrePackPhotosJson = JsonSerializer.Serialize(dto.PrePackPhotos);
            if (!string.IsNullOrWhiteSpace(dto.PickupInstructions))
                booking.PickupInstructions = dto.PickupInstructions.Trim();

            _context.Notifications.Add(new Notification
            {
                UserId = booking.UserId,
                Type = "ORDER_PACKED",
                Message = $"Your {booking.Listing?.Title} is packed with Tamper Seal {booking.TamperSealCode} & ready for dispatch!",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });
        }
        else if (targetStage == BookingStatus.Dispatched)
        {
            booking.Status = BookingStatus.Dispatched;
            booking.DispatchedAt = DateTime.UtcNow;
            booking.DeliveryAgentName = !string.IsNullOrWhiteSpace(dto.AgentName)
                ? dto.AgentName.Trim()
                : (currentUser?.Name ?? "Vikram Rider (Delivery Partner)");
            if (!string.IsNullOrWhiteSpace(dto.PhotoUrl))
                booking.DispatchPhotoUrl = dto.PhotoUrl.Trim();

            _context.Notifications.Add(new Notification
            {
                UserId = booking.UserId,
                Type = "DELIVERY_DISPATCHED",
                Message = $"Out for Delivery! {booking.DeliveryAgentName} is bringing your Lehenga (Seal: {booking.TamperSealCode ?? "SEAL-LV"}). Inspect upon arrival.",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });
        }
        else if (targetStage == BookingStatus.DeliveredPendingConfirm)
        {
            booking.Status = BookingStatus.DeliveredPendingConfirm;
            booking.DeliveredAt = DateTime.UtcNow;
            booking.DeliveryAgentName = !string.IsNullOrWhiteSpace(dto.AgentName)
                ? dto.AgentName.Trim()
                : (booking.DeliveryAgentName ?? currentUser?.Name ?? "Vikram Rider (Delivery Partner)");
            booking.DeliveredPhotoUrl = !string.IsNullOrWhiteSpace(dto.PhotoUrl)
                ? dto.PhotoUrl.Trim()
                : "https://images.unsplash.com/photo-1610030469983-98e550d6193c?auto=format&fit=crop&q=80&w=600";
            booking.DeliveryOtp = Random.Shared.Next(1000, 9999).ToString();

            _context.Notifications.Add(new Notification
            {
                UserId = booking.UserId,
                Type = "DELIVERY_HANDOVER_CONFIRM",
                Message = $"Handover proof uploaded for {booking.Listing?.Title}. Check Seal {booking.TamperSealCode ?? "LV-SEAL"}, verify contents & confirm or report any missing/damaged item promptly!",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });
        }
        else if (targetStage == BookingStatus.Returned)
        {
            booking.Status = BookingStatus.Returned;
            booking.ReturnReceivedAt = DateTime.UtcNow;

            _context.Notifications.Add(new Notification
            {
                UserId = booking.UserId,
                Type = "RETURN_PICKUP_CONFIRMED",
                Message = $"Return pickup received for LV-{1000 + booking.Id}! Post-return quality check is underway for your ₹{booking.SecurityDepositAmount:N0} deposit refund.",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });
            if (booking.Listing != null)
            {
                _context.Notifications.Add(new Notification
                {
                    UserId = booking.Listing.OwnerId,
                    Type = "RETURN_RECEIVED_OWNER",
                    Message = $"Return package LV-{1000 + booking.Id} picked up. Please record post-return garment condition to settle deposit & payout.",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                });
            }
        }
        else if (targetStage == BookingStatus.Completed)
        {
            booking.Status = BookingStatus.Completed;
            booking.ReturnInspectedAt = DateTime.UtcNow;
            booking.ReturnConditionGrade = !string.IsNullOrWhiteSpace(dto.ReturnConditionGrade)
                ? dto.ReturnConditionGrade.Trim().ToUpper()
                : "PRISTINE";
            booking.ReturnConditionNotes = !string.IsNullOrWhiteSpace(dto.ReturnConditionNotes)
                ? dto.ReturnConditionNotes.Trim()
                : "Returned in pristine condition with all jewellery & accessories intact.";
            if (!string.IsNullOrWhiteSpace(dto.ReturnConditionPhotoUrl))
                booking.ReturnConditionPhotoUrl = dto.ReturnConditionPhotoUrl.Trim();
            booking.DepositRefundStatus = !string.IsNullOrWhiteSpace(dto.DepositRefundStatus)
                ? dto.DepositRefundStatus.Trim().ToUpper()
                : (booking.ReturnConditionGrade == "DAMAGED" || booking.ReturnConditionGrade == "MISSING_ITEM" ? "PARTIAL_DEDUCTION" : "FULL_REFUND");

            _context.Notifications.Add(new Notification
            {
                UserId = booking.UserId,
                Type = "DEPOSIT_SETTLED",
                Message = $"Return inspection done ({booking.ReturnConditionGrade}). Deposit status: {booking.DepositRefundStatus} for LV-{1000 + booking.Id}.",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });
        }
        else
        {
            booking.Status = targetStage;
        }

        booking.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        var updated = await BuildDetailedQuery().FirstAsync(b => b.Id == id);
        return Ok(MapToResponse(updated));
    }

    /// <summary>
    /// Step 6: Two-Way Confirmation — Customer confirms she received the delivered package -> DELIVERED
    /// </summary>
    [HttpPut("{id}/customer-confirm-delivery")]
    public async Task<IActionResult> CustomerConfirmDelivery(long id, [FromBody] CustomerConfirmDeliveryDto? dto)
    {
        var booking = await BuildDetailedQuery().FirstOrDefaultAsync(b => b.Id == id);
        if (booking == null)
            return NotFound(new { message = "Booking not found." });

        var currentId = GetCurrentUserId();
        if (currentId.HasValue)
        {
            var currentUser = await _context.Users.FindAsync(currentId.Value);
            if (currentUser != null && currentUser.Role != UserRole.Admin && booking.UserId != currentUser.Id)
            {
                return StatusCode(403, new { message = "Forbidden: Only the booking customer can confirm delivery receipt." });
            }
        }

        booking.Status = BookingStatus.Delivered;
        booking.CustomerConfirmedAt = DateTime.UtcNow;
        booking.CustomerConfirmationNote = !string.IsNullOrWhiteSpace(dto?.Note)
            ? dto.Note.Trim()
            : "Package received in sealed LehengaVerse box & verified by bride.";
        booking.UpdatedAt = DateTime.UtcNow;

        if (booking.Listing != null)
        {
            _context.Notifications.Add(new Notification
            {
                UserId = booking.Listing.OwnerId,
                Type = "DELIVERY_CONFIRMED_BY_CUSTOMER",
                Message = $"{booking.User?.Name} confirmed delivery receipt for {booking.Listing.Title}!",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });
        }

        await _context.SaveChangesAsync();
        var updated = await BuildDetailedQuery().FirstAsync(b => b.Id == id);
        return Ok(MapToResponse(updated));
    }

    /// <summary>
    /// Customer reports damaged or missing outfit/jewellery items promptly upon delivery
    /// </summary>
    [HttpPost("{id}/report-issue")]
    public async Task<IActionResult> ReportIssue(long id, [FromBody] ReportBookingIssueDto dto)
    {
        var booking = await BuildDetailedQuery().FirstOrDefaultAsync(b => b.Id == id);
        if (booking == null)
            return NotFound(new { message = "Booking not found." });

        booking.CustomerIssueReportedAt = DateTime.UtcNow;
        booking.CustomerIssueType = string.IsNullOrWhiteSpace(dto.IssueType) ? "DAMAGED" : dto.IssueType.Trim().ToUpper();
        booking.CustomerIssueDetails = string.IsNullOrWhiteSpace(dto.Details) ? "Customer reported an issue with delivered garment/accessories." : dto.Details.Trim();
        if (!string.IsNullOrWhiteSpace(dto.PhotoUrl))
            booking.CustomerIssuePhotoUrl = dto.PhotoUrl.Trim();
        booking.UpdatedAt = DateTime.UtcNow;

        if (booking.Listing != null)
        {
            _context.Notifications.Add(new Notification
            {
                UserId = booking.Listing.OwnerId,
                Type = "CUSTOMER_ISSUE_REPORTED",
                Message = $"URGENT: Bride reported {booking.CustomerIssueType} on LV-{1000 + booking.Id}: {booking.CustomerIssueDetails}",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });
        }

        var admins = await _context.Users.Where(u => u.Role == UserRole.Admin).ToListAsync();
        foreach (var adm in admins)
        {
            _context.Notifications.Add(new Notification
            {
                UserId = adm.Id,
                Type = "CUSTOMER_ISSUE_REPORTED",
                Message = $"URGENT Support Ticket on LV-{1000 + booking.Id} ({booking.CustomerIssueType}): {booking.CustomerIssueDetails}",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            });
        }

        await _context.SaveChangesAsync();
        var updated = await BuildDetailedQuery().FirstAsync(b => b.Id == id);
        return Ok(MapToResponse(updated));
    }

    /// <summary>
    /// Trigger Return Pickup Reminder notification to customer before rental EndDate
    /// </summary>
    [HttpPost("{id}/send-return-reminder")]
    public async Task<IActionResult> SendReturnReminder(long id)
    {
        var booking = await BuildDetailedQuery().FirstOrDefaultAsync(b => b.Id == id);
        if (booking == null)
            return NotFound(new { message = "Booking not found." });

        booking.ReturnReminderSentAt = DateTime.UtcNow;
        booking.UpdatedAt = DateTime.UtcNow;

        _context.Notifications.Add(new Notification
        {
            UserId = booking.UserId,
            Type = "RETURN_REMINDER",
            Message = $"Return Reminder for LV-{1000 + booking.Id}: Return date is {booking.EndDate:dd MMM yyyy}. {booking.PickupInstructions ?? "Keep outfit & jewellery packed in original box."}",
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        var updated = await BuildDetailedQuery().FirstAsync(b => b.Id == id);
        return Ok(MapToResponse(updated));
    }

    /// <summary>
    /// Assign Backup Courier option for critical event-date deliveries
    /// </summary>
    [HttpPut("{id}/backup-courier")]
    public async Task<IActionResult> AssignBackupCourier(long id, [FromBody] AssignBackupCourierDto dto)
    {
        var booking = await BuildDetailedQuery().FirstOrDefaultAsync(b => b.Id == id);
        if (booking == null)
            return NotFound(new { message = "Booking not found." });

        if (string.IsNullOrWhiteSpace(dto.BackupCourierName))
            return BadRequest(new { message = "Backup courier name is required." });

        booking.BackupCourierName = dto.BackupCourierName.Trim();
        booking.BackupCourierPhone = dto.BackupCourierPhone?.Trim();
        booking.UpdatedAt = DateTime.UtcNow;

        _context.Notifications.Add(new Notification
        {
            UserId = booking.UserId,
            Type = "BACKUP_COURIER_ASSIGNED",
            Message = $"Priority Backup Courier ({booking.BackupCourierName}) arranged for LV-{1000 + booking.Id} to guarantee timely event delivery.",
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        var updated = await BuildDetailedQuery().FirstAsync(b => b.Id == id);
        return Ok(MapToResponse(updated));
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(long id, [FromBody] UpdateBookingStatusDto dto)
    {
        var booking = await BuildDetailedQuery().FirstOrDefaultAsync(b => b.Id == id);
        if (booking == null)
            return NotFound(new { message = "Booking not found." });

        booking.Status = dto.Status.ToUpper();
        booking.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return Ok(MapToResponse(booking));
    }
}
