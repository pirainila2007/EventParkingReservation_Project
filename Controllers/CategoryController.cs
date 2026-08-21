using EventParkingReservation.DTOs.Category;
using EventParkingReservation.Models;
using EventParkingReservation.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace EventParkingReservation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {

        private readonly ICategoryService _service;



        public CategoryController(
            ICategoryService service)
        {
            _service = service;
        }




        // GET: api/Category
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories =
                await _service.GetAllAsync();


            return Ok(categories);
        }





        // GET: api/Category/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(
            int id)
        {

            var category =
                await _service.GetByIdAsync(id);



            if (category == null)
            {
                return NotFound(new
                {
                    message =
                    "Category not found"
                });
            }



            return Ok(category);
        }





        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
        CreateCategoryDto dto)
        {
            var category = new EventCategory
            {
                CategoryName = dto.CategoryName,
                Description = dto.Description ?? string.Empty,
                Status = "Active"
            };

            await _service.AddAsync(category);

            return Ok(new
            {
                message = "Category created successfully"
            });
        }





        // PUT: api/Category/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            int id,
            EventCategory category)
        {

            if (id != category.CategoryId)
            {
                return BadRequest(
                    "Invalid category id");
            }



            await _service.UpdateAsync(category);



            return Ok(new
            {
                message =
                "Category updated successfully"
            });
        }





        // DELETE:
        // api/Category/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(
            int id)
        {

            await _service.DeleteAsync(id);



            return Ok(new
            {
                message =
                "Category deleted successfully"
            });
        }





        // GET:
        // api/Category/search?keyword=music
        [HttpGet("search")]
        public async Task<IActionResult> Search(
            string keyword)
        {

            var result =
                await _service
                .SearchAsync(keyword);



            return Ok(result);
        }





        // PUT:
        // api/Category/activate/5
        [HttpPut("activate/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult>
            Activate(int id)
        {

            await _service
                .ActivateAsync(id);



            return Ok(new
            {
                message =
                "Category activated"
            });
        }





        // PUT:
        // api/Category/deactivate/5
        [HttpPut("deactivate/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult>
            Deactivate(int id)
        {

            await _service
                .DeactivateAsync(id);



            return Ok(new
            {
                message =
                "Category deactivated"
            });
        }





        // GET:
        // api/Category/5/events
        [HttpGet("{id}/events")]
        public async Task<IActionResult>
            GetEventsByCategory(
                int id)
        {

            var events =
                await _service
                .GetEventsByCategoryAsync(id);



            return Ok(events);
        }
    }
}