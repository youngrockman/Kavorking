using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace KavorgingApi.Controllers
{
    [Route("api/tools/password")]
    [ApiController]
    public class PasswordController : ControllerBase
    {

        bool isValid;
        string strength;
        [HttpGet(Name = "generate")]

        public async Task<IActionResult> GeneratePassword(int length = 12, bool includeNumbers = true, bool includeSymbols = false)
        {
            if (length == null)
            {
                return BadRequest("Поле не должно быть пустое");
            }

            if (length < 6 || length > 32)
            {
                return BadRequest("Длина пароля должна быть от 6 до 32 символов");
            }

            const string letters = "qwertyuiopasdfgghjklzxcvbnmQWERTYUIOPASDFGHJKLZXCVBNM";
            const string numbers = "1234567890";
            const string symbols = " !@#$%^&*()_+-=[]{}|;:,.<>? ";


            var charPoll = letters;
            if (includeNumbers) charPoll += numbers;
            if (includeSymbols) charPoll += symbols;

            var random = new Random();
            var passwordChar = new List<char>();


            if (includeNumbers)
            {
                passwordChar.Add(numbers[random.Next(numbers.Length)]);
            }

            if (includeSymbols)
            {
                passwordChar.Add(symbols[random.Next(symbols.Length)]);
            }

            for (int i = passwordChar.Count; i < length; i++)
            {
                passwordChar.Add(charPoll[random.Next(charPoll.Length)]);
            }

            var password = new string(passwordChar.ToArray());

            return Ok(new
            {
                password = password,
                length = length,
                includeNumbers = includeNumbers,
                includeSymbols = includeSymbols,
                generatedAt = DateTime.Now
            });
        }


        [HttpPost(Name = "validate")]

        public async Task<IActionResult> ValidatePassword([FromBody] PasswordRequest request)
        {
            var pass = request.Password;

            if (pass == null || string.IsNullOrEmpty(pass)) return BadRequest("Поле password обязательно для заполнения");

            var lenght = pass.Length >= 8;
            bool isDigit = Regex.IsMatch(pass, @"\d");
            bool isSymbols = Regex.IsMatch(pass, @"[!@#$%^&*()_+=\[\]{}|;:,.<>?-]");
            bool isUpper = Regex.IsMatch(pass, @"[A-Z]");


            var roolsCount = 0;



            if (lenght) roolsCount++;
            if (isDigit) roolsCount++;
            if (isSymbols) roolsCount++;
            if (isUpper) roolsCount++;

            if (roolsCount == 0 || roolsCount == 1)
            {
                isValid = false;
                strength = "Weak";
            }

            if (roolsCount == 2 || roolsCount == 3)
            {
                isValid = false;
                strength = "Medium";
            }
            if (roolsCount == 4)
            {
                isValid = true;
                strength = "Strong";
            }

            var remarks = new List<string>();

            if (!lenght)
            {
                remarks.Add("Пароль должен содержать минимум 8 символов");
            }

            if (!isDigit)
            {
                remarks.Add("Пароль должен содержать хотя бы одну цифру");
            }

            if (!isSymbols)
            {
                remarks.Add("Пароль должен содержать хотя бы один специальный символ");
            }

            if (!isUpper)
            {
                remarks.Add("Пароль должен содержать хотя бы одну заглавную букву");
            }


            return Ok(new
            {
                isValid,
                strength,
                remarks

            });
        }

    }

    public class PasswordRequest
    {
        public string Password { get; set; }
    }
}
