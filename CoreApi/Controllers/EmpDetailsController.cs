using CoreApi.Model;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Immutable;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CoreApi.Controllers
{
    [Route("EmpDetails")]
    [ApiController]
    public class EmpDetailsController : ControllerBase
    {
        EmployeeDB objdb = new EmployeeDB();
        // GET: api/<EmpDetailsController>
        [HttpGet]
        [Route("getAll")]
        public List<employee_table> Get()
        {
            return objdb.SelectAll();
        }

        // GET api/<EmpDetailsController>/5
        [HttpGet]
        [Route("getdetailsbyid/{id}")]
        public employee_table Get(int id)
        {
            var getdata = objdb.SelectAll().Where(x => x.Emp_Id == id).FirstOrDefault();
            return getdata;
        }

        // POST api/<EmpDetailsController>
        [HttpPost]
        [Route("postEmp")]
        public void Post([FromBody] employee_table objcls)
        {
            objdb.InsertDB(objcls);
        }

        // PUT api/<EmpDetailsController>/5
        [HttpPut]
        [Route("UpdateEmp/{id}")]
        public void Put(int id, [FromBody] employee_table objcls)
        {
            objdb.UpdateDB(id,objcls);
        }

        // DELETE api/<EmpDetailsController>/5
        [HttpDelete]
        [Route("deleteById/{id}")]
        public void Delete(int id)
        {
            objdb.DeleteDB(id);
        }
    }
}
