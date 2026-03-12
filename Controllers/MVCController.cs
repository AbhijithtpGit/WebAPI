using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;
using WebAPI;

namespace WebAPI.Controllers
{
    public class MVCController : Controller
    {
        private MVC_WebAPIEntities db = new MVC_WebAPIEntities();

        // GET: MVC
        public ActionResult Index()
        {
            //return View(db.WebApi_Tab.ToList());
            IEnumerable<WebApi_Tab> Student = null;
            using(var client=new HttpClient())
            {
                client.BaseAddress=new Uri("http://localhost:60300/api/API/");
                var responseTask = client.GetAsync("getwebapitab");
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<IList<WebApi_Tab>>();
                    readTask.Wait();
                    Student = readTask.Result;
                }
                else
                {
                    Student = Enumerable.Empty<WebApi_Tab>();
                }
            }
            return View(Student);
        }

        // GET: MVC/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            //WebApi_Tab webApi_Tab = db.WebApi_Tab.Find(id);
            //if (webApi_Tab == null)
            //{
            //    return HttpNotFound();
            //}
            //return View(webApi_Tab);

            WebApi_Tab Student = null;
            using(var Client=new HttpClient())
            {
                Client.BaseAddress=new Uri("http://localhost:60300/api/API/");
                var responsTask = Client.GetAsync($"getDetailsWithId/{id}");
                responsTask.Wait();
                var result = responsTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<WebApi_Tab>();
                    readTask.Wait();
                    Student = readTask.Result;
                }
                else
                {
                    Student = new WebApi_Tab();
                }
            }
            return View(Student);


        }

        // GET: MVC/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: MVC/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Name,Age,Mark")] WebApi_Tab webApi_Tab)
        {
            if (ModelState.IsValid)
            {
                //db.WebApi_Tab.Add(webApi_Tab);
                //db.SaveChanges();
                using(var client=new HttpClient())
                {
                    client.BaseAddress = new Uri("http://localhost:60300/api/API/");
                    var postTask = client.PostAsJsonAsync<WebApi_Tab>("Postwebapitab", webApi_Tab);
                    var result = postTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        return RedirectToAction("Index");
                    }
                }
                return View(webApi_Tab);

            }

            return View(webApi_Tab);
        }

        // GET: MVC/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            //WebApi_Tab webApi_Tab = db.WebApi_Tab.Find(id);
            //if (webApi_Tab == null)
            //{
            //    return HttpNotFound();
            //}
            //return View(webApi_Tab);
            WebApi_Tab Student = null;
            using (var Client = new HttpClient())
            {
                Client.BaseAddress = new Uri("http://localhost:60300/api/API/");
                var responsTask = Client.GetAsync($"getDetailsWithId/{id}");
                responsTask.Wait();
                var result = responsTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<WebApi_Tab>();
                    readTask.Wait();
                    Student = readTask.Result;
                }
                else
                {
                    Student = new WebApi_Tab();
                }
            }
            return View(Student);
        }

        // POST: MVC/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Name,Age,Mark")] WebApi_Tab webApi_Tab)
        {
            if (ModelState.IsValid)
            {
                //db.Entry(webApi_Tab).State = EntityState.Modified;
                //db.SaveChanges();
                //return RedirectToAction("Index");
                using(var Client=new HttpClient())
                {
                    Client.BaseAddress=new Uri("http://localhost:60300/api/API/");
                    var postTask = Client.PutAsJsonAsync<WebApi_Tab>($"putwebapitab/{webApi_Tab.Id}", webApi_Tab);
                    postTask.Wait();
                    var result = postTask.Result;
                    if (result.IsSuccessStatusCode)
                    {
                        return RedirectToAction("Index");
                    }
                }
                return View(webApi_Tab);
            }
            return View(webApi_Tab);
        }

        // GET: MVC/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            //WebApi_Tab webApi_Tab = db.WebApi_Tab.Find(id);
            //if (webApi_Tab == null)
            //{
            //    return HttpNotFound();
            //}
            //return View(webApi_Tab);
            WebApi_Tab Student = null;
            using (var Client = new HttpClient())
            {
                Client.BaseAddress = new Uri("http://localhost:60300/api/API/");
                var responsTask = Client.GetAsync($"getDetailsWithId/{id}");
                responsTask.Wait();
                var result = responsTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<WebApi_Tab>();
                    readTask.Wait();
                    Student = readTask.Result;
                }
                else
                {
                    Student = new WebApi_Tab();
                }
            }
            return View(Student);
        }

        // POST: MVC/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            //WebApi_Tab webApi_Tab = db.WebApi_Tab.Find(id);
            //db.WebApi_Tab.Remove(webApi_Tab);
            //db.SaveChanges();
            using(var Client=new HttpClient())
            {
                Client.BaseAddress=new Uri("http://localhost:60300/api/API/");
                var postTask = Client.DeleteAsync($"delectwebapitab/{id}");
                postTask.Wait();
                var result = postTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
            }
            return RedirectToAction("Delete");

        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
