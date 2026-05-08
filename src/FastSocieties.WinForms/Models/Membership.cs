namespace FastSocieties.WinForms.Models;

public sealed class Membership
{
    public int MembershipId { get; set; }
    public int UserId { get; set; }
    public int SocietyId { get; set; }
    public MembershipStatus Status { get; set; } = MembershipStatus.Pending;
    public string RoleInSociety { get; set; } = "Member";
    public DateTime RequestedAt { get; set; } = DateTime.Now;
    public DateTime? ReviewedAt { get; set; }
}
