using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

// 1. What are Route Constraints?
// Route constraints are rules applied to route parameters in your URL 
// so that the routing system only matches requests with valid values.
// They filter what kind of input a route accepts.
// If the value does not match the constraint, the route won’t match, 
// and usually a 404 Not Found is returned.

// 2. Why use them?
// - Prevent invalid requests from reaching your controller actions.
// - Avoid ambiguity when multiple action methods exist that could match the same URL.
// - Improve API reliability and clarity


namespace WebAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class EmployeeController : ControllerBase
	{
		// Match only integer IDs
		[HttpGet("{id:int}")]
		public IActionResult GetById(int id)
		{
			return Ok($"Employee with ID {id}");
		}

		// Match only alphabetic names
		[HttpGet("{name:alpha}")]
		public IActionResult GetByName(string name)
		{
			return Ok($"Employee with Name {name}");
		}

		// Match age between 18 and 65
		[HttpGet("age/{age:range(18,65)}")]
		public IActionResult GetByAge(int age)
		{
			return Ok($"Employee with Age {age}");
		}
		// https://localhost:7038/api/Employee/age/42

		// BOOLEAN constraint: only true or false allowed
		[HttpGet("active/{isActive:bool}")]
		public IActionResult GetByStatus(bool isActive)
		{
			return Ok($"Employee Active Status: {isActive}");
		}
	}
}
