using Microsoft.AspNetCore.Mvc;
using UnionWareDemo.Data;
using UnionWareDemo.Models;

namespace UnionWareDemo.Controllers;

[ApiController]
[Route("[controller]")]
public class MembersController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ILogger<MembersController> _logger;

    public MembersController(AppDbContext db, ILogger<MembersController> logger)
    {
        _db = db;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Get()
    {
        _logger.LogInformation("Fetching all members at {Time}", DateTime.UtcNow);
        return Ok(_db.Members.ToList());
    }

    [HttpPost]
    public IActionResult Post([FromBody] Member member)
    {
        _db.Members.Add(member);
        _db.SaveChanges();
        _logger.LogInformation("Added member {Name} to {Local} at {Time}", member.FullName, member.UnionLocal, DateTime.UtcNow);
        return Ok(member);
    }
}
