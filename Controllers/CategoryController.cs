using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using practice_webAPI.DTOs.Category;
using practice_webAPI.Interface;
using practice_webAPI.Modals;

namespace practice_webAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CategoryController(
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();

            var result = _mapper.Map<List<CategoryDto>>(categories);

            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);

            if (category == null)
                return NotFound();

            var result = _mapper.Map<CategoryDto>(category);

            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryDto dto)
        {
            var category = _mapper.Map<Category>(dto);

            category.IsActive = true;
            category.CreatedDate = DateTime.Now;

            await _unitOfWork.Categories.AddAsync(category);

            await _unitOfWork.CompleteAsync();

            return Ok("Category Created Successfully");
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateCategoryDto dto)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);

            if (category == null)
                return NotFound();

            _mapper.Map(dto, category);

            category.UpdatedDate = DateTime.Now;

            _unitOfWork.Categories.Update(category);

            await _unitOfWork.CompleteAsync();

            return Ok("Category Updated Successfully");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);

            if (category == null)
                return NotFound();

            category.IsActive = false;
            category.UpdatedDate = DateTime.Now;

            _unitOfWork.Categories.Update(category);

            await _unitOfWork.CompleteAsync();

            return Ok("Category Deleted Successfully");
        }
    }
}
