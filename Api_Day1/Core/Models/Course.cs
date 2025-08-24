using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api_Day1.Core.Models
{
	public class Course
	{
		[Key,DatabaseGenerated(DatabaseGeneratedOption.None)]
		public int Id { get; set; }
		[MaxLength(50)]
		public string Crs_name { get; set; } = null!;
		[MaxLength(150)]
		public string Crs_desc { get; set; } = null!;
		public int Duration { get; set; }
	}
}
