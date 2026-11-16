namespace BackendBar.DTOs
{

        public class LoginRequest 
        {
            public string Usuario { get; set; }
            public string Password { get; set; }

            public LoginRequest() { 
            }
            }
        public class RegisterRequest 
        {
            public string Usuario { get; set; }
            public string Email { get; set; }
            public string Password { get; set; }
            public string NombreCompleto { get; set; }
            public RegisterRequest()
            { 
            }
        }

}
