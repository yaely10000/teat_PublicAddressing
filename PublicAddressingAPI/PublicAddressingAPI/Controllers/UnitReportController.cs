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
    [Route("api/[controller]")]
    [ApiController]
    public class UnitReportController : ControllerBase
    {
        private readonly PublicAddressingDBContext _context;

        public UnitReportController(PublicAddressingDBContext context)
        {
            _context = context;
        }

        // GET: api/UnitReport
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
