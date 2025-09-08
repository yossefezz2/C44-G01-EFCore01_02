
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

internal class Student
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    [MaxLength(100), Required]
    public string Fname { get; set; } = default!;
    [MaxLength(100), Required]
    public string Lname { get; set; } = default!;
    [MaxLength(255), Required]
    public string Address { get; set; } = default!;
    [Range(12, 65, ErrorMessage = "Age must be between 12 , 65")]
    public int Age { get; set; }
}

