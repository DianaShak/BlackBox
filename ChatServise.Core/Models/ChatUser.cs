namespace ChatServise.Core.Models;

public class ChatUser
{
    public ChatUser(Guid id, string userName, bool isDeleted)
    {
        Id = id;
        UserName = userName;
        IsDeleted = isDeleted;
    }

    public Guid Id { get; set; }

    public string UserName { get; set; }

    public bool IsDeleted { get; set; }
}
