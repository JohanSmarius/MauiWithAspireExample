using System;
using System.Collections.Generic;
using System.Text;

namespace mauiapp
{
    public interface IDemoClient
    {
        string GetDemoData();
    }   

    public class DemoClient(HttpClient HttpClient) : IDemoClient
    {
        public string GetDemoData()
        {
            try
            {
                var response = HttpClient.GetAsync("/weatherforecast").Result;
                response.EnsureSuccessStatusCode();
                return response.Content.ReadAsStringAsync().Result;
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

    }
}
