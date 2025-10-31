using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace ZenFit.src.services
{
    internal class ExerciseDB
    {
        private readonly IConfiguration _configuration;

        public ExerciseDB(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void getApiKey()
        {
            string apiHost = _configuration["x-rapidapi-host"];
            string apiKey = _configuration["x-rapidapi-key"];

            Console.WriteLine($"API Host: {apiHost}");
            Console.WriteLine($"API Key: {apiKey}");
        }
    }
}
