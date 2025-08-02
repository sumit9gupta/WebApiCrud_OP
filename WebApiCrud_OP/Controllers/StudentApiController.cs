using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApiCrud_OP.Models;

namespace WebApiCrud_OP.Controllers
{
    public class StudentApiController : ApiController
    {
        StudentEntities db = new StudentEntities();

        public IHttpActionResult GetStudent()
        {
           // student stu=new student();
            List<student> Student = db.students.ToList();
            return Ok(Student);
        }
        [HttpGet]
        public IHttpActionResult GetStudent(int id)
        {
            var v = (from i in db.students where i.StudentId == id select i).FirstOrDefault();
            
                return Ok(v);            
        }

        [HttpPost]
        public IHttpActionResult AddNewStudent(student e)
        {

            db.students.Add(e);
            db.SaveChanges();
            return Ok();

        }

        [HttpPut]
        public IHttpActionResult PutStudent(int id,string name,int age)
        {
            
            if (string.IsNullOrWhiteSpace(name)|| age<=0)
            {
                return BadRequest();
            }
            var i = db.students.FirstOrDefault(s => s.StudentId == id);
            if (i == null) 
            {
                return NotFound();
            }
            i.StudentName = name;
            i.StudentAge = age;
            db.SaveChanges();
            return Ok("Update Sucessfully");

        }

        [HttpPut]
        public IHttpActionResult StudentUpdate(student e)
        {
            db.Entry(e).State = System.Data.Entity.EntityState.Modified;
            db.SaveChanges();

                         //OR

            //var stu = db.students.Where(model => model.StudentId == e.StudentId).FirstOrDefault();
            //if (stu != null)
            //{
            //    stu.StudentAge= e.StudentAge;
            //    stu.StudentName = e.StudentName;
            //    db.SaveChanges();

            //}
            //else
            //{
            //    return NotFound();
            //}
            return Ok();

        }
        [HttpDelete]
        public IHttpActionResult StudentDelete(int id)
        {

            var v = (from i in db.students where i.StudentId == id select i).FirstOrDefault();
            db.Entry(v).State = System.Data.Entity.EntityState.Deleted;
            db.SaveChanges();
            return Ok();

        }
    }
}
