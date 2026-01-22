using Microsoft.AspNetCore.Mvc;
using UnionWareDemo.Data;
using UnionWareDemo.Models;

namespace UnionWareDemo.Controllers;

[ApiController]
[Route("[controller]")]
public class MembersController : ControllerBase
{
    private readonly AppDbContext _db;

    public MembersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_db.Members.ToList());
    }

    [HttpPost]
    public IActionResult Post([FromBody] Member member)
    {
        _db.Members.Add(member);
        _db.SaveChanges();
        return Ok(member);
    }
}
