using OnePiece.Models;

public class CurrentUserService
{
    public UserDetailModel? CurrentUser { get; private set; }

    public void SetUser(UserDetailModel user)
    {
        CurrentUser = user;
    }
    public void ClearUser()
    {
        CurrentUser = null;
    }

    public bool IsLoggedIn => CurrentUser != null;
}
