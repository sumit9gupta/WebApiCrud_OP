using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
//using System.Web.Http;
using System.Web.Mvc;
using WebApiCrud_OP.Models;

namespace WebApiCrud_OP.Controllers
{
    public class CrudMvcController : Controller
    {
        HttpClient client = new HttpClient();
        // GET: CrudMvc
        [HttpGet]
        public ActionResult Index()
        {
            List<student> stu = new List<student>();
            client.BaseAddress = new Uri("http://localhost:63228/api/StudentApi");
            var responce = client.GetAsync("StudentApi");
            responce.Wait();

            var test=responce.Result;
            if (test.IsSuccessStatusCode)
            {
                var display = test.Content.ReadAsAsync<List<student>>();

                display.Wait();
                stu = display.Result;
            }
            return View(stu);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(student stu)
        {
           
            client.BaseAddress = new Uri("http://localhost:63228/api/StudentApi");
            var responce = client.PostAsJsonAsync("StudentApi",stu);
            responce.Wait();

            var test = responce.Result;
            if (test.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View("Create");
        }
        //public ActionResult Details()
        //{
        //    return View();
        //}
        public ActionResult Details(int id)
        {
            student s=null;
            client.BaseAddress = new Uri("http://localhost:63228/api/StudentApi");
            var responce = client.GetAsync("StudentApi?id="+ id.ToString());
            responce.Wait();

            var test = responce.Result;
            if (test.IsSuccessStatusCode)
            {
               var display = test.Content.ReadAsAsync<student>();
                display.Wait();
                s = display.Result;
            }
            return View(s);
        }
        public ActionResult Edit(int id)
        {
            student s = null;
            client.BaseAddress = new Uri("http://localhost:63228/api/StudentApi");
            var responce = client.GetAsync("StudentApi?id=" + id.ToString());
            responce.Wait();

            var test = responce.Result;
            if (test.IsSuccessStatusCode)
            {
                var display = test.Content.ReadAsAsync<student>();
                display.Wait();
                s = display.Result;
            }
            return View(s);
        }
        [HttpPost]
        public ActionResult Edit(student s)
        {
            client.BaseAddress = new Uri("http://localhost:63228/api/StudentApi");
            var responce = client.PutAsJsonAsync("StudentApi", s);
            responce.Wait();

            var test = responce.Result;
            if (test.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View("Edit");
        }
        
        public ActionResult Delete(int id)
        {
            student s = null;
            client.BaseAddress = new Uri("http://localhost:63228/api/StudentApi");
            var responce = client.GetAsync("StudentApi?id=" + id.ToString());
            responce.Wait();

            var test = responce.Result;
            if (test.IsSuccessStatusCode)
            {
                var display = test.Content.ReadAsAsync<student>();
                display.Wait();
                s = display.Result;
            }
            return View(s);
        }
        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            client.BaseAddress = new Uri("http://localhost:63228/api/StudentApi");
            var responce = client.DeleteAsync("StudentApi/"+id.ToString());
            responce.Wait();

            var test = responce.Result;
            if (test.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View("Delete");
        }
    }
}