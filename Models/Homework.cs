using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace solve_task.Models
{
    internal enum ContentType
    {Application, Pdf,  Zip}
    internal class Homework
    {
        public int HomeworkId { get; set; }

        [Column(TypeName = "varchar(max)")]   
        public string Content { get; set; }

        public ContentType ContentType { get; set; }
        public DateTime SubmissionTime { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }



    }
}
