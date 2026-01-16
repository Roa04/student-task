using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stusdent_task22.Models;


namespace Stusdent_task22.Controllers
{
    public class Student_TaskController : Controller
    {
        private Student_TaskContext cc { get; set; }
        public Student_TaskController(Student_TaskContext ss)
        {
            cc = ss;
        }
        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetInt32("StudentId") == null)
                return View();
            return View("Welcome");
        }
        [HttpPost]
        public IActionResult Login(int St, string pass)
        {
            Student ss = cc.Students.Where(n => n.StudentId == St && n.Password == pass).FirstOrDefault();
            if (ss != null)
            {
                HttpContext.Session.SetInt32("St", ss.StudentId);

                HttpContext.Session.SetString("IsAdmin", ss.IsAdmin.ToString());
                return View("Welcome", ss.Name);
            }
            else
                return View("Login");
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
        [HttpGet]
        public IActionResult ChangePassword()
        {
            int? studentId = HttpContext.Session.GetInt32("St");

            if (studentId == null)
                return RedirectToAction("Login");

            // نرسل للـ View رقم الطالب إذا حابة تعرضيه
            ViewBag.StudentId = studentId;

            return View();
        }
        [HttpPost]
        public IActionResult ChangePassword(string Password)
        {
            int? studentId = HttpContext.Session.GetInt32("St");

            if (studentId == null)
                return RedirectToAction("Login");

            // جلب الطالب من الداتا بيس باستخدام FirstOrDefault
            var student = cc.Students.FirstOrDefault(s => s.StudentId == studentId);

            if (student == null)
            {
                // لو الطالب مش موجود أصلاً، نرجع Login
                return RedirectToAction("Login");
            }

            student.Password = Password;
            cc.SaveChanges();

            // بعد تغيير الباسورد، يفضل مسح الـ Session و إعادة تسجيل الدخول
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
        public IActionResult ShowAllStudent()
        {
            // نتحقق من وجود Session و صلاحية Admin
            string isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin != "True")
                return RedirectToAction("Login");

            // جلب كل الطلاب مع المهام
            var students = cc.Students
                             .Include(s => s.Task)
                             .ToList();

            return View(students);
        }

       
        public IActionResult ShowStudent(int id)
        {
            int? studentId = HttpContext.Session.GetInt32("St");
            string isAdmin = HttpContext.Session.GetString("IsAdmin");

            if (studentId == null)
                return RedirectToAction("Login");

            Student student;

            if (isAdmin == "True")
            {
                student = cc.Students
                            .Include(s => s.Task)
                            .FirstOrDefault(s => s.StudentId == id);
            }
            else
            {
                student = cc.Students
                            .Include(s => s.Task)
                            .FirstOrDefault(s => s.StudentId == studentId);
            }

            if (student == null)
                return NotFound();

            return View(student);
        }

        [HttpGet]
        public IActionResult AddStudent()
        {
            string isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin != "True")
                return RedirectToAction("Login");

            // عرض جميع المهام الموجودة
            ViewBag.Tasks = cc.Tasks.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult AddStudent(string Name, string Password, int TaskId)
        {
            string isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin != "True")
                return RedirectToAction("Login");

            if (string.IsNullOrEmpty(Name) || string.IsNullOrEmpty(Password))
            {
                ViewBag.Error = "Please fill all fields";
                ViewBag.Tasks = cc.Tasks.ToList();
                return View();
            }

            var task = cc.Tasks.Find(TaskId);
            if (task == null)
            {
                ViewBag.Error = "Selected Task does not exist";
                ViewBag.Tasks = cc.Tasks.ToList();
                return View();
            }

            Student newStudent = new Student
            {
                Name = Name,
                Password = Password,
                Task = task,
                IsAdmin = false
            };

            cc.Students.Add(newStudent);
            cc.SaveChanges();

            return RedirectToAction("ShowAllStudent");
        }
        [HttpGet]
        public IActionResult UpdateStudent(int id)
        {
            int? sessionId = HttpContext.Session.GetInt32("St");
            string isAdmin = HttpContext.Session.GetString("IsAdmin");

            if (sessionId == null)
                return RedirectToAction("Login");

            Student student;

            // الأدمن يقدر يعدل أي طالب
            if (isAdmin == "True")
                student = cc.Students.FirstOrDefault(s => s.StudentId == id);
            else
                // الطالب يعدل حاله فقط
                student = cc.Students.FirstOrDefault(s => s.StudentId == sessionId);

            if (student == null)
                return RedirectToAction("ShowAllStudent");

            // نبعث التاسكات للدروب داون
            ViewBag.Tasks = cc.Tasks.ToList();

            return View(student);
        }
        [HttpPost]
        public IActionResult UpdateStudent(Student g)
        {
            int? sessionId = HttpContext.Session.GetInt32("St");
            string isAdmin = HttpContext.Session.GetString("IsAdmin");

            if (sessionId == null)
                return RedirectToAction("Login");

            Student student;

            if (isAdmin == "True")
                student = cc.Students.FirstOrDefault(s => s.StudentId == g.StudentId);
            else
                student = cc.Students.FirstOrDefault(s => s.StudentId == sessionId);

            if (student == null)
                return NotFound();

            // ✅ التعديل الحقيقي
            student.Name = g.Name;
            student.TaskId = g.TaskId;

            cc.SaveChanges();

            if (isAdmin == "True")
                return RedirectToAction("ShowAllStudent");
            else
                return RedirectToAction("ShowStudent", new { id = sessionId });
        }
        [HttpGet]
        public IActionResult DeleteStudent(int id)
        {
            string isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin != "True")
                return RedirectToAction("Login");

            var student = cc.Students
                            .Include(s => s.Task)
                            .FirstOrDefault(s => s.StudentId == id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteStudentConfirmed(int studentId) // الاسم مختلف لتجنب التعارض
        {
            string isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin != "True")
                return RedirectToAction("Login");

            var student = cc.Students
                            .Include(s => s.Task)
                            .FirstOrDefault(s => s.StudentId == studentId);

            if (student != null)
            {
                // مع Cascade Delete، ما نحتاج نفصل المهمة يدوياً
                cc.Students.Remove(student);
                cc.SaveChanges();
            }

            return RedirectToAction("ShowAllStudent");
        }
        [HttpGet]
        public IActionResult SearchStudent()
        {
            string isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin != "True")
                return RedirectToAction("Login");

            return View();
        }

        [HttpPost]
        public IActionResult SearchStudent(string key)
        {
            string isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin != "True")
                return RedirectToAction("Login");

            List<Student> students;

            if (string.IsNullOrEmpty(key))
                students = cc.Students.Include(s => s.Task).ToList();
            else
                students = cc.Students
                             .Include(s => s.Task)
                             .Where(s => s.Name.Contains(key))
                             .ToList();

            return View("ShowAllStudent", students); // نرسل القائمة للـ View الصحيح

        }
        [HttpGet]
        public IActionResult ShowAllTask()
        {
            string isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin != "True")
                return RedirectToAction("Login");

            var tasks = cc.Tasks
                          .Include(t => t.Student) // optional
                          .ToList();

            return View(tasks);
        }

    }
}

   

