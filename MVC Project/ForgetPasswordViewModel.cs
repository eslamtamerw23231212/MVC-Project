namespace MVC_Project
{
    public class ForgetPasswordViewModel
    {
        [Required(ErrorMessage="Please Email is Required")]
        [DataType(DataType.EmailAddress)]

        public string Email { get; set; } = null!;
    }
}
