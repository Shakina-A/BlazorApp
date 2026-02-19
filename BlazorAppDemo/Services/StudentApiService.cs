using BlazorAppDemo.Models;

namespace BlazorAppDemo.Services
{
    public class StudentApiService
    {
        private readonly HttpClient http;
        public StudentApiService(HttpClient http)
        {
            this.http = http;
        }
        public async Task<List<StudentApi>> GetStudents()
        {
            var result = await http.GetFromJsonAsync<List<StudentApi>>("http://localhost:5018/api/student");//5131

            return result ?? new List<StudentApi>();

        }
    }
}
