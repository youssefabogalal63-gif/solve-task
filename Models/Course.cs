using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace solve_task.Models
{
    internal class Course
    {
        public int CourseId { get; set; }

        [MaxLength(80)]
        public string Name { get; set; }

        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Price { get; set; }
        public List<StudentCourse> StudentsEnrolled { get; set; }
        public List<Resource> Resources { get; set; }
        public List<Homework> HomeworkSubmissions { get; set; }





    }
}
