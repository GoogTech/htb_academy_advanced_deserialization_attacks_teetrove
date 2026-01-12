using System.Web.Security;
using TeeTrove.Models;

namespace TeeTrove.Authentication;

public class CustomMembershipUser : MembershipUser
{
	public int Id { get; set; }

	public string Username { get; set; }

	public new string Email { get; set; }

	public string RememberToken { get; set; }

	public CustomMembershipUser(User user)
	{
		Id = user.Id;
		Username = user.Username;
		Email = user.Email;
		RememberToken = user.RememberToken;
	}
}
