using L3C4WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace L3C4WebApi.Controllers
{
	[ApiController]
	[Route("[controller]")]
	public class StudentsController(IConfiguration config) : ControllerBase
	{

		private static List<Student> students = [];

		[HttpPost("add")]
		public IActionResult Add(Student student)
		{
			students.Add(student);
			return Created();
		}
		

		[HttpGet("getall")]
		public List<Student> GetAllStudents()
		{
			return students;
		}

		//get student by id
		[HttpGet("{id:int}")]
		public IActionResult GetStudentById(int id)
		{
			Student? student = students.FirstOrDefault(s => s.Id == id);
			if (student == null)
			{
				return NotFound($"Student having id : {id} is not found!");
			}

			return Ok(student);
		}

		[HttpPut("update/{id:int}")]
		public IActionResult Update(int id, Student updatedStudent)
		{
			Student? student = students.FirstOrDefault(s => s.Id == id);
			if (student == null)
			{
				return NotFound($"Student having id : {id} is not found!");
			}

			student.Name = updatedStudent.Name;
			student.Age = updatedStudent.Age;
			student.Email = updatedStudent.Email;

			return Ok("Successfully Updated");

		}

		[HttpDelete("delete/{id:int}")]
		public IActionResult  Delete(int id)
		{
			Student? student = students.FirstOrDefault(s => s.Id == id);
			if (student == null)
			{
				return NotFound($"Student having id : {id} is not found!");
			}

			students.Remove(student);
			return Ok("Successfully Deleted!");
		}

		[HttpGet("setting")]
		public IActionResult GetStudentFromSetting(IOptions<Student> options)
		{
			//int id = Convert.ToInt32(config["Student:Id"]);
			//string name = config["Student:Name"]!;
			//string email = config["Student:Email"]!;
			//int age = Convert.ToInt32(config["Student:Age"]);

			//return Ok(new Student {Id = id, Name = name , Email = email, Age = age });

			Student student = options.Value;
			return Ok(student);

		}



	}
}
	