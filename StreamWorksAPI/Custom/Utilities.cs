using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using StreamWorks.Models;
using System.Text.RegularExpressions;
using StreamWorksAPI.Models;

namespace StreamWorks.Custom
{
    public class Utilities
    {
        private readonly IConfiguration _configuration;
        public Utilities(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        //Función que encripta la contraseña
        public string EncriptarSHA256(string texto)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                //Formar el hash
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(texto));
                //Convertir el array de bytes a string
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    sb.Append(bytes[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }

        //Función que genera Json Web Token
        public string GenerarJwt(Usuario modelo)
        {
            //Crear la información del usuario para el token
            var userClaims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier,modelo.IdUsuario.ToString()),
                new Claim(ClaimTypes.Name,modelo.Nombres),
                new Claim(ClaimTypes.Surname,modelo.Apellidos),
                new Claim(ClaimTypes.Email,modelo.Correo!)
            };
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);
            //Crear detalle del token
            var jwtConfig = new JwtSecurityToken(
                claims: userClaims,
                expires: DateTime.UtcNow.AddMinutes(10),
                signingCredentials: credentials
            );
            return new JwtSecurityTokenHandler().WriteToken(jwtConfig);
        }

        //Función que valida el formato del email
        public bool ValidarCorreo(string email)
        {
            string pattern = "^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        //Función que valida el formato del nombre de usuario
        public bool ValidarNombreUsuario(string usuario)
        {
            string pattern = "^(?=.*[0-9])(?=.*[a-z])(?=.*[A-Z])(?=.*[a-zA-Z]).{6,}$";
            return Regex.IsMatch(usuario, pattern);
        }

        //Función que valida la contraseña
        public bool ValidarClave(string clave)
        {
            string pattern = "^(?=.*[0-9])(?=.*[a-z])(?=.*[A-Z])(?=.*[a-zA-Z]).{8,}$";
            return Regex.IsMatch(clave,pattern);
        }

        //Función que valida que la edad sea mayor a 18 años
        public bool ValidarEdad(DateTime fecha)
        {
            DateTime fechaActual = DateTime.Now;
            int edad = fechaActual.Year - fecha.Year;
            if (fechaActual.Month<fecha.Month || fechaActual.Month == fecha.Month && fechaActual.Day <fecha.Day)
            {
                edad--;
            }
            if (edad>=18 && edad<=100)
            {
                return true;
            }
            return false;
        }

        // Función que valida solo letras en nombres y apellidos
        public bool ValidarNombres(string cadena)
        {
            string pattern = "^[a-zA-ZáéíóúÁÉÍÓÚüÜñÑ]+(?:\\s+[a-zA-ZáéíóúÁÉÍÓÚüÜñÑ]+){1,1}(?<!\\s)$";
            return Regex.IsMatch (cadena, pattern);
        }
    }
}

