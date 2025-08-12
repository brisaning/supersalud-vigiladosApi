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
    public class ConversationController : ControllerBase
    {
        IConversationService conversationService;

        public ConversationController(IConversationService _conversationService)
        {
            conversationService = _conversationService;
        }
        // GET: api/<ConversationController>
        [HttpGet]
        [Route("api/conversation")]
        public async Task<IActionResult> Get()
        {
            try
            {
                var models = await conversationService.GetConversations();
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

        // GET api/<ConversationController>/5
        [HttpGet("{id}")]
        [Route("api/conversation")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var model = await conversationService.GetConversationById(id);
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

        // POST api/<ConversationController>
        [HttpPost]
        [Route("api/conversation")]
        public async Task<IActionResult> Post([FromBody] Conversation model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var modelId = await conversationService.AddConversation(model);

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

        // PUT api/<ConversationController>/5
        [HttpPut("{id}")]
        [Route("api/conversation")]
        public async Task<IActionResult> Put(int id, [FromBody] Conversation model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var modelUpdate = await conversationService.UpdateConversation(model);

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

        // DELETE api/<ConversationController>/5
        [HttpDelete("{id}")]
        [Route("api/conversation")]
        public async Task<IActionResult> Delete(int id)
        {
            int result = 0;

            try
            {
                result = await conversationService.DeleteUser(id);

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
