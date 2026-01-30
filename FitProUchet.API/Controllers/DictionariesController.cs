using FitProUchet.Application.DTOs;
using FitProUchet.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitProUchet.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DictionariesController : ControllerBase
    {
        private readonly FitProDbContext _context;

        public DictionariesController(FitProDbContext context)
        {
            _context = context;
        }

        [HttpGet("branches")]
        public async Task<ActionResult<List<BranchDto>>> GetBranches()
        {
            var branches = await _context.Branches
                .Select(b => new BranchDto { BranchId = b.BranchId, Name = b.Name })
                .ToListAsync();
            return Ok(branches);
        }
    }
}