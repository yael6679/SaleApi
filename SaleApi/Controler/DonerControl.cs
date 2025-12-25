using Microsoft.AspNetCore.Mvc;
using SaleApi.Models;
using SaleApi.Services;
using static SaleApi.Dto.DonerDto;

namespace SaleApi.Controler
{
    [Route("api/[controller]")]
    [ApiController]
    public class DonerControl : ControllerBase
    {
        private readonly DonerServices _donerservices;

        public DonerControl(DonerServices donerservices)
        {
            _donerservices = donerservices;
        }
        //GetAllDoner
        [HttpGet]
        public async Task<ActionResult> GetAllDoner()
        {
            var doner = await _donerservices.GetAllDoner();
            return Ok(doner);

        }

        //GetDonerById
        [HttpGet("id")]
        public async Task<ActionResult> GetDonerById(int id)
        {
            try
            {
                var doner = await _donerservices.GetDonnerById(id);
                if (doner == null)
                    return NotFound();
                return Ok(doner);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //CreateDoner
        [HttpPost]
        public async Task<ActionResult> CreateDoner([FromBody] CreateDonerDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {
                var CreateDoner = await _donerservices.CreateDoner(dto);
                return Ok(CreateDoner);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "internal server error");
            }
        }

       
        //DeleteDoner
        [HttpDelete("id")]
        public async Task<ActionResult> DeleteDoner([FromQuery] int id)
        {
            try
            {
                await _donerservices.DeleteDoner(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "internal server error");
            }
        }

        //UpdateDoner
        [HttpPut]
        public async Task<ActionResult> UpdateDoner([FromBody] UpdateDonerDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {
                var updatedDoner = await _donerservices.UpdateDoner(dto);
                if (updatedDoner == null)
                    return BadRequest("faild");
                return Ok(updatedDoner);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "internal server error");

            }
        }



    }

}

   
