using System;
using Microsoft.AspNetCore.Mvc;

namespace aspire.api.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class UserController : ControllerBase
{
    [HttpGet]
    [Route("getname")]
    public async Task<string> GetStringAsync() => await Task.FromResult<string>("prathyush taneti");
}
