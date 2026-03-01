using System;
using System.Text.RegularExpressions;

namespace PW_1._20_RegularExpressions
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Practical Work 1.20: Using Regular Expressions ===");
            Console.WriteLine();

            // Email validation regex
            Console.WriteLine("--- Email Validation ---");
            string emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            Regex emailRegex = new Regex(emailPattern);

            string[] testEmails = {
                "valid@example.com",
                "user.name@domain.co.uk",
                "test123@test-site.org",
                "invalid.email",
                "@invalid.com",
                "invalid@",
                "valid_email123@test-domain.info"
            };

            foreach (string email in testEmails)
            {
                bool isValid = emailRegex.IsMatch(email);
                Console.WriteLine($"Email: {email,-25} | Valid: {isValid}");
            }
            Console.WriteLine();

            // Name validation regex
            Console.WriteLine("--- Name Validation ---");
            string namePattern = @"^[A-Za-z][A-Za-z\s'-]{1,49}$"; // At least 2 chars, max 50, letters spaces hyphens apostrophes
            Regex nameRegex = new Regex(namePattern);

            string[] testNames = {
                "John Doe",
                "Mary-Jane Smith",
                "O'Connor",
                "123 Invalid",
                "A",
                "Very Long Name That Exceeds Fifty Characters And Is Therefore Invalid According To Our Rules",
                "Valid Name"
            };

            foreach (string name in testNames)
            {
                bool isValid = nameRegex.IsMatch(name);
                Console.WriteLine($"Name: {name,-50} | Valid: {isValid}");
            }
            Console.WriteLine();

            // Password validation regex
            Console.WriteLine("--- Password Validation ---");
            string passwordPattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$";
            Regex passwordRegex = new Regex(passwordPattern);

            string[] testPasswords = {
                "Password123!",
                "weakpass",
                "STRONGpass123!",
                "NoSpecialChar123",
                "NoNumbers!@#",
                "short1A!",
                "ValidPass123@"
            };

            foreach (string password in testPasswords)
            {
                bool isValid = passwordRegex.IsMatch(password);
                Console.WriteLine($"Password: {password,-20} | Valid: {isValid}");
            }
            Console.WriteLine();

            // Phone number validation regex
            Console.WriteLine("--- Phone Number Validation ---");
            string phonePattern = @"^(\+?\d{1,3}[-.\s]?)?\(?\d{3}\)?[-.\s]?\d{3}[-.\s]?\d{4}$";
            Regex phoneRegex = new Regex(phonePattern);

            string[] testPhones = {
                "(123) 456-7890",
                "123-456-7890",
                "+1-123-456-7890",
                "123.456.7890",
                "1234567890",
                "123-45-6789", // Invalid format
                "+44 20 7946 0958" // UK format
            };

            foreach (string phone in testPhones)
            {
                bool isValid = phoneRegex.IsMatch(phone);
                Console.WriteLine($"Phone: {phone,-20} | Valid: {isValid}");
            }
            Console.WriteLine();

            // IP address validation regex
            Console.WriteLine("--- IP Address Validation ---");
            string ipPattern = @"^((25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$";
            Regex ipRegex = new Regex(ipPattern);

            string[] testIPs = {
                "192.168.1.1",
                "10.0.0.1",
                "255.255.255.255",
                "192.168.300.1", // Invalid
                "192.168.1",     // Invalid
                "0.0.0.0"
            };

            foreach (string ip in testIPs)
            {
                bool isValid = ipRegex.IsMatch(ip);
                Console.WriteLine($"IP: {ip,-15} | Valid: {isValid}");
            }
            Console.WriteLine();

            // Extract information from text
            Console.WriteLine("--- Text Extraction ---");
            string text = "Contact John Doe at john.doe@example.com or call him at (555) 123-4567. " +
                         "His colleague Jane Smith can be reached at jane.smith@company.org or 555.987.6543.";
            
            // Extract emails
            MatchCollection emailMatches = emailRegex.Matches(text);
            Console.WriteLine("Extracted emails:");
            foreach (Match match in emailMatches)
            {
                Console.WriteLine($"- {match.Value}");
            }
            
            // Extract phone numbers
            MatchCollection phoneMatches = phoneRegex.Matches(text);
            Console.WriteLine("\nExtracted phone numbers:");
            foreach (Match match in phoneMatches)
            {
                Console.WriteLine($"- {match.Value}");
            }
            
            // Extract names (simple pattern - first and last name)
            string nameExtractionPattern = @"([A-Z][a-z]+)\s([A-Z][a-z]+)";
            Regex nameExtractionRegex = new Regex(nameExtractionPattern);
            MatchCollection nameMatches = nameExtractionRegex.Matches(text);
            Console.WriteLine("\nExtracted names:");
            foreach (Match match in nameMatches)
            {
                Console.WriteLine($"- {match.Value}");
            }
            Console.WriteLine();

            // Replace patterns
            Console.WriteLine("--- Pattern Replacement ---");
            string sensitiveText = "My email is john.doe@example.com and my phone is (555) 123-4567. " +
                                 "Also try reaching me at john.doe.backup@example.com";
            
            Console.WriteLine("Original text:");
            Console.WriteLine(sensitiveText);
            
            // Replace email addresses with [EMAIL REDACTED]
            string redactedText = emailRegex.Replace(sensitiveText, "[EMAIL REDACTED]");
            Console.WriteLine("\nAfter email redaction:");
            Console.WriteLine(redactedText);
            
            // Replace phone numbers with [PHONE REDACTED]
            redactedText = phoneRegex.Replace(redactedText, "[PHONE REDACTED]");
            Console.WriteLine("\nAfter phone redaction:");
            Console.WriteLine(redactedText);

            Console.WriteLine("\nRegular expressions demonstration completed!");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}