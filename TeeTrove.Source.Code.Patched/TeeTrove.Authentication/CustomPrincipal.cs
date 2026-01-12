using System;
using System.Security.Principal;

namespace TeeTrove.Authentication;

public class CustomPrincipal : IPrincipal
{
	public int Id { get; set; }

	public string Username { get; set; }

	public IIdentity Identity { get; private set; }

	public CustomPrincipal(string username)
	{
		Identity = new GenericIdentity(username);
	}

	public bool IsInRole(string role)
	{
		throw new NotImplementedException();
	}
}
