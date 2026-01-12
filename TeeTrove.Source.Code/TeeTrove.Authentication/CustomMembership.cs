using System;
using System.Linq;
using System.Text;
using System.Web.Security;
using BCrypt.Net;
using TeeTrove.Data;
using TeeTrove.Models;

namespace TeeTrove.Authentication;

public class CustomMembership : MembershipProvider
{
	public override bool EnablePasswordRetrieval
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override bool EnablePasswordReset
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override bool RequiresQuestionAndAnswer
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override string ApplicationName
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public override int MaxInvalidPasswordAttempts
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override int PasswordAttemptWindow
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override bool RequiresUniqueEmail
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override MembershipPasswordFormat PasswordFormat
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override int MinRequiredPasswordLength
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override int MinRequiredNonAlphanumericCharacters
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override string PasswordStrengthRegularExpression
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override bool ChangePassword(string username, string oldPassword, string newPassword)
	{
		throw new NotImplementedException();
	}

	public override bool ChangePasswordQuestionAndAnswer(string username, string password, string newPasswordQuestion, string newPasswordAnswer)
	{
		throw new NotImplementedException();
	}

	public override MembershipUser CreateUser(string username, string password, string email, string passwordQuestion, string passwordAnswer, bool isApproved, object providerUserKey, out MembershipCreateStatus status)
	{
		throw new NotImplementedException();
	}

	public override bool DeleteUser(string username, bool deleteAllRelatedData)
	{
		throw new NotImplementedException();
	}

	public override MembershipUserCollection FindUsersByEmail(string emailToMatch, int pageIndex, int pageSize, out int totalRecords)
	{
		throw new NotImplementedException();
	}

	public override MembershipUserCollection FindUsersByName(string usernameToMatch, int pageIndex, int pageSize, out int totalRecords)
	{
		throw new NotImplementedException();
	}

	public override MembershipUserCollection GetAllUsers(int pageIndex, int pageSize, out int totalRecords)
	{
		throw new NotImplementedException();
	}

	public override int GetNumberOfUsersOnline()
	{
		throw new NotImplementedException();
	}

	public override string GetPassword(string username, string answer)
	{
		throw new NotImplementedException();
	}

	public override MembershipUser GetUser(object providerUserKey, bool userIsOnline)
	{
		throw new NotImplementedException();
	}

	public override MembershipUser GetUser(string username, bool userIsOnline)
	{
		using DataContext dataContext = new DataContext();
		User user = dataContext.User.Where((User u) => string.Compare(username, u.Username) == 0).FirstOrDefault();
		if (user == null)
		{
			return null;
		}
		return new CustomMembershipUser(user);
	}

	public override string GetUserNameByEmail(string email)
	{
		using DataContext dataContext = new DataContext();
		string username = (from u in dataContext.User
			where string.Compare(email, u.Email) == 0
			select u.Username).FirstOrDefault();
		return (!string.IsNullOrEmpty(username)) ? username : string.Empty;
	}

	public override string ResetPassword(string username, string answer)
	{
		throw new NotImplementedException();
	}

	public override bool UnlockUser(string userName)
	{
		throw new NotImplementedException();
	}

	public override void UpdateUser(MembershipUser user)
	{
		throw new NotImplementedException();
	}

	// Implement `Membership.ValidateUser` Interface
	public override bool ValidateUser(string username, string password)
	{
		if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
		{
			return false;
		}
		using DataContext dataContext = new DataContext();
		User user = dataContext.User.Where((User u) => string.Compare(username, u.Username) == 0).FirstOrDefault();
		if (user == null)
		{
			return false;
		}
		string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);
		return BCrypt.Net.BCrypt.Verify(password, user.Password);
	}

	public static byte[] SecretFunction(string input)
	{
		return Convert.FromBase64String(input);
	}

	public static string SecretFunction2(byte[] input)
	{
		return Encoding.ASCII.GetString(input);
	}
}
