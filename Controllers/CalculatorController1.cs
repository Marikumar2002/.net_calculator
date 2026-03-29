using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace CalculatorApp.Controllers
{
    public class CalculatorController : Controller
    {
        // Static history list to keep track of past calculations
        private static List<string> history = new List<string>();

        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.History = history;
            return View();
        }

        [HttpPost]
        public IActionResult Index(double number1, double number2, string operation)
        {
            double result = 0;
            string symbol = "";

            switch (operation)
            {
                case "Add":
                    result = number1 + number2;
                    symbol = "+";
                    break;
                case "Subtract":
                    result = number1 - number2;
                    symbol = "-";
                    break;
                case "Multiply":
                    result = number1 * number2;
                    symbol = "×";
                    break;
                case "Divide":
                    result = number2 != 0 ? number1 / number2 : double.NaN;
                    symbol = "÷";
                    break;
                case "Power":
                    result = Math.Pow(number1, number2);
                    symbol = "^";
                    break;
                case "Modulus":
                    result = number2 != 0 ? number1 % number2 : double.NaN;
                    symbol = "%";
                    break;
                case "SquareRoot":
                    result = Math.Sqrt(number1);
                    symbol = "√";
                    break;
                case "Sine":
                    result = Math.Sin(number1);
                    symbol = "sin";
                    break;
                case "Cosine":
                    result = Math.Cos(number1);
                    symbol = "cos";
                    break;
                case "Tangent":
                    result = Math.Tan(number1);
                    symbol = "tan";
                    break;
                default:
                    result = double.NaN;
                    break;
            }

            // Save calculation to history
            string entry = operation switch
            {
                "SquareRoot" => $"√{number1} = {result}",
                "Sine" => $"sin({number1}) = {result}",
                "Cosine" => $"cos({number1}) = {result}",
                "Tangent" => $"tan({number1}) = {result}",
                _ => $"{number1} {symbol} {number2} = {result}"
            };

            history.Add(entry);

            ViewBag.Result = result;
            ViewBag.History = history;

            return View();
        }
    }
}
