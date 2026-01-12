using System;
using System.ComponentModel.DataAnnotations;

namespace TeeTrove.Models;

[Serializable]
public class Tee
{
	[Key]
	public int Id { get; set; }

	public int UserId { get; set; }

	public string Title { get; set; }

	public string ImagePath { get; set; }

	public double Price { get; set; }
}
