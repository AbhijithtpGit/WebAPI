using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace WebAPI.API
{
    public class APIController : ApiController
    {
        MVC_WebAPIEntities db = new MVC_WebAPIEntities();
        // GET: api/API
        [HttpGet]
        [Route("api/API/getwebapitab")]
        public IHttpActionResult Get()
        {
            return Ok(db.WebApi_Tab.ToList());
        }

        // GET: api/API/5
        [HttpGet]
        [Route("api/API/getDetailsWithId/{id}")]
        public IHttpActionResult Get(int id)
        {
            WebApi_Tab Student = db.WebApi_Tab.Find(id);
            if (Student == null)
            {
                return NotFound();
            }
            return Ok(Student);
        }

        // POST: api/API
        [HttpPost]
        [Route("api/API/Postwebapitab")]
        public IHttpActionResult Post([FromBody]WebApi_Tab webApi_Tab)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            db.WebApi_Tab.Add(webApi_Tab);
            db.SaveChanges();
            return Ok(200);
        }

        // PUT: api/API/5
        [HttpPut]
        [Route("api/API/putwebapitab/{id}")]
        public IHttpActionResult Put(int id, [FromBody] WebApi_Tab webApi_Tab)
        {
            db.Entry(webApi_Tab).State = EntityState.Modified;
            db.SaveChanges();
            return Ok(200);
        }

        // DELETE: api/API/5 
        [HttpDelete]
        [Route("api/API/delectwebapitab/{id}")]
        public IHttpActionResult Delect(int id)
        {
            WebApi_Tab webApi_Tab = db.WebApi_Tab.Find(id);
            if (webApi_Tab == null)
            {
                return NotFound();
            }
            db.WebApi_Tab.Remove(webApi_Tab);
            db.SaveChanges();
            return Ok(webApi_Tab);
        }
    }
}
