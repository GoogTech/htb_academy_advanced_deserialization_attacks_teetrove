using System;

namespace TeeTrove.Authentication;

[Serializable]
public class RememberMe
{
	public string Username;

	public string Token;

	public RememberMe(string Username, string Token)
	{
		this.Username = Username;
		this.Token = Token;
	}
}
