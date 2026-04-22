/* It is brain of mvc 
-- It handles user request
-- Connects model and view 
*/

using Microsoft.AspNetCore.Mvc;

public class StudentController : Controller{
    public IActionResult index(){
        List<Student> students = new List<Student>()
        {
            new students{id= 1,name="Poorva",course="AIML"},
            new students{id= 2,name="Divya",course="AIML"},
            new students{id= 3,name="Shruti",course="AIML"},
        }
        
        
        return View(students);
    }
}