    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    namespace WebAppStudentV2.ViewModels
    {
        // ViewModel untuk menampilkan/mengelola Student beserta Courses yang diambil
        public class StudentCourseVM
        {
            public int Id { get; set; } // Id Student

            [Required(ErrorMessage = "Nama harus diisi.")]
            [StringLength(100, ErrorMessage = "Nama maksimal 100 karakter.")]
            public string Name { get; set; }

            [Required(ErrorMessage = "Email harus diisi.")]
            [EmailAddress(ErrorMessage = "Format email tidak valid.")]
            public string Email { get; set; }

            [Range(18, 60, ErrorMessage = "Usia harus antara 18 dan 60.")]
            public int Age { get; set; }

        // untuk display
            public List<string> CourseNames { get; set; } = new();

            // untuk checkbox
            public List<int> SelectedCourseIds { get; set; } = new();
        }
        
    }
