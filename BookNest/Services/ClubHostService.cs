using BookNest.Interfaces;
using BookNest.IServices;
using BookNest.Models;

namespace BookNest.Services
{
    public class ClubHostService : IClubHostService
    {
        private readonly IClubHostRepository _clubHostRepo;
        private readonly IUserRepository _userRepo;
        public ClubHostService(IClubHostRepository clubHostRepo, IUserRepository userRepository)
        {
            _clubHostRepo = clubHostRepo;
            _userRepo = userRepository;
        }

        public async Task CreateRoom(ClubHostRoom room, string username)
        {
            room.Name = username;
            room.ClubHostCode = Guid.NewGuid().ToString().Substring(0, 8);
            //room.isActive = DateTime.Now >= room.StartTime && DateTime.Now <= room.EndTime;
            await _clubHostRepo.CreateRoom(room);

            var user = await _userRepo.GetUserByUsername(username);

            var creatorMember = new ClubHostMember
            {
                RoomId = room.Id,
                Name = user.Firstname + " " + user.Lastname
            };
            await _clubHostRepo.AddClubHostMemeber(creatorMember);
        }
        public async Task<List<ClubHostRoom>> GetAllRooms()
        {
            return await _clubHostRepo.GetAllRooms();
        }

        // returns the joined member's name, or null if joining isn't allowed
        public async Task<string?> JoinMember(int roomId, string username)
        {
            var name = await GetMemberName(username);
            var room = await _clubHostRepo.GetRoomById(roomId);
            if (name == null || room == null || DateTime.Now >= room.StartTime || IsMember(room, name))
                return null;

            await _clubHostRepo.AddClubHostMemeber(new ClubHostMember { RoomId = roomId, Name = name });
            return name;
        }
        public async Task<string?> GetMemberName(string? username)
        {
            if (string.IsNullOrEmpty(username))
                return null;
            var user = await _userRepo.GetUserByUsername(username);
            return user == null ? null : user.Firstname + " " + user.Lastname;
        }
        public async Task<bool> CanUpload(int roomId, string username)
        {
            var name = await GetMemberName(username);
            var room = await _clubHostRepo.GetRoomById(roomId);
            return name != null && room != null
                && DateTime.Now >= room.StartTime && DateTime.Now <= room.EndTime
                && IsMember(room, name);
        }
        private static bool IsMember(ClubHostRoom room, string name) =>
            room.Members.Any(m => string.Equals(m.Name, name, StringComparison.OrdinalIgnoreCase));
        public async Task AddAttachment(ClubHostAttachment attachment)
        {                        
            await _clubHostRepo.AddAttachment(attachment);
        }

    }
}
