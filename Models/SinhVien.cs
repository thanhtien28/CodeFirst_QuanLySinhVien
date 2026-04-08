using System.ComponentModel.DataAnnotations;

namespace QuanLySinhVien.Models
{
    public class SinhVien
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string HoTen { get; set; }

        public int Tuoi { get; set; }

        public string NganhHoc { get; set; }
    }
}