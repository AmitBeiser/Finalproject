using Microsoft.AspNetCore.Mvc;
namespace ParkinServer.Controllers;
[Route("api/[controller]")]
[ApiController]

public class PostsController : ControllerBase
{
    private readonly ParkinDbContext _context;
    public PostsController(ParkinDbContext context)
    {
        _context = context;
    }

    [HttpGet("GetAllPosts")]
    public async Task<IActionResult> GetAllPosts()
    {
        var posts = await _context.Posts.Include(p => p.User)
            .Include(p => p.Vehicle)
            .ThenInclude(v => v!.UserVehicles)
            .ThenInclude(uv => uv.User)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
        return Ok(posts);
    }

    [HttpPost("AddPost")]
    public async Task<IActionResult> AddPost([FromBody] Post post)
    {
        var vehicle = await _context.Vehicles.FirstOrDefaultAsync(v => v.LicensePlate == post.LicensePlate);
        if (vehicle == null)
        {
            post.VehicleId = null;
        }
        else
        {
            post.VehicleId = vehicle.VehicleId;
        }

        post.User = null; // Avoid adding a new user
        post.Vehicle = null; // Avoid adding a new vehicle
        _context.Posts.Add(post);
        await _context.SaveChangesAsync();
        return Ok(post);
    }
}