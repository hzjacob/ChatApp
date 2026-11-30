namespace ChatApp.Models
{
    // Matches ChatAppTest.Models.GroupDTO. Messages for a group use RoomId ("group-{Id}").
    public class GroupDTO
    {
        public long Id { get; set; }
        public string RoomId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int CreatedBy { get; set; }
        public List<GroupMemberDTO> Members { get; set; } = new();
    }

    public class GroupMemberDTO
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
    }
}
