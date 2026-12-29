using ShedShare.Core.Entities;
using ShedShare.Core.Exceptions;
using ShedShare.Core.Repositories;

namespace ShedShare.Core.Services;

// Who may see and change what. Controllers call these before doing anything.
public class AccessService(
  IMembershipRepository memberships,
  IItemRepository items,
  IBookingRepository bookings)
{
  public async Task<Membership> EnsureMemberAsync(int groupId, string userId) =>
    await memberships.GetAsync(groupId, userId)
    ?? throw ShedShareException.Forbidden("You're not a member of this group.");

  public async Task EnsureAdminAsync(int groupId, string userId)
  {
    var membership = await EnsureMemberAsync(groupId, userId);
    if (membership.Role != MembershipRole.Admin)
    {
      throw ShedShareException.Forbidden("Only a group admin can do that.");
    }
  }

  public async Task<Item> EnsureCanSeeItemAsync(int itemId, string userId)
  {
    var item = await items.GetByIdAsync(itemId) ?? throw ShedShareException.NotFound("Item not found.");
    await EnsureMemberAsync(item.GroupId, userId);
    return item;
  }

  public async Task<Item> EnsureOwnerAsync(int itemId, string userId)
  {
    var item = await EnsureCanSeeItemAsync(itemId, userId);
    if (item.OwnerId != userId)
    {
      throw ShedShareException.Forbidden("Only the item's owner can change it.");
    }
    return item;
  }

  // The owner, or a group admin tidying up
  public async Task<Item> EnsureCanRemoveItemAsync(int itemId, string userId)
  {
    var item = await EnsureCanSeeItemAsync(itemId, userId);
    if (item.OwnerId == userId) return item;

    var membership = await memberships.GetAsync(item.GroupId, userId);
    if (membership?.Role == MembershipRole.Admin) return item;

    throw ShedShareException.Forbidden("Only the item's owner or a group admin can remove it.");
  }

  public async Task<Booking> EnsureCanSeeBookingAsync(int bookingId, string userId)
  {
    var booking = await bookings.GetByIdAsync(bookingId)
      ?? throw ShedShareException.NotFound("Booking not found.");
    await EnsureCanSeeItemAsync(booking.ItemId, userId);
    return booking;
  }

  public async Task EnsureShareAGroupAsync(string userId, string otherUserId)
  {
    if (userId == otherUserId) return;

    if (!await memberships.ShareAGroupAsync(userId, otherUserId))
    {
      throw ShedShareException.Forbidden("You can only see the records of people in your groups.");
    }
  }
}
