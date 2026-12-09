using AutoMapper;
using Gym_Mangement_System.Entities;
using Gym_Mangement_System.Repositories.Repositories.contract;
using Gym_Mangement_System.Services.Interfaces;
using Gym_Mangement_System.ViewModels.MemberVms;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Mangement_System.Services.classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _memberShipRepository;

        public MemberService(
            IMemberRepository memberRepository,
            IMapper mapper,
            IMembershipRepository memberShipRepository)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _memberShipRepository = memberShipRepository;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberViewModel>>(members);
        }
        public async Task<MemberDetailsViewModel?> GetMemberDetailsByIdAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var member = await _memberRepository.GetMemberWithCurrentOrupcomingPlan(memberId, now, ct);

            if (member == null)
                return null;

            return _mapper.Map<MemberDetailsViewModel>(member);
        }
        [HttpPost]
        public async Task<bool> CreateMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (await _memberRepository.Anyasync(m => m.Email == createMember.Email, ct))
                return false;

            if (await _memberRepository.Anyasync(m => m.PhoneNumber == createMember.Phone, ct))
                return false;

            var member = _mapper.Map<Member>(createMember);

            return await _memberRepository.AddAsync(member, ct) > 0;
        }

        public async Task<EditMemberViewModel?> GetMemberForEditAsync(int Id, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var member = await _memberRepository.GetbyIdAsync(Id, now, ct);

            if (member == null)
                return null;

            return _mapper.Map<EditMemberViewModel>(member);
        }
        [HttpPost]
        public async Task<bool> UpdateMemberAsync(int memberId, EditMemberViewModel editMember, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var member = await _memberRepository.GetbyIdAsync(memberId, now, ct);

            if (member == null)
                return false;

            if (await _memberRepository.Anyasync(m => m.Email == editMember.Email && m.Id != memberId, ct))
                return false;

            if (await _memberRepository.Anyasync(m => m.PhoneNumber == editMember.Phone && m.Id != memberId, ct))
                return false;

            _mapper.Map(editMember, member);

            return await _memberRepository.updateAsync(ct) > 0;
        }
    }
}