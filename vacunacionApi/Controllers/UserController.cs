using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using vacunacionApi.Models;
using vacunacionApi.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace vacunacionApi.Controllers
{
    //[Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        IUserService userService;

        public UserController(IUserService _userService)
        {
            userService = _userService;
        }
        // GET: api/<ValuesController>
        [HttpGet]
        [Route("api/user")]
        public async Task<IActionResult> Get()
        {
            try
            {
                var models = await userService.GetUsers();
                if (models == null)
                {
                    return NotFound();
                }

                return Ok(models);
            }
            catch (Exception)
            {
                return BadRequest();
            }
        }

        // GET api/<ValuesController>/5
        [HttpGet("{id}")]
        [Route("api/user")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var model = await userService.GetUserById(id);
                if (model == null)
                {
                    return NotFound();
                }

                return Ok(model);
            }
            catch (Exception)
            {
                return BadRequest();
            }
        }

        // POST api/<ValuesController>
        [HttpPost]
        [Route("api/user")]
        public async Task<IActionResult> Post([FromBody] User model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var modelId = await userService.AddUser(model);

                    if (modelId > 0)
                    {
                        return Ok(modelId);
                    }
                }
                catch (Exception)
                {
                    return BadRequest();
                }
            }
            return BadRequest();
        }

        // PUT api/<ValuesController>/5
        [HttpPut("{id}")]
        [Route("api/user")]
        public async Task<IActionResult> Put(int id, [FromBody] User model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var modelUpdate = await userService.UpdateUser(model);

                    if (modelUpdate != null)
                    {
                        return Ok(modelUpdate);
                    }
                }
                catch (Exception ex)
                {
                    if (ex.GetType().FullName == "Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException")
                    {
                        return NotFound();
                    }

                    return BadRequest();
                }
            }
            return BadRequest();
        }

        // DELETE api/<ValuesController>/5
        [HttpDelete("{id}")]
        [Route("api/user")]
        public async Task<IActionResult> Delete(int id)
        {
            int result = 0;

            try
            {
                result = await userService.DeleteUser(id);

                if (result == 0)
                {
                    return NotFound();
                }

                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest();
            }
        }
    }
}
