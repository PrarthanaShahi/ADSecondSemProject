using Npgsql.EntityFrameworkCore.PostgreSQL.Query.Expressions.Internal;
using System.ComponentModel.DataAnnotations.Schema;

namespace L3C4WebApi.Data.Entities
{
	public class Module
	{
		public int Id { get; set; }
		public string Title { get; set; }	
		public int Credits { get; set; }

		public int CourseId { get; set; }
		public Course? Course { get; set; } //Navigation Property


	}
}
