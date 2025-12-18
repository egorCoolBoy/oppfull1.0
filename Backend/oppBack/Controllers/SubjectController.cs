using Diagramma_Ganta.Context;
﻿using Diagramma_Ganta.Logic.IServices;
using Diagramma_Ganta.Model;
using Microsoft.AspNetCore.Mvc;

namespace Diagramma_Ganta.Controllers;

public class SubjectController : ControllerBase
{
    private readonly ISubjectsService _subjectsServiceService;
    private readonly AppDbContext _context;

    public SubjectController(ISubjectsService projServiceService,AppDbContext Context)
    {
        _subjectsServiceService = projServiceService;
        _context = Context;
    }    
    
    [HttpGet("get/subjects")]
    public async Task<IActionResult> Get()
    {
        
        var subjects = await _subjectsServiceService.GetSubjects();

        return Ok(subjects);
    }
	
    [HttpPost("post/subject")]
    public async Task<IActionResult> Post([FromBody] string title)
    {
        var subj = new Subject
        {
            Id = Guid.NewGuid(),
            Title = title
        };

        await _context.Subjects.AddAsync(subj);
        await _context.SaveChangesAsync();
        return Ok();
    }
    
}
