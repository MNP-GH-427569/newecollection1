using System;
using System.Data;
using DataAccessLibrary;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Primitives;
using static GlobalValues.GlobalVariables;

namespace APIBaseClassLibrary.V1.Controllers
{
    [Route("api/[controller]")]    
    public class BaseController : Controller
    {

    }
}
