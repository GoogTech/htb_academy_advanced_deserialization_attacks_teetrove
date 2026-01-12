using System;

namespace TeeTrove.Authentication;

[Serializable]
public class Session
{
	public int Id;

	public string Username;

	public string Email;

	public double CreatedAt;

	// --------------------------------------------
	// Parameterless constructor for XmlSerializer
	// --------------------------------------------
	public Session() { }

	public Session(int Id, string Username, string Email, double CreatedAt)
	{
		this.Id = Id;
		this.Username = Username;
		this.Email = Email;
		this.CreatedAt = CreatedAt;
	}

	public bool IsExpired()
	{
		return DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds - CreatedAt > 900.0;
	}
}
