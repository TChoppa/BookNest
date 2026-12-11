using BookNest.Models;

namespace BookNest.IServices
{
    public interface IClubHostService       
    {
        public Task CreateRoom(ClubHostRoom room, string username);
        public Task<List<ClubHostRoom>> GetAllRooms();
        public  Task<string?> JoinMember(int roomId, string username);
        public  Task AddAttachment(ClubHostAttachment attachment);
        public Task<string?> GetMemberName(string? username);
        public Task<bool> CanUpload(int roomId, string username);
    }
}
