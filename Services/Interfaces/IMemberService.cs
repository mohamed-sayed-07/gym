using Gym_Mangement_System.ViewModels.MemberVms;

namespace Gym_Mangement_System.Services.Interfaces
{
    public interface IMemberService
    {
        //get Allmembers
        //[id,name,email,phone,gender]
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsByIdAsync(int memberid, CancellationToken ct = default);
       Task<bool> CreateMemberAsync(CreateMemberViewModel createmember, CancellationToken ct = default);
        Task<EditMemberViewModel?> GetMemberForEditAsync(int id, CancellationToken ct);
        Task<bool> UpdateMemberAsync(int id, EditMemberViewModel editMemberView, CancellationToken ct);
    }
}
