using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PublicAddressingAPI.Models;

namespace PublicAddressingAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class UnitController : ControllerBase
    {
        private readonly PublicAddressingDBContext _context;

        public UnitController(PublicAddressingDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Unit>>> GetAll()
        {
            return await _context.Units
                                 .OrderBy(p => p.Title)
                                 .ToListAsync();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UnitReportDto>>> GetUnitReport()
        {
            var stats = await _context.Set<UnitReportDto>()
                                      .FromSqlRaw("EXEC dbo.GetUnitReport")
                                      .ToListAsync();

            return Ok(stats);
        }
    }
}
