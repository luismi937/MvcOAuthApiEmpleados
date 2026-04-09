using ClienteApiOAuthEmpleado;
using MvcOAuthApiEmpleados.Models;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;

namespace MvcOAuthApiEmpleados.Services
{
    public class ServiceEmpleados
    {
        private string UrlApi;
        private MediaTypeWithQualityHeaderValue Header;
        public ServiceEmpleados(IConfiguration configuration)
        {

            this.UrlApi = configuration.GetValue<string>("ApiUrls:EmpleadosApi")
                ?? configuration.GetValue<string>("ApiUrls:ApiEmpleados");
            this.Header = new MediaTypeWithQualityHeaderValue("application/json");
        }
        public async Task<string> GetTokenAsync(string usuario, string password)
        {
            using (HttpClient client = new HttpClient())
            {
                string request = $"auth/login?usuario={usuario}&password={password}";
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.Header);
                client.BaseAddress = new Uri(this.UrlApi);
                LoginModel model = new LoginModel()
                {
                    Username = usuario,
                    Password = password
                };
                string json = System.Text.Json.JsonSerializer.Serialize(model);
                StringContent content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PostAsync(request, content);
                if (response.IsSuccessStatusCode)
                {
                    string data = await response.Content.ReadAsStringAsync();
                    JObject jsonData = JObject.Parse(data);
                    string token = jsonData["token"]?.ToString();
                    return token;
                }
                else
                {
                    return null;
                }

            }
        }
        public async Task<T> CallApiAsync<T>(string request)
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.Header);
                client.BaseAddress = new Uri(this.UrlApi);
                HttpResponseMessage response = await client.GetAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    string data = await response.Content.ReadAsStringAsync();
                    T result = System.Text.Json.JsonSerializer.Deserialize<T>(data, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    return result;
                }
                else
                {
                    return default(T);
                }
            }
        }
        public async Task<T> CallApiAsync<T>(string token, string request)
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.Header);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                client.BaseAddress = new Uri(this.UrlApi);
                HttpResponseMessage response = await client.GetAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    string data = await response.Content.ReadAsStringAsync();
                    T result = System.Text.Json.JsonSerializer.Deserialize<T>(data, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    return result;
                }
                else
                {
                    return default(T);
                }
            }
        }
        //realiazmos una sobrecarga del método CallApiAsync para realizar peticiones POST, PUT, DELETE
        public async Task<T> CallApiAsync<T>(string token, string request, HttpMethod method, object body = null)
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(this.Header);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                client.BaseAddress = new Uri(this.UrlApi);
                HttpRequestMessage httpRequest = new HttpRequestMessage(method, request);
                if (body != null)
                {
                    string json = System.Text.Json.JsonSerializer.Serialize(body);
                    httpRequest.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                }
                HttpResponseMessage response = await client.SendAsync(httpRequest);
                if (response.IsSuccessStatusCode)
                {
                    string data = await response.Content.ReadAsStringAsync();
                    T result = System.Text.Json.JsonSerializer.Deserialize<T>(data, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    return result;
                }
                else
                {
                    return default(T);
                }
            }
        }
        public async Task<List<Empleado>> GetEmpleadosAsync()
        {
            string request = "empleados";
            List<Empleado> empleados = await this.CallApiAsync<List<Empleado>>(request);
            return empleados;

        }
        public async Task<Empleado> FindEmpleado(string token, int id)
        {
            string request = $"empleados/{id}";
            Empleado empleado = await this.CallApiAsync<Empleado>(token, request);
            return empleado;
        }
        public async Task<Empleado> GetPerfilAsync(string token, string username, string password)
        {
            string request = $"empleados/perfil?username={username}&password={password}";
            Empleado empleado = await this.CallApiAsync<Empleado>(token, request);
            return empleado;
        }

        public async Task<List<Empleado>> GetCompisAsync(string token, string username, string password)
        {
            string request = $"empleados/compis?username={username}&password={password}";
            List<Empleado> compis = await this.CallApiAsync<List<Empleado>>(token, request);
            return compis;
        }
        //tanto en incrementar como en buscar empleados por oficio
        //necesitamos generar el siguiente string para el request
        //oficio=analista&oficio=director
        //a partir de una coleccion 
        public async Task<List<Empleado>> GetEmpleadosOficioAsync(string token, List<string> oficios)
        {
            string request = "empleados/oficios?";
            foreach (string oficio in oficios)
            {
                request += $"oficio={oficio}&";
            }
            //eliminamos el último &
            request = request.TrimEnd('&');
            List<Empleado> empleados = await this.CallApiAsync<List<Empleado>>(token, request);
            return empleados;
        }
        public async Task UpdateEmpleadosAsync(string token, List<string> oficios)
        {
            string request = "empleados/incrementarsalariooficios?";
            foreach (string oficio in oficios)
            {
                request += $"oficio={oficio}&";
            }
            request = request.TrimEnd('&');
            await this.CallApiAsync<object>(token, request, HttpMethod.Put);
        }
        public async Task<List<string>> GetOficiosAsync(string token)
        {
            string request = "empleados/oficios";
            List<string> oficios = await this.CallApiAsync<List<string>>(token, request);
            return oficios;
        }

    }
}
