using Api_Day1.Core.Models;
using Api_Day1.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api_Day1.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class CoursesController : ControllerBase
	{
		private readonly ApplicationDbContext _context;

		public CoursesController(ApplicationDbContext context)
		{
			_context = context;
		}

		[HttpGet]
		public ActionResult Get()
		{
			if (!_context.Courses.Any())
				return NotFound();

			var cousres = _context.Courses.ToList();
			return Ok(cousres);
		}

		[HttpDelete]
		public ActionResult DeleteCourse(int id)
		{
			var course = _context.Courses.Find(id);

			if (course is null)
				return NotFound();

			_context.Courses.Remove(course);
			_context.SaveChanges();

			return NoContent();
		}

		[HttpPut("{id}")]
		public ActionResult Put(int id, Course model)
		{
			var courses = _context.Courses.ToList();

			if (model is null || model.Id != id)
				return BadRequest();

			_context.Entry(model).State = EntityState.Modified;
			_context.SaveChanges();
			return Ok(courses);
		}
		[HttpPost]
		public ActionResult Post(Course model)
		{
			if (!ModelState.IsValid)
				return BadRequest(model);
			_context.Add(model);
			_context.SaveChanges();

			return Ok();
		}

		[HttpGet("{id}")]
		public ActionResult GetById(int id)
		{
			var model = _context.Courses.Find(id);

			if (model is null)
				return NotFound();

			return Ok(model);
		}

		[HttpGet("/api/crs/{name}")]
		public ActionResult GetByName(string name)
		{
			var model = _context.Courses.SingleOrDefault(c => c.Crs_name == name);

			if (model is null)
				return NotFound();

			return Ok(model);
		}

	}
}