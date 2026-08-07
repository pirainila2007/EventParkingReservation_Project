using AutoMapper;
using EventParkingReservation.DTOs.Customer;
using EventParkingReservation.Models;
using EventParkingReservation.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace EventParkingReservation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CustomerController : ControllerBase
    {

        private readonly ICustomerService _service;
        private readonly IMapper _mapper;



        public CustomerController(
            ICustomerService service,
            IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }




        // GET: api/Customer
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers =
                await _service.GetAllAsync();


            var result =
                _mapper.Map<IEnumerable<CustomerResponseDto>>(
                    customers);


            return Ok(result);
        }





        // GET: api/Customer/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(
            int id)
        {

            var customer =
                await _service.GetByIdAsync(id);



            if (customer == null)
            {
                return NotFound(new
                {
                    message =
                    "Customer not found"
                });
            }



            var result =
                _mapper.Map<CustomerResponseDto>(
                    customer);



            return Ok(result);
        }





        // GET: api/Customer/search?keyword=test
        [HttpGet("search")]
        public async Task<IActionResult> Search(
            string keyword)
        {

            var customers =
                await _service.SearchAsync(keyword);



            var result =
                _mapper.Map<IEnumerable<CustomerResponseDto>>(
                    customers);



            return Ok(result);
        }





        // PUT: api/Customer/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            UpdateCustomerDto dto)
        {

            var customer =
                await _service.GetByIdAsync(id);



            if (customer == null)
            {
                return NotFound();
            }



            _mapper.Map(dto, customer);



            await _service.UpdateAsync(customer);



            return Ok(new
            {
                message =
                "Profile updated successfully"
            });
        }





        // DELETE: api/Customer/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(
            int id)
        {

            await _service.DeleteAsync(id);



            return Ok(new
            {
                message =
                "Customer deactivated successfully"
            });
        }





        // PUT: api/Customer/reactivate/5
        [HttpPut("reactivate/{id}")]
        public async Task<IActionResult>
            Reactivate(int id)
        {

            await _service.ReactivateAsync(id);



            return Ok(new
            {
                message =
                "Customer activated successfully"
            });
        }
    }
}