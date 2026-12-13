using Entities;
using Microsoft.AspNetCore.Mvc;
using Repository;
using Service;
using DTOs;
using AutoMapper;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        ICategoriesService categoriesService;
        IMapper mapper;

        public CategoriesController(ICategoriesService categoriesService,IMapper mapper)
        {
            this.categoriesService = categoriesService;
            this.mapper = mapper;
        }

        // GET: api/<ValuesController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDTO>>> Get()
        {

            IEnumerable<Category> categories =  await categoriesService.GetAllCategories();
            if (categories == null)
                return NotFound();
            IEnumerable<CategoryDTO> categoryDTO=mapper.Map < IEnumerable<Category>, IEnumerable<CategoryDTO>>(categories);
            return Ok(categoryDTO);
        }

        // GET api/<ValuesController>/5
        //[HttpGet("{id}")]
        //public string Get(int id)
        //{
        //    return "value";
        //}

        // POST api/<ValuesController>
        //[HttpPost]
        //public void Post([FromBody] string value)
        //{
        //}

        // PUT api/<ValuesController>/5
        //[HttpPut("{id}")]
        ////public void Put(int id, [FromBody] string value)
        ////{
        ////}

        // DELETE api/<ValuesController>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
    }
}
